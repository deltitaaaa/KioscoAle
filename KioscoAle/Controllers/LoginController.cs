using System;
using KioscoAle.Data;

namespace KioscoAle
{
    /// <summary>
    /// Controlador del inicio de sesión. Valida las credenciales contra MariaDB
    /// y actualiza el modelo de sesión; la vista solo muestra el resultado.
    /// </summary>
    public class LoginController
    {
        private const string ClaveAdministrador = "1234";
        private readonly EmpleadoRepository empleados = new EmpleadoRepository();

        /// <summary>Intenta iniciar sesión con DNI/clave y nombre (los del empleado).</summary>
        public ResultadoOperacion Ingresar(string documento, string nombre)
        {
            documento = (documento ?? string.Empty).Trim();
            nombre = (nombre ?? string.Empty).Trim();

            if (documento == ClaveAdministrador)
            {
                SesionActual.IniciarAdmin();
                return ResultadoOperacion.Correcto("Ingreso como administrador.");
            }

            if (documento.Length == 0)
                return ResultadoOperacion.Error("Ingresa tu DNI o la clave de administrador.",
                    "Kiosco Ale");

            if (nombre.Length == 0)
                return ResultadoOperacion.Error(
                    "Ingresa también tu nombre para entrar como empleado.", "Kiosco Ale");

            try
            {
                EmpleadoInfo empleado = empleados.BuscarPorDni(documento, true);

                if (empleado != null && string.Equals(
                        (empleado.Nombre ?? string.Empty).Trim(), nombre,
                        StringComparison.OrdinalIgnoreCase))
                {
                    SesionActual.IniciarEmpleado(empleado);
                    return ResultadoOperacion.Correcto("Ingreso como " + empleado.Nombre + ".");
                }

                return ResultadoOperacion.Error(
                    "Empleado no encontrado o inactivo. El administrador debe darlo de alta " +
                    "en EMPLEADO con exactamente ese nombre y DNI.", "Acceso denegado");
            }
            catch (Exception ex)
            {
                return ResultadoOperacion.Error("No se pudo verificar el empleado:\n" + ex.Message);
            }
        }
    }
}
