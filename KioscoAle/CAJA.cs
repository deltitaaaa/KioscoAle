using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace KioscoAle
{
    /// <summary>
    /// Vista del cajero: recibe códigos del teléfono (canal CAJA), permite
    /// editar la cantidad de cada artículo, muestra su foto y cobra la venta.
    /// </summary>
    public partial class CAJA : Form
    {
        private readonly CarritoController controlador = new CarritoController();
        private readonly ProductoController productos = new ProductoController();
        private Image fotoActual;

        public CAJA()
        {
            InitializeComponent();

            dgvVenta.DataSource = controlador.Items;
            colMedida.DefaultCellStyle.Format = "0.##";
            colPrecio.DefaultCellStyle.Format = "N2";
            colSubtotal.DefaultCellStyle.Format = "N2";
            colCantidad.DefaultCellStyle.Format = "0";

            ActualizarTotales();
            ActualizarControlesCantidad();
            EscribirMensaje(string.Empty, Tema.Texto);
        }

        private void CAJA_Load(object sender, EventArgs e)
        {
            EscaneoController.Registrar(EscaneoService.DestinoCaja, AlRecibirEscaneo);
            MostrarEstado();
            txtCodigo.Focus();
        }

        private void CAJA_FormClosed(object sender, FormClosedEventArgs e)
        {
            EscaneoController.Desregistrar(EscaneoService.DestinoCaja, AlRecibirEscaneo);
            if (fotoActual != null) fotoActual.Dispose();
        }

        // ------------------------------------------------------------------
        //  Escaneo desde el teléfono
        // ------------------------------------------------------------------

        private void AlRecibirEscaneo(CodigoEscaneadoEventArgs e)
        {
            if (IsDisposed || !IsHandleCreated || string.IsNullOrWhiteSpace(e.Codigo))
                return;

            try
            {
                BeginInvoke((Action)(() => ProcesarEscaneo(e)));
            }
            catch (ObjectDisposedException) { }
            catch (InvalidOperationException) { }
        }

        private void ProcesarEscaneo(CodigoEscaneadoEventArgs e)
        {
            bool ok;
            string mensaje = AgregarAlCarrito(e.Producto, e.Codigo, out ok);

            // Confirmación real: el teléfono verá exactamente este texto y el
            // mismo estado (verde/rojo) que la caja.
            e.Confirmar(ok, true, mensaje);
        }

        // ------------------------------------------------------------------
        //  Carga manual (por si el teléfono no está disponible)
        // ------------------------------------------------------------------

        private void btnAgregarCodigo_Click(object sender, EventArgs e)
        {
            BuscarCodigoManual();
        }

        private void txtCodigo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                BuscarCodigoManual();
            }
        }

        private void BuscarCodigoManual()
        {
            string codigo = txtCodigo.Text.Trim();
            if (codigo.Length == 0)
            {
                EscribirMensaje("Escribe o escanea un código de barras.", Tema.TextoSuave);
                return;
            }

            Producto producto = productos.BuscarPorCodigo(codigo);
            bool ok;
            AgregarAlCarrito(producto, codigo, out ok);
            if (ok)
            {
                txtCodigo.Clear();
                txtCodigo.Focus();
            }
        }

        /// <summary>
        /// Agrega al carrito, devuelve el mensaje para la vista y el teléfono
        /// e indica en <paramref name="ok"/> si la operación salió bien.
        /// </summary>
        private string AgregarAlCarrito(Producto producto, string codigo, out bool ok)
        {
            ok = false;

            if (producto == null)
            {
                string mensaje = "PRODUCTO NO REGISTRADO · Código " + codigo +
                                 " — debe darlo de alta en AGREGAR antes de venderlo.";
                EscribirMensaje(mensaje, Tema.Rojo);
                MostrarFoto(null, string.Empty);
                return mensaje;
            }

            string error = controlador.Agregar(producto);
            if (error != null)
            {
                EscribirMensaje(error, Tema.Rojo);
                MostrarFoto(producto.Foto, producto.Nombre);
                return error;
            }

            ok = true;
            string aviso = "Agregado: " + CarritoController.Detalle(producto) +
                           " · stock en almacén: " + producto.Cantidad;
            EscribirMensaje(aviso, Tema.Verde);
            MostrarFoto(producto.Foto, producto.Nombre);
            ActualizarTotales();
            IrUltimaFila();
            return aviso;
        }

        // ------------------------------------------------------------------
        //  Edición de cantidad
        // ------------------------------------------------------------------

        private void dgvVenta_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            if (e.ColumnIndex != colCantidad.Index || e.RowIndex < 0)
                return;

            decimal valor;
            string texto = Convert.ToString(e.FormattedValue);
            if (!decimal.TryParse(texto, NumberStyles.Number, CultureInfo.CurrentCulture, out valor) ||
                valor < 0m || valor != Math.Truncate(valor))
            {
                e.Cancel = true;
                EscribirMensaje(
                    "La cantidad debe ser un número entero mayor o igual a cero.", Tema.Rojo);
            }
        }

        private void dgvVenta_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == colCantidad.Index && e.RowIndex >= 0)
            {
                ActualizarTotales();
                ActualizarControlesCantidad();
            }
        }

        private void dgvVenta_SelectionChanged(object sender, EventArgs e)
        {
            ActualizarControlesCantidad();
        }

        private void ActualizarControlesCantidad()
        {
            DataGridViewRow fila = dgvVenta.CurrentRow;
            bool hayFila = fila != null && fila.DataBoundItem is ItemVenta;
            numCantidad.Enabled = hayFila;
            btnMenos.Enabled = hayFila;
            btnMas.Enabled = hayFila;
            btnAplicarCantidad.Enabled = hayFila;

            if (!hayFila)
            {
                numCantidad.Value = 0m;
                lblCantidadAyuda.Text = "Seleccione un artículo de la tabla para cambiar su cantidad.";
                return;
            }

            ItemVenta item = (ItemVenta)fila.DataBoundItem;
            numCantidad.Value = Math.Min(numCantidad.Maximum,
                Math.Max(numCantidad.Minimum, item.Cantidad));
            lblCantidadAyuda.Text = item.Nombre + " · precio unitario $ " +
                                    item.PrecioUnitario.ToString("N2", CultureInfo.CurrentCulture) +
                                    " · subtotal $ " + item.Subtotal.ToString("N2", CultureInfo.CurrentCulture);
        }

        private void btnMenos_Click(object sender, EventArgs e)
        {
            numCantidad.Value = Math.Max(numCantidad.Minimum, numCantidad.Value - 1m);
        }

        private void btnMas_Click(object sender, EventArgs e)
        {
            numCantidad.Value = Math.Min(numCantidad.Maximum, numCantidad.Value + 1m);
        }

        private void btnAplicarCantidad_Click(object sender, EventArgs e)
        {
            DataGridViewRow fila = dgvVenta.CurrentRow;
            if (fila == null || !(fila.DataBoundItem is ItemVenta))
            {
                EscribirMensaje("Seleccione un artículo de la tabla.", Tema.TextoSuave);
                return;
            }

            ItemVenta item = (ItemVenta)fila.DataBoundItem;
            item.Cantidad = Math.Max(0m, Math.Truncate(numCantidad.Value));
            dgvVenta.Refresh();
            ActualizarTotales();
            ActualizarControlesCantidad();
            EscribirMensaje("Cantidad actualizada: " + item.Nombre + " × " +
                            item.Cantidad.ToString("0", CultureInfo.CurrentCulture), Tema.Verde);
        }

        // ------------------------------------------------------------------
        //  Carrito
        // ------------------------------------------------------------------

        private void btnQuitar_Click(object sender, EventArgs e)
        {
            if (dgvVenta.CurrentRow == null)
            {
                EscribirMensaje("Selecciona un artículo de la tabla para quitarlo.", Tema.TextoSuave);
                return;
            }

            controlador.Quitar(dgvVenta.CurrentRow.Index);
            ActualizarTotales();
            ActualizarControlesCantidad();
            EscribirMensaje("Artículo quitado de la venta.", Tema.TextoSuave);
        }

        private void btnVaciar_Click(object sender, EventArgs e)
        {
            if (!controlador.HayItems) return;

            if (MessageBox.Show("¿Vaciar todos los artículos de la venta?", "CAJA",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            controlador.Vaciar();
            ActualizarTotales();
            ActualizarControlesCantidad();
            MostrarFoto(null, string.Empty);
            EscribirMensaje("Venta vacía. Puedes empezar de nuevo.", Tema.TextoSuave);
        }

        private void ActualizarTotales()
        {
            int articulos;
            decimal unidades;
            decimal total;
            controlador.CalcularTotales(out articulos, out unidades, out total);

            lblResumen.Text = CarritoController.Resumen(articulos, unidades);
            lblTotal.Text = Money(total);
            btnCobrar.Enabled = controlador.HayItems;
        }

        private void IrUltimaFila()
        {
            if (dgvVenta.Rows.Count == 0) return;

            dgvVenta.CurrentCell = dgvVenta.Rows[dgvVenta.Rows.Count - 1].Cells[1];
            dgvVenta.FirstDisplayedScrollingRowIndex = Math.Max(
                0, dgvVenta.Rows.Count - dgvVenta.DisplayedRowCount(false));
        }

        // ------------------------------------------------------------------
        //  Foto del artículo
        // ------------------------------------------------------------------

        private void MostrarFoto(byte[] bytes, string nombre)
        {
            if (fotoActual != null)
            {
                picFoto.Image = null;
                fotoActual.Dispose();
                fotoActual = null;
            }

            fotoActual = FotoProducto.AImagen(bytes);
            picFoto.Image = fotoActual;
            lblFotoProducto.Text = string.IsNullOrWhiteSpace(nombre)
                ? "Sin foto cargada"
                : nombre;
        }

        // ------------------------------------------------------------------
        //  Cobro y ticket
        // ------------------------------------------------------------------

        private void btnCobrar_Click(object sender, EventArgs e)
        {
            if (!controlador.HayItems)
            {
                EscribirMensaje("No hay artículos en la venta.", Tema.Rojo);
                return;
            }

            ResultadoCobro resultado = controlador.Cobrar();
            EscribirMensaje(resultado.Mensaje, resultado.Ok ? Tema.Verde : Tema.Rojo);

            if (!resultado.Ok)
            {
                MessageBox.Show(resultado.Mensaje, resultado.Titulo,
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                ActualizarTotales();
                return;
            }

            lblTicketUrl.Text = "Ticket Nro. " + resultado.Venta.Numero.ToString("00000") +
                                " disponible en el teléfono: " + resultado.UrlTicket +
                                "  (texto: /ticket.txt)";
            MostrarFoto(null, string.Empty);
            ActualizarTotales();
            ActualizarControlesCantidad();
        }

        // ------------------------------------------------------------------
        //  Estado y mensajes
        // ------------------------------------------------------------------

        private void MostrarEstado()
        {
            if (EscaneoService.Activo)
            {
                lblEstado.Text = "Escaneo activo · abre " + EscaneoService.UrlBase +
                                 "caja en el teléfono (canal CAJA) para escanear.";
                lblEstado.ForeColor = Tema.Verde;
            }
            else
            {
                lblEstado.Text = "Escaneo no disponible · usa el campo de código manual." +
                                 (string.IsNullOrEmpty(EscaneoService.UltimoError)
                                     ? string.Empty
                                     : " (" + EscaneoService.UltimoError + ")");
                lblEstado.ForeColor = Tema.Rojo;
            }
        }

        private void EscribirMensaje(string texto, Color color)
        {
            lblMensaje.Text = texto;
            lblMensaje.ForeColor = color;
        }

        private static string Money(decimal valor)
        {
            return "$ " + valor.ToString("N2", CultureInfo.CurrentCulture);
        }
    }
}
