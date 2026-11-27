using System;
using System.Collections.Generic;
using MySqlConnector;

namespace KioscoAle.Data
{
    /// <summary>
    /// Acceso a datos de ventas en MariaDB (tablas "ventas" y "venta_items").
    /// Una venta y sus ítems se guardan juntos en una transacción.
    /// </summary>
    public class VentaRepository
    {
        /// <summary>Próximo número de ticket (sin importar los IDs autoincrementales).</summary>
        public int SiguienteNumero()
        {
            using (MySqlConnection c = ConexionMariaDB.ObtenerConexion())
            using (MySqlCommand cmd = c.CreateCommand())
            {
                cmd.CommandText = "SELECT COALESCE(MAX(numero),0)+1 FROM ventas;";
                c.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        /// <summary>Guarda la venta y todos sus ítems; devuelve el ID de la venta.</summary>
        public long Insertar(Venta venta)
        {
            using (MySqlConnection c = ConexionMariaDB.ObtenerConexion())
            {
                c.Open();
                using (MySqlTransaction tx = c.BeginTransaction())
                {
                    long id;
                    using (MySqlCommand cmd = c.CreateCommand())
                    {
                        cmd.Transaction = tx;
                        cmd.CommandText =
                            "INSERT INTO ventas (numero,fecha,total,cantidad_articulos,unidades," +
                            "empleado_id,empleado_nombre,comision) " +
                            "VALUES (@numero,@fecha,@total,@cantidad,@unidades,@empleado," +
                            "@nombreEmpleado,@comision);";
                        cmd.Parameters.AddWithValue("@numero", venta.Numero);
                        cmd.Parameters.AddWithValue("@fecha", venta.Fecha);
                        cmd.Parameters.AddWithValue("@total", venta.Total);
                        cmd.Parameters.AddWithValue("@cantidad", venta.CantidadArticulos);
                        cmd.Parameters.AddWithValue("@unidades", venta.Unidades);
                        cmd.Parameters.AddWithValue("@empleado", venta.EmpleadoId.HasValue
                            ? (object)venta.EmpleadoId.Value : DBNull.Value);
                        cmd.Parameters.AddWithValue("@nombreEmpleado",
                            string.IsNullOrEmpty(venta.EmpleadoNombre) ? "Administrador" : venta.EmpleadoNombre);
                        cmd.Parameters.AddWithValue("@comision", venta.Comision);
                        cmd.ExecuteNonQuery();
                        id = Convert.ToInt64(cmd.LastInsertedId);
                    }

                    // Un mismo producto puede aparecer en varias líneas: se
                    // suma antes de descontar para no aplicar el stock dos veces.
                    Dictionary<long, decimal> unidadesPorProducto = new Dictionary<long, decimal>();
                    Dictionary<long, string> nombresPorProducto = new Dictionary<long, string>();

                    if (venta.Items != null)
                    {
                        foreach (ItemVenta item in venta.Items)
                        {
                            using (MySqlCommand cmd = c.CreateCommand())
                            {
                                cmd.Transaction = tx;
                                cmd.CommandText =
                                    "INSERT INTO venta_items (venta_id,codigo_barras,id_producto,nombre," +
                                    "categoria,unidad,medida,precio_unitario,cantidad) " +
                                    "VALUES (@venta,@codigo,@producto,@nombre,@categoria,@unidad," +
                                    "@medida,@precio,@cantidad);";
                                cmd.Parameters.AddWithValue("@venta", id);
                                cmd.Parameters.AddWithValue("@codigo", string.IsNullOrWhiteSpace(item.CodigoBarras)
                                    ? (object)DBNull.Value : item.CodigoBarras);
                                cmd.Parameters.AddWithValue("@producto", item.IdProducto > 0
                                    ? (object)item.IdProducto : DBNull.Value);
                                cmd.Parameters.AddWithValue("@nombre", item.Nombre ?? string.Empty);
                                cmd.Parameters.AddWithValue("@categoria", item.Categoria ?? string.Empty);
                                cmd.Parameters.AddWithValue("@unidad", item.Unidad ?? string.Empty);
                                cmd.Parameters.AddWithValue("@medida", item.Medida);
                                cmd.Parameters.AddWithValue("@precio", item.PrecioUnitario);
                                cmd.Parameters.AddWithValue("@cantidad", item.Cantidad);
                                cmd.ExecuteNonQuery();
                            }

                            if (item.IdProducto > 0 && item.Cantidad > 0m)
                            {
                                decimal compradas;
                                unidadesPorProducto.TryGetValue(item.IdProducto, out compradas);
                                unidadesPorProducto[item.IdProducto] = compradas + item.Cantidad;
                                nombresPorProducto[item.IdProducto] = item.Nombre ?? "Producto";
                            }
                        }
                    }

                    // UPDATE condicional: si no hay stock suficiente, no se
                    // modifica nada y se lanza la excepción que hace rollback.
                    foreach (KeyValuePair<long, decimal> entrada in unidadesPorProducto)
                    {
                        using (MySqlCommand cmd = c.CreateCommand())
                        {
                            cmd.Transaction = tx;
                            cmd.CommandText =
                                "UPDATE productos SET cantidad=cantidad-@cantidad " +
                                "WHERE id=@id AND cantidad>=@cantidad;";
                            cmd.Parameters.AddWithValue("@cantidad", entrada.Value);
                            cmd.Parameters.AddWithValue("@id", entrada.Key);
                            if (cmd.ExecuteNonQuery() != 1)
                            {
                                throw new InvalidOperationException(
                                    "Stock insuficiente para " + nombresPorProducto[entrada.Key] +
                                    " (se necesitan " + entrada.Value.ToString("0.##") + " unidades).");
                            }
                        }
                    }

                    tx.Commit();
                    return id;
                }
            }
        }

        /// <summary>Lee todas las ventas con sus ítems (para el informe).</summary>
        public List<Venta> Listar()
        {
            List<Venta> lista = new List<Venta>();
            using (MySqlConnection c = ConexionMariaDB.ObtenerConexion())
            {
                c.Open();
                using (MySqlCommand cmd = c.CreateCommand())
                {
                    cmd.CommandText =
                        "SELECT id,numero,fecha,total,cantidad_articulos,unidades,empleado_id," +
                        "empleado_nombre,comision FROM ventas ORDER BY numero;";
                    using (MySqlDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            lista.Add(new Venta
                            {
                                Id = r.GetInt64("id"),
                                Numero = r.GetInt32("numero"),
                                Fecha = r.GetDateTime("fecha"),
                                Total = r.GetDecimal("total"),
                                CantidadArticulos = r.GetInt32("cantidad_articulos"),
                                Unidades = r.GetDecimal("unidades"),
                                EmpleadoId = r.IsDBNull(r.GetOrdinal("empleado_id"))
                                    ? (long?)null : r.GetInt64("empleado_id"),
                                EmpleadoNombre = r.GetString("empleado_nombre"),
                                Comision = r.GetDecimal("comision"),
                                Items = new List<ItemVenta>()
                            });
                        }
                    }
                }

                foreach (Venta v in lista)
                {
                    using (MySqlCommand cmd = c.CreateCommand())
                    {
                        cmd.CommandText =
                            "SELECT codigo_barras,id_producto,nombre,categoria,unidad,medida," +
                            "precio_unitario,cantidad FROM venta_items WHERE venta_id=@id ORDER BY id;";
                        cmd.Parameters.AddWithValue("@id", v.Id);
                        using (MySqlDataReader r = cmd.ExecuteReader())
                        {
                            while (r.Read())
                            {
                                v.Items.Add(new ItemVenta
                                {
                                    CodigoBarras = r.IsDBNull(r.GetOrdinal("codigo_barras"))
                                        ? string.Empty : r.GetString("codigo_barras"),
                                    IdProducto = r.IsDBNull(r.GetOrdinal("id_producto"))
                                        ? 0 : r.GetInt64("id_producto"),
                                    Nombre = r.GetString("nombre"),
                                    Categoria = r.GetString("categoria"),
                                    Unidad = r.GetString("unidad"),
                                    Medida = r.GetDecimal("medida"),
                                    PrecioUnitario = r.GetDecimal("precio_unitario"),
                                    Cantidad = r.GetDecimal("cantidad")
                                });
                            }
                        }
                    }
                }
            }
            return lista;
        }
    }
}
