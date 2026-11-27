using System;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KioscoAle
{
    
    public partial class Agregar : Form
    {
        private readonly ProductoController controlador = new ProductoController();
        private byte[] fotoProducto;
        private bool fotoCambiada;
        private System.Drawing.Image fotoVista;

        public Agregar()
        {
            InitializeComponent();
        }


        private void Agregar_Load(object sender, EventArgs e)
        {
            if (cboCategoria.Items.Count == 0)
                foreach (string categoria in controlador.Categorias)
                    cboCategoria.Items.Add(categoria);

            if (cboUnidad.Items.Count == 0)
            {
                foreach (string unidad in controlador.Unidades)
                    cboUnidad.Items.Add(unidad);
                cboUnidad.SelectedIndex = 0;
            }

            EscaneoController.Registrar(EscaneoService.DestinoAgregar, AlRecibirEscaneo);

            MostrarEstadoEscaneo();
            MostrarFoto(null);
            txtCodigo.Focus();
        }

        private void Agregar_FormClosed(object sender, FormClosedEventArgs e)
        {
            EscaneoController.Desregistrar(EscaneoService.DestinoAgregar, AlRecibirEscaneo);
            if (fotoVista != null) fotoVista.Dispose();
        }

        private void MostrarEstadoEscaneo()
        {
            if (EscaneoService.Activo)
            {
                lblEscaneo.Text = "Escaneo activo. En el teléfono abre: " +
                                  EscaneoService.UrlBase + "agregar  (canal AGREGAR).";
            }
            else
            {
                string detalle = string.IsNullOrEmpty(EscaneoService.UltimoError)
                    ? "no iniciado"
                    : EscaneoService.UltimoError;
                lblEscaneo.Text = "Escaneo no disponible (" + detalle + ").";
            }
        }


        private void AlRecibirEscaneo(CodigoEscaneadoEventArgs e)
        {
            if (IsDisposed || !IsHandleCreated || string.IsNullOrWhiteSpace(e.Codigo))
                return;

            try
            {
                BeginInvoke((Action)(() => ProcesarCodigo(e.Codigo, e.Producto, e)));
            }
            catch (ObjectDisposedException) { }
            catch (InvalidOperationException) { }
        }

        private void txtCodigo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                BuscarCodigoManual();
            }
        }

        private void btnBuscarCodigo_Click(object sender, EventArgs e)
        {
            BuscarCodigoManual();
        }

        private void BuscarCodigoManual()
        {
            string codigo = txtCodigo.Text.Trim();
            if (codigo.Length == 0)
            {
                MessageBox.Show("Escriba o escanee un código de barras.", "Sin código",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtCodigo.Focus();
                return;
            }

            ProcesarCodigo(codigo, controlador.BuscarPorCodigo(codigo), null);
        }

        private void ProcesarCodigo(string codigo, Producto producto, CodigoEscaneadoEventArgs aviso)
        {
            txtCodigo.Text = codigo;

            if (producto != null)
            {
                RellenarConProductoLocal(producto);
                if (aviso != null) aviso.Confirmar(true, true, lblEstado.Text);
                return;
            }

            LimpiarDatos();
            string mensaje = "Código " + codigo +
                             " recibido. Cargando datos del producto en AGREGAR...";
            lblEstado.Text = mensaje;
            TraerAlFrente();
            BuscarEnInternetAsync(codigo);

            if (aviso != null) aviso.Confirmar(true, true, mensaje);
        }

        private void RellenarConProductoLocal(Producto producto)
        {
            txtNombre.Text = producto.Nombre ?? string.Empty;
            cboCategoria.Text = producto.Categoria ?? string.Empty;
            SeleccionarUnidad(producto.Unidad);
            txtMedida.Text = producto.Medida == 0m
                ? string.Empty
                : producto.Medida.ToString(CultureInfo.CurrentCulture);

            txtPrecio.Clear();
            txtCantidad.Clear();
            fotoProducto = producto.Foto;
            fotoCambiada = false;
            MostrarFoto(fotoProducto);

            lblEstado.Text = "Producto encontrado en la base: " + producto.Nombre +
                             " (complete precio y cantidad).";
            TraerAlFrente();
            txtPrecio.Focus();
        }

        private void BuscarEnInternetAsync(string codigo)
        {
            Task.Run(() =>
            {
                DatosProductoInternet datos = controlador.BuscarEnInternet(codigo);

                if (IsDisposed || !IsHandleCreated)
                    return;

                try
                {
                    BeginInvoke((Action)(() => AplicarDatosInternet(codigo, datos)));
                }
                catch (ObjectDisposedException) { }
                catch (InvalidOperationException) { }
            });
        }

        private void AplicarDatosInternet(string codigo, DatosProductoInternet datos)
        {
            if (IsDisposed) return;

            if (!string.Equals(txtCodigo.Text.Trim(), codigo, StringComparison.Ordinal))
                return;

            if (datos != null)
            {
                txtNombre.Text = datos.Nombre ?? string.Empty;
                if (!string.IsNullOrEmpty(datos.Categoria))
                    cboCategoria.Text = datos.Categoria;
                if (!string.IsNullOrEmpty(datos.Unidad))
                    SeleccionarUnidad(datos.Unidad);
                if (datos.Medida > 0m)
                    txtMedida.Text = datos.Medida.ToString(CultureInfo.CurrentCulture);

                lblEstado.Text = "Datos obtenidos de internet (" + datos.Fuente + "): " +
                                 datos.Nombre + ". Complete precio y cantidad.";
            }
            else
            {
                lblEstado.Text = "Código " + codigo +
                                 ": no se encontró en internet. Complete los datos a mano.";
            }

            txtPrecio.Focus();
        }

        private void TraerAlFrente()
        {
            try
            {
                if (WindowState == FormWindowState.Minimized)
                    WindowState = FormWindowState.Normal;
                Activate();
                BringToFront();
            }
            catch { }
        }

        private void SeleccionarUnidad(string unidad)
        {
            if (string.IsNullOrEmpty(unidad))
            {
                if (cboUnidad.Items.Count > 0)
                    cboUnidad.SelectedIndex = 0;
                return;
            }

            int indice = cboUnidad.FindStringExact(unidad);
            if (indice >= 0)
                cboUnidad.SelectedIndex = indice;
            else
            {
                cboUnidad.Items.Add(unidad);
                cboUnidad.SelectedItem = unidad;
            }
        }


        private void btnElegirFoto_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Filter = "Imágenes (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp";
                dlg.Title = "Foto del producto";
                if (dlg.ShowDialog(this) != DialogResult.OK)
                    return;

                try
                {
                    fotoProducto = FotoProducto.DesdeArchivo(dlg.FileName);
                    fotoCambiada = true;
                    MostrarFoto(fotoProducto);
                    lblEstado.Text = "Foto lista para guardar con el producto.";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("No se pudo usar la foto: " + ex.Message, "Imagen",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void btnQuitarFoto_Click(object sender, EventArgs e)
        {
            fotoProducto = null;
            fotoCambiada = true;
            MostrarFoto(null);
            lblEstado.Text = "La foto se quitará al guardar el producto.";
        }

        private void MostrarFoto(byte[] bytes)
        {
            if (fotoVista != null)
            {
                picFoto.Image = null;
                fotoVista.Dispose();
                fotoVista = null;
            }

            fotoVista = FotoProducto.AImagen(bytes);
            picFoto.Image = fotoVista;
            lblFotoEstado.Text = fotoVista == null ? "Sin foto" : "Foto cargada";
        }


        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string unidad = cboUnidad.SelectedItem == null ? "Unidad" : cboUnidad.SelectedItem.ToString();

            ResultadoGuardado resultado = controlador.Guardar(
                txtNombre.Text, txtCodigo.Text, cboCategoria.Text, unidad,
                txtMedida.Text, txtPrecio.Text, txtCantidad.Text,
                fotoProducto, fotoCambiada);

            lblEstado.Text = resultado.Mensaje.Replace("\n", " ");
            MessageBox.Show(resultado.Mensaje, resultado.Titulo, MessageBoxButtons.OK,
                resultado.Ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (!resultado.Ok) return;

            LimpiarCampos();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            txtCodigo.Clear();
            LimpiarDatos();
            txtCodigo.Focus();
        }

        private void LimpiarDatos()
        {
            txtNombre.Clear();
            txtMedida.Clear();
            txtPrecio.Clear();
            txtCantidad.Clear();
            cboCategoria.Text = string.Empty;
            if (cboUnidad.Items.Count > 0)
                cboUnidad.SelectedIndex = 0;
            fotoProducto = null;
            fotoCambiada = false;
            MostrarFoto(null);
        }
    }
}
