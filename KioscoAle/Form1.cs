using System.Windows.Forms;

namespace KioscoAle
{
    /// <summary>Vista de inicio de sesión: solo lee los campos y muestra el resultado.</summary>
    public partial class Form1 : Form
    {
        private readonly LoginController controlador = new LoginController();

        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, System.EventArgs e)
        {
        }

        private void textBox1_TextChanged(object sender, System.EventArgs e)
        {
        }

        private void btnIngresar_Click(object sender, System.EventArgs e)
        {
            ResultadoOperacion resultado = controlador.Ingresar(txtDNI.Text, txtNombre.Text);

            if (!resultado.Ok)
            {
                MessageBox.Show(resultado.Mensaje, resultado.Titulo,
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                if (resultado.Titulo == "Kiosco Ale" &&
                    resultado.Mensaje.StartsWith("Ingresa también tu nombre"))
                    txtNombre.Focus();
                return;
            }

            AbrirMenu();
        }

        private void AbrirMenu()
        {
            Inicio inicioAle = new Inicio();
            inicioAle.Show();
            Hide();
        }
    }
}
