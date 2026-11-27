using System;

namespace KioscoAle
{
    /// <summary>
    /// Empleado dado de alta por el administrador (tabla MariaDB "empleados").
    /// El nombre y el DNI son sus credenciales de ingreso.
    /// </summary>
    public class EmpleadoInfo
    {
        public long Id { get; set; }

        public string Nombre { get; set; }

        public string DNI { get; set; }

        public bool Activo { get; set; }

        public DateTime FechaAlta { get; set; }
    }
}
