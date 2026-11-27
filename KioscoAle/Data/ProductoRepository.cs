using System;
using System.Collections.Generic;
using MySqlConnector;

namespace KioscoAle.Data
{
    /// <summary>Acceso a datos de productos en MariaDB (tabla "productos").</summary>
    public class ProductoRepository
    {
        private const string Columnas =
            "id,nombre,codigo_barras,categoria,unidad,medida,precio,cantidad,foto,fecha_ingreso";

        public Producto BuscarPorCodigo(string codigo)
        {
            if (string.IsNullOrWhiteSpace(codigo)) return null;

            using (MySqlConnection c = ConexionMariaDB.ObtenerConexion())
            using (MySqlCommand cmd = c.CreateCommand())
            {
                cmd.CommandText = "SELECT " + Columnas + " FROM productos " +
                                  "WHERE codigo_barras=@codigo LIMIT 1;";
                cmd.Parameters.AddWithValue("@codigo", codigo.Trim());
                c.Open();
                using (MySqlDataReader r = cmd.ExecuteReader())
                    return r.Read() ? Leer(r) : null;
            }
        }

        public List<Producto> Listar(string filtroNombre)
        {
            List<Producto> lista = new List<Producto>();
            string filtro = filtroNombre ?? string.Empty;

            using (MySqlConnection c = ConexionMariaDB.ObtenerConexion())
            using (MySqlCommand cmd = c.CreateCommand())
            {
                cmd.CommandText = "SELECT " + Columnas + " FROM productos " +
                                  "WHERE @filtro='' OR LOCATE(@filtro, nombre)>0 " +
                                  "ORDER BY fecha_ingreso DESC, id DESC;";
                cmd.Parameters.AddWithValue("@filtro", filtro.Trim());
                c.Open();
                using (MySqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read()) lista.Add(Leer(r));
                }
            }
            return lista;
        }

        /// <summary>Inserta un producto nuevo y devuelve su ID autoincremental.</summary>
        public long Insertar(Producto p)
        {
            using (MySqlConnection c = ConexionMariaDB.ObtenerConexion())
            using (MySqlCommand cmd = c.CreateCommand())
            {
                cmd.CommandText =
                    "INSERT INTO productos (nombre,codigo_barras,categoria,unidad,medida,precio,cantidad,foto,fecha_ingreso) " +
                    "VALUES (@nombre,@codigo,@categoria,@unidad,@medida,@precio,@cantidad,@foto,@fecha);";
                AgregarParametros(cmd, p);
                c.Open();
                cmd.ExecuteNonQuery();
                return Convert.ToInt64(cmd.LastInsertedId);
            }
        }

        /// <summary>Actualiza un producto existente por ID.</summary>
        public void Actualizar(Producto p)
        {
            using (MySqlConnection c = ConexionMariaDB.ObtenerConexion())
            using (MySqlCommand cmd = c.CreateCommand())
            {
                cmd.CommandText =
                    "UPDATE productos SET nombre=@nombre, codigo_barras=@codigo, categoria=@categoria, " +
                    "unidad=@unidad, medida=@medida, precio=@precio, cantidad=@cantidad, " +
                    "foto=@foto, fecha_ingreso=@fecha WHERE id=@id;";
                AgregarParametros(cmd, p);
                cmd.Parameters.AddWithValue("@id", p.Id);
                c.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private static void AgregarParametros(MySqlCommand cmd, Producto p)
        {
            cmd.Parameters.AddWithValue("@nombre", p.Nombre ?? string.Empty);
            cmd.Parameters.AddWithValue("@codigo",
                string.IsNullOrWhiteSpace(p.CodigoBarras) ? (object)DBNull.Value : p.CodigoBarras.Trim());
            cmd.Parameters.AddWithValue("@categoria",
                string.IsNullOrWhiteSpace(p.Categoria) ? "Sin categoría" : p.Categoria);
            cmd.Parameters.AddWithValue("@unidad",
                string.IsNullOrWhiteSpace(p.Unidad) ? "Unidad" : p.Unidad);
            cmd.Parameters.AddWithValue("@medida", p.Medida);
            cmd.Parameters.AddWithValue("@precio", p.Precio);
            cmd.Parameters.AddWithValue("@cantidad", p.Cantidad);
            cmd.Parameters.AddWithValue("@foto", p.Foto == null || p.Foto.Length == 0
                ? (object)DBNull.Value : p.Foto);
            cmd.Parameters.AddWithValue("@fecha", p.FechaIngreso);
        }

        /// <summary>Guarda o quita la foto de un producto ya existente.</summary>
        public void ActualizarFoto(long id, byte[] foto)
        {
            using (MySqlConnection c = ConexionMariaDB.ObtenerConexion())
            using (MySqlCommand cmd = c.CreateCommand())
            {
                cmd.CommandText = "UPDATE productos SET foto=@foto WHERE id=@id;";
                cmd.Parameters.AddWithValue("@foto", foto == null || foto.Length == 0
                    ? (object)DBNull.Value : foto);
                cmd.Parameters.AddWithValue("@id", id);
                c.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private static Producto Leer(MySqlDataReader r)
        {
            return new Producto
            {
                Id = r.GetInt64("id"),
                Nombre = r.GetString("nombre"),
                CodigoBarras = r.IsDBNull(r.GetOrdinal("codigo_barras")) ? string.Empty : r.GetString("codigo_barras"),
                Categoria = r.GetString("categoria"),
                Unidad = r.GetString("unidad"),
                Medida = r.GetDecimal("medida"),
                Precio = r.GetDecimal("precio"),
                Cantidad = r.GetInt32("cantidad"),
                Foto = LeerFoto(r),
                FechaIngreso = r.GetDateTime("fecha_ingreso")
            };
        }

        private static byte[] LeerFoto(MySqlDataReader r)
        {
            int indice = r.GetOrdinal("foto");
            if (r.IsDBNull(indice)) return null;

            long largo = r.GetBytes(indice, 0, null, 0, 0);
            if (largo <= 0 || largo > int.MaxValue) return null;

            byte[] bytes = new byte[(int)largo];
            r.GetBytes(indice, 0, bytes, 0, bytes.Length);
            return bytes;
        }
    }
}
