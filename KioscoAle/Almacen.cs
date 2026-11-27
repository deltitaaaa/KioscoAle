using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace KioscoAle
{
    /// <summary>Vista del almacén: muestra la lista, la foto del producto y permite cambiarla.</summary>
    public partial class Almacen : Form
    {
        private readonly ProductoController controlador = new ProductoController();
        private Image fotoActual;

        public Almacen()
        {
            InitializeComponent();
        }

        private void Almacen_Load(object sender, EventArgs e)
        {
            CargarProductos(string.Empty);
        }

        private void Almacen_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (fotoActual != null) fotoActual.Dispose();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            txtBuscar.Clear();
            CargarProductos(string.Empty);
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            CargarProductos(txtBuscar.Text.Trim());
        }

        private void CargarProductos(string filtroNombre)
        {
            try
            {
                List<Producto> productos = controlador.Listar(filtroNombre);

                dgvProductos.DataSource = null;
                dgvProductos.DataSource = productos;
                ConfigurarColumnas();

                lblEstado.Text = controlador.DescripcionListado(filtroNombre, productos.Count);
                dgvProductos_SelectionChanged(this, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                dgvProductos.DataSource = null;
                lblEstado.Text = "Sin conexión con MariaDB";
                MostrarFoto(null, string.Empty);

                MessageBox.Show(
                    "No se pudo leer la base de datos MariaDB.\n\n" +
                    "Verifique que el servidor esté encendido (127.0.0.1:3306).\n\n" +
                    "Detalle: " + ex.Message,
                    "Error de conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>Nombres amigables y formato de las columnas generadas automáticamente.</summary>
        private void ConfigurarColumnas()
        {
            if (dgvProductos.Columns["Id"] != null)
                dgvProductos.Columns["Id"].Visible = false;

            // La foto se muestra en el panel lateral, no como texto en la grilla.
            if (dgvProductos.Columns["Foto"] != null)
                dgvProductos.Columns["Foto"].Visible = false;

            if (dgvProductos.Columns["Nombre"] != null)
                dgvProductos.Columns["Nombre"].HeaderText = "Producto";

            if (dgvProductos.Columns["CodigoBarras"] != null)
                dgvProductos.Columns["CodigoBarras"].HeaderText = "Código de barras";

            if (dgvProductos.Columns["Categoria"] != null)
                dgvProductos.Columns["Categoria"].HeaderText = "Categoría";

            if (dgvProductos.Columns["Unidad"] != null)
                dgvProductos.Columns["Unidad"].HeaderText = "Unidad";

            if (dgvProductos.Columns["Medida"] != null)
            {
                dgvProductos.Columns["Medida"].HeaderText = "Medida";
                dgvProductos.Columns["Medida"].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleRight;
            }

            if (dgvProductos.Columns["Precio"] != null)
            {
                dgvProductos.Columns["Precio"].HeaderText = "Precio";
                dgvProductos.Columns["Precio"].DefaultCellStyle.Format =
                    CultureInfo.CurrentCulture.NumberFormat.CurrencySymbol + " #,##0.00";
                dgvProductos.Columns["Precio"].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleRight;
            }

            if (dgvProductos.Columns["Cantidad"] != null)
            {
                dgvProductos.Columns["Cantidad"].HeaderText = "Cantidad";
                dgvProductos.Columns["Cantidad"].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleRight;
            }

            if (dgvProductos.Columns["FechaIngreso"] != null)
            {
                dgvProductos.Columns["FechaIngreso"].HeaderText = "Fecha de ingreso";
                dgvProductos.Columns["FechaIngreso"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            }
        }

        private void dgvProductos_SelectionChanged(object sender, EventArgs e)
        {
            Producto producto = ProductoSeleccionado();
            if (producto == null)
            {
                MostrarFoto(null, string.Empty);
                return;
            }

            MostrarFoto(producto.Foto, producto.Nombre);
        }

        private Producto ProductoSeleccionado()
        {
            if (dgvProductos.CurrentRow == null) return null;
            return dgvProductos.CurrentRow.DataBoundItem as Producto;
        }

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
            lblFotoProducto.Text = string.IsNullOrWhiteSpace(nombre) ? "Sin foto cargada" : nombre;
        }

        private void btnFoto_Click(object sender, EventArgs e)
        {
            Producto producto = ProductoSeleccionado();
            if (producto == null)
            {
                MessageBox.Show("Seleccione un producto de la lista.", "Almacén",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Filter = "Imágenes (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp";
                dlg.Title = "Foto de " + producto.Nombre;
                if (dlg.ShowDialog(this) != DialogResult.OK)
                    return;

                try
                {
                    ResultadoOperacion resultado =
                        controlador.GuardarFoto(producto.Id, FotoProducto.DesdeArchivo(dlg.FileName));
                    lblEstado.Text = resultado.Mensaje.Replace("\n", " ");
                    CargarProductos(txtBuscar.Text.Trim());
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
            Producto producto = ProductoSeleccionado();
            if (producto == null)
            {
                MessageBox.Show("Seleccione un producto de la lista.", "Almacén",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (producto.Foto == null)
            {
                lblEstado.Text = "El producto seleccionado no tiene foto.";
                return;
            }

            ResultadoOperacion resultado = controlador.GuardarFoto(producto.Id, null);
            lblEstado.Text = resultado.Mensaje.Replace("\n", " ");
            CargarProductos(txtBuscar.Text.Trim());
        }
    }
}
