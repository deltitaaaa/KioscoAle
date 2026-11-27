using System;

namespace KioscoAle
{
    /// <summary>
    /// Datos de la persona que está usando el sistema en este momento.
    /// El administrador entra con la clave 1234; los empleados con nombre y DNI.
    /// </summary>
    public static class SesionActual
    {
        public static bool EsAdmin { get; private set; }
        public static long? EmpleadoId { get; private set; }
        public static string Nombre { get; private set; }
        public static string DNI { get; private set; }
        public static DateTime InicioSesion { get; private set; }

        public static void IniciarAdmin()
        {
            EsAdmin = true;
            EmpleadoId = null;
            Nombre = "Administrador";
            DNI = string.Empty;
            InicioSesion = DateTime.Now;
        }

        public static void IniciarEmpleado(EmpleadoInfo empleado)
        {
            EsAdmin = false;
            EmpleadoId = empleado.Id;
            Nombre = empleado.Nombre;
            DNI = empleado.DNI;
            InicioSesion = DateTime.Now;
        }

        public static void Cerrar()
        {
            EsAdmin = false;
            EmpleadoId = null;
            Nombre = null;
            DNI = null;
            InicioSesion = default(DateTime);
        }

        public static string Descripcion
        {
            get
            {
                if (string.IsNullOrEmpty(Nombre))
                    return "Sin usuario";
                return (EsAdmin ? "Administrador" : "Empleado") + ": " + Nombre +
                       (string.IsNullOrEmpty(DNI) ? string.Empty : " · DNI " + DNI);
            }
        }
    }
}
