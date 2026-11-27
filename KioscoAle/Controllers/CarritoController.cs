using System;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using KioscoAle.Data;

namespace KioscoAle
{
    /// <summary>
    /// Controlador del carrito de CAJA: administra los ítems, calcula totales,
    /// cobra guardando la venta en MariaDB y publica el ticket para el teléfono.
    /// </summary>
    public class CarritoController
    {
        private readonly VentaRepository ventas = new VentaRepository();
        private readonly BindingList<ItemVenta> items = new BindingList<ItemVenta>();
        private int ultimoNumero;

        /// <summary>Lista enlazable que la vista usa como DataSource del DataGridView.</summary>
        public BindingList<ItemVenta> Items { get { return items; } }

        /// <summary>
        /// Agrega un producto; si ya está, suma una unidad. Devuelve null si salió
        /// bien o el motivo por el que no se pudo agregar (sin stock, por ejemplo).
        /// </summary>
        public string Agregar(Producto producto)
        {
            if (producto == null)
                return "No se recibió un producto válido.";

            if (producto.Cantidad <= 0)
                return "SIN STOCK · " + producto.Nombre +
                       " no tiene unidades disponibles en el almacén.";

            ItemVenta existente = items.FirstOrDefault(
                i => (producto.Id > 0 && i.IdProducto == producto.Id) ||
                     (!string.IsNullOrWhiteSpace(producto.CodigoBarras) &&
                      string.Equals(i.CodigoBarras, producto.CodigoBarras, StringComparison.Ordinal)));

            if (existente != null)
            {
                if (existente.Cantidad + 1m > producto.Cantidad)
                    return "STOCK INSUFICIENTE · " + producto.Nombre +
                           " tiene " + producto.Cantidad + " unidad(es) en el almacén.";

                existente.Cantidad += 1m;
                return null;
            }

            items.Add(new ItemVenta
            {
                CodigoBarras = producto.CodigoBarras,
                IdProducto = producto.Id,
                Nombre = producto.Nombre,
                Categoria = producto.Categoria,
                Unidad = producto.Unidad,
                Medida = producto.Medida,
                PrecioUnitario = producto.Precio,
                Cantidad = 1m,
                Foto = producto.Foto
            });
            return null;
        }

        public void Quitar(int indice)
        {
            if (indice >= 0 && indice < items.Count) items.RemoveAt(indice);
        }

        public void Vaciar()
        {
            items.Clear();
        }

        public bool HayItems { get { return items.Count > 0; } }

        public void CalcularTotales(out int articulos, out decimal unidades, out decimal total)
        {
            articulos = items.Count;
            unidades = items.Sum(i => i.Cantidad);
            total = items.Sum(i => i.Subtotal);
        }

        public static string Resumen(int articulos, decimal unidades)
        {
            return articulos + " artículo(s) · " +
                   unidades.ToString("0.##", CultureInfo.CurrentCulture) + " unidad(es)";
        }

        public static string Detalle(Producto p)
        {
            string medida = string.IsNullOrEmpty(p.Unidad)
                ? string.Empty
                : " · " + p.Unidad + " " + p.Medida.ToString("0.##", CultureInfo.CurrentCulture);
            return (p.Nombre ?? string.Empty) + medida +
                   " · $ " + p.Precio.ToString("N2", CultureInfo.CurrentCulture);
        }

        /// <summary>Cobra la venta, la guarda en MariaDB y publica el ticket.</summary>
        public ResultadoCobro Cobrar()
        {
            DateTime fecha = DateTime.Now;
            int articulos;
            decimal unidades;
            decimal total;
            CalcularTotales(out articulos, out unidades, out total);

            // El stock del almacén cuenta unidades enteras: se rechazan
            // cantidades fraccionarias para que el descuento sea exacto.
            if (items.Any(i => i.Cantidad != Math.Truncate(i.Cantidad)))
                return new ResultadoCobro
                {
                    Ok = false,
                    Titulo = "CAJA",
                    Mensaje = "Las cantidades deben ser números enteros. Revise la tabla antes de cobrar."
                };

            Venta venta = new Venta
            {
                Numero = SiguienteNumero(),
                Fecha = fecha,
                Items = items.Select(Clonar).ToList(),
                Total = total,
                CantidadArticulos = articulos,
                Unidades = unidades,
                EmpleadoId = SesionActual.EsAdmin ? (long?)null : SesionActual.EmpleadoId,
                EmpleadoNombre = SesionActual.EsAdmin ? "Administrador" : SesionActual.Nombre,
                Comision = ConfiguracionNegocio.CalcularComision(total)
            };

            string errorGuardado = null;
            try
            {
                // INSERT de venta + ítems y UPDATE de stock van juntos: si
                // falta stock, la transacción se revierte y el carrito sigue.
                venta.Id = ventas.Insertar(venta);
                ultimoNumero = venta.Numero;
            }
            catch (Exception ex)
            {
                errorGuardado = ex.Message;
            }

            if (errorGuardado != null)
            {
                return new ResultadoCobro
                {
                    Ok = false,
                    Venta = venta,
                    Titulo = "CAJA",
                    Mensaje = "No se cobró la venta. El carrito se conservó:\n" + errorGuardado
                };
            }

            string texto = Ticket.Texto(venta.Items, total, venta.Numero, fecha,
                                        venta.EmpleadoNombre, venta.Comision);
            string html = Ticket.Html(venta.Items, total, venta.Numero, fecha,
                                      venta.EmpleadoNombre, venta.Comision);
            EscaneoService.PublicarTicket(html, texto);

            items.Clear();

            return new ResultadoCobro
            {
                Ok = true,
                Venta = venta,
                TicketTexto = texto,
                TicketHtml = html,
                UrlTicket = EscaneoService.UrlBase + "ticket",
                Titulo = "CAJA",
                Mensaje = "Venta cobrada. El stock se descontó y el ticket ya está en el teléfono."
            };
        }

        private int SiguienteNumero()
        {
            try
            {
                return ventas.SiguienteNumero();
            }
            catch
            {
                return ultimoNumero + 1;
            }
        }

        private static ItemVenta Clonar(ItemVenta i)
        {
            return new ItemVenta
            {
                CodigoBarras = i.CodigoBarras,
                IdProducto = i.IdProducto,
                Nombre = i.Nombre,
                Categoria = i.Categoria,
                Unidad = i.Unidad,
                Medida = i.Medida,
                PrecioUnitario = i.PrecioUnitario,
                Cantidad = i.Cantidad,
                Foto = i.Foto
            };
        }
    }
}
