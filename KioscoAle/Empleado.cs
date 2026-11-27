using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace KioscoAle
{
    public partial class Empleado : Form
    {
        private readonly EmpleadoController controlador = new EmpleadoController();

        public Empleado()
        {
            InitializeComponent();

            colUnidades.DefaultCellStyle.Format = "0.##";
            colTotal.DefaultCellStyle.Format = "N2";
            colComision.DefaultCellStyle.Format = "N2";
            colPromedio.DefaultCellStyle.Format = "N2";
        }

        private void Empleado_Load(object sender, EventArgs e)
        {
            if (controlador.EsAdministrador)
            {
                lblAviso.Text = controlador.Aviso;
                lblAviso.ForeColor = Tema.Verde;
                panelAlta.Visible = true;
                dgvEmpleados.Visible = true;
                btnActualizar.Visible = true;
                panelPropio.Visible = false;
                CargarInformes();
                txtNombreEmpleado.Focus();
            }
            else
            {
                lblAviso.Text = controlador.Aviso;
                lblAviso.ForeColor = Tema.TextoSuave;
                panelAlta.Visible = false;
                dgvEmpleados.Visible = false;
                btnActualizar.Visible = false;
                panelPropio.Visible = true;

                lblPropioNombre.Text = "Empleado: " + SesionActual.Nombre;
                lblPropioDNI.Text = "DNI: " + SesionActual.DNI;
                lblPropioDetalle.Text = "Ingresó a las " + SesionActual.InicioSesion.ToString("dd/MM/yyyy HH:mm") +
                                        " · Comisión: " + ConfiguracionNegocio.PorcentajeComision.ToString("0.##") + "%";
                Escribir("El informe de ventas solo lo puede ver el administrador.", Tema.TextoSuave);
            }
        }


        private void btnGuardarEmpleado_Click(object sender, EventArgs e)
        {
            if (!controlador.EsAdministrador) return;

            ResultadoOperacion resultado = controlador.Alta(
                txtNombreEmpleado.Text, txtDniEmpleado.Text);
            Escribir(resultado.Mensaje, resultado.Ok ? Tema.Verde : Tema.Rojo);

            if (!resultado.Ok) return;

            txtNombreEmpleado.Clear();
            txtDniEmpleado.Clear();
            CargarInformes();
            txtNombreEmpleado.Focus();
        }

        private void btnActivarEmpleado_Click(object sender, EventArgs e)
        {
            if (!controlador.EsAdministrador || dgvEmpleados.CurrentRow == null)
            {
                Escribir("Seleccioná un empleado de la tabla.", Tema.TextoSuave);
                return;
            }

            string dni = Convert.ToString(dgvEmpleados.CurrentRow.Cells[colDNI.Index].Value);
            ResultadoOperacion resultado = controlador.AlternarEstado(dni);
            Escribir(resultado.Mensaje, resultado.Ok ? Tema.Verde : Tema.Rojo);

            if (resultado.Ok) CargarInformes();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            CargarInformes();
            Escribir("Informe actualizado.", Tema.TextoSuave);
        }

        private void CargarInformes()
        {
            try
            {
                List<FilaEmpleado> filas = controlador.ObtenerInforme();
                dgvEmpleados.DataSource = null;
                dgvEmpleados.DataSource = filas;
            }
            catch (Exception ex)
            {
                Escribir("No se pudo cargar el informe: " + ex.Message, Tema.Rojo);
            }
        }

        private void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            SesionActual.Cerrar();

            Close();
            Form menu = Application.OpenForms["Inicio"];
            if (menu != null) menu.Close();

            Form login = Application.OpenForms["Form1"];
            if (login != null)
            {
                login.Show();
                login.BringToFront();
            }
        }

        private void Escribir(string texto, Color color)
        {
            lblMensaje.Text = texto;
            lblMensaje.ForeColor = color;
        }
    }
}
