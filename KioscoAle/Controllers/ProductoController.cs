using System;
using System.Collections.Generic;
using System.Globalization;
using KioscoAle.Data;

namespace KioscoAle
{
    /// <summary>
    /// Controlador de productos: alta/reposición, búsqueda por código, listado
    /// del almacén y consulta opcional a bases públicas de códigos de barras.
    /// </summary>
    public class ProductoController
    {
        private static readonly string[] ListaCategorias =
        {
            "Bebidas", "Snacks", "Golosinas", "Limpieza", "Cigarrillos", "Otros"
        };

        private static readonly string[] ListaUnidades =
        {
            "Unidad", "Litros", "Kilos", "Gramos", "Mililitros"
        };

        private readonly ProductoRepository productos = new ProductoRepository();

        public IEnumerable<string> Categorias { get { return ListaCategorias; } }
        public IEnumerable<string> Unidades { get { return ListaUnidades; } }

        public List<Producto> Listar(string filtroNombre)
        {
            return productos.Listar(filtroNombre ?? string.Empty);
        }

        public string DescripcionListado(string filtroNombre, int cantidad)
        {
            return string.IsNullOrWhiteSpace(filtroNombre)
                ? "Productos en almacén: " + cantidad
                : "Resultados para \"" + filtroNombre + "\": " + cantidad;
        }

        public Producto BuscarPorCodigo(string codigo)
        {
            try
            {
                return productos.BuscarPorCodigo(codigo ?? string.Empty);
            }
            catch
            {
                return null;
            }
        }

        /// <summary>Asigna o quita la foto de un producto del almacén.</summary>
        public ResultadoOperacion GuardarFoto(long id, byte[] foto)
        {
            if (id <= 0)
                return ResultadoOperacion.Error("Seleccione un producto de la lista.");

            try
            {
                productos.ActualizarFoto(id, foto);
                return ResultadoOperacion.Correcto(
                    foto == null || foto.Length == 0
                        ? "Foto quitada del producto."
                        : "Foto guardada en el producto.", "Almacén");
            }
            catch (Exception ex)
            {
                return ResultadoOperacion.Error(
                    "No se pudo guardar la foto en MariaDB:\n" + ex.Message, "Almacén");
            }
        }

        /// <summary>Datos de internet para un código que todavía no está en la base.</summary>
        public DatosProductoInternet BuscarEnInternet(string codigo)
        {
            return ConsultaCodigoBarras.Buscar(codigo);
        }

        /// <summary>
        /// Guarda un producto nuevo o repone stock de uno existente. Recibe los
        /// valores tal como los escribió el usuario y valida las reglas de negocio.
        /// </summary>
        public ResultadoGuardado Guardar(string nombre, string codigoBarras, string categoria,
                                         string unidad, string medida, string precio, string cantidad)
        {
            return Guardar(nombre, codigoBarras, categoria, unidad, medida, precio,
                           cantidad, null, false);
        }

        /// <summary>Guarda el producto y, si se indicó, su foto.</summary>
        public ResultadoGuardado Guardar(string nombre, string codigoBarras, string categoria,
                                         string unidad, string medida, string precio, string cantidad,
                                         byte[] foto, bool cambiarFoto)
        {
            nombre = (nombre ?? string.Empty).Trim();
            codigoBarras = (codigoBarras ?? string.Empty).Trim();
            categoria = (categoria ?? string.Empty).Trim();
            unidad = (unidad ?? string.Empty).Trim();

            if (nombre.Length == 0)
                return new ResultadoGuardado
                {
                    Ok = false, Titulo = "Datos incompletos",
                    Mensaje = "Ingrese el nombre del producto."
                };

            decimal medidaValor = 0m;
            if (!string.IsNullOrWhiteSpace(medida) &&
                (!LeerDecimal(medida, out medidaValor) || medidaValor < 0m))
                return new ResultadoGuardado
                {
                    Ok = false, Titulo = "Datos inválidos",
                    Mensaje = "Ingrese una medida válida (número mayor o igual a 0) o déjela vacía."
                };
            if (string.IsNullOrWhiteSpace(medida)) medidaValor = 0m;

            decimal precioValor;
            if (!LeerDecimal(precio, out precioValor) || precioValor < 0m)
                return new ResultadoGuardado
                {
                    Ok = false, Titulo = "Datos inválidos",
                    Mensaje = "Ingrese un precio válido (número mayor o igual a 0)."
                };

            int cantidadValor;
            if (!int.TryParse((cantidad ?? string.Empty).Trim(), out cantidadValor) || cantidadValor < 0)
                return new ResultadoGuardado
                {
                    Ok = false, Titulo = "Datos inválidos",
                    Mensaje = "Ingrese una cantidad válida (número entero mayor o igual a 0)."
                };

            Producto producto = new Producto
            {
                Nombre = nombre,
                CodigoBarras = codigoBarras.Length == 0 ? null : codigoBarras,
                Categoria = categoria.Length == 0 ? "Sin categoría" : categoria,
                Unidad = unidad.Length == 0 ? "Unidad" : unidad,
                Medida = medidaValor,
                Precio = precioValor,
                Cantidad = cantidadValor,
                Foto = cambiarFoto ? foto : null,
                FechaIngreso = DateTime.Now
            };

            try
            {
                Producto existente = codigoBarras.Length == 0 ? null : BuscarPorCodigo(codigoBarras);
                string accion;

                if (existente != null)
                {
                    producto.Id = existente.Id;
                    producto.FechaIngreso = existente.FechaIngreso;
                    if (!cambiarFoto) producto.Foto = existente.Foto;
                    productos.Actualizar(producto);
                    accion = "actualizado";
                }
                else
                {
                    producto.Id = productos.Insertar(producto);
                    accion = "agregado";
                }

                return new ResultadoGuardado
                {
                    Ok = true,
                    Accion = accion,
                    Producto = producto,
                    Titulo = "Éxito",
                    Mensaje = "Producto " + accion + " correctamente: " + producto.Nombre
                };
            }
            catch (Exception ex)
            {
                return new ResultadoGuardado
                {
                    Ok = false,
                    Titulo = "Error de conexión",
                    Mensaje = "No se pudo guardar en MariaDB.\n\n" +
                              "Verifique que el servidor esté encendido (127.0.0.1:3306).\n\n" +
                              "Detalle: " + ex.Message
                };
            }
        }

        private static bool LeerDecimal(string texto, out decimal valor)
        {
            return decimal.TryParse((texto ?? string.Empty).Trim(), NumberStyles.Number,
                       CultureInfo.CurrentCulture, out valor) ||
                   decimal.TryParse((texto ?? string.Empty).Trim(), NumberStyles.Number,
                       CultureInfo.InvariantCulture, out valor);
        }
    }
}
