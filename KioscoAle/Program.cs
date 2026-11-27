using System;
using System.Configuration;
using System.Windows.Forms;
using KioscoAle.Data;

namespace KioscoAle
{
    internal static class Program
    {
        /// <summary>Punto de entrada principal para la aplicación.</summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Modelo: crea la base MariaDB y sus tablas si todavía no existen.
            if (!ConexionMariaDB.Inicializar())
            {
                MessageBox.Show(
                    "No se pudo conectar con MariaDB.\n\n" + ConexionMariaDB.UltimoError +
                    "\n\nRevisá que el servidor esté encendido en 127.0.0.1:3306.",
                    "Kiosco Ale", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            // Controladores: el de escaneo reparte los códigos a CAJA/AGREGAR y
            // además busca los productos (también para el fallback de OCR).
            EscaneoController.Iniciar();
            EscaneoService.BuscadorProductos = EscaneoController.BuscarProducto;

            // Enciende el servidor que recibe los códigos del teléfono.
            int puerto;
            string configurado = ConfigurationManager.AppSettings["EscaneoPuerto"];
            if (!int.TryParse(configurado, out puerto) || puerto <= 0)
                puerto = 8080;

            int puertoHttps;
            string configuradoHttps = ConfigurationManager.AppSettings["EscaneoHttpsPuerto"];
            if (!int.TryParse(configuradoHttps, out puertoHttps) || puertoHttps <= 0)
                puertoHttps = 8443;

            EscaneoService.Iniciar(puerto, puertoHttps);

            Application.Run(new Form1());

            // Al cerrar la aplicación, apaga el servidor.
            EscaneoService.Detener();
        }
    }
}
