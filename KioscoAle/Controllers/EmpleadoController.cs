using System;
using System.Collections.Generic;
using System.Linq;
using KioscoAle.Data;

namespace KioscoAle
{
    /// <summary>
    /// Controlador de empleados: alta, activar/bajar e informe de ventas.
    /// El informe completo solo se entrega al administrador.
    /// </summary>
    public class EmpleadoController
    {
        private readonly EmpleadoRepository empleados = new EmpleadoRepository();
        private readonly VentaRepository ventas = new VentaRepository();

        public bool EsAdministrador { get { return SesionActual.EsAdmin; } }

        /// <summary>Texto de advertencia superior, según el tipo de usuario.</summary>
        public string Aviso
        {
            get
            {
                return EsAdministrador
                    ? "Modo administrador · alta de empleados e informe completo de ventas."
                    : "Vista de empleado · tus ventas quedan registradas con tu nombre.";
            }
        }

        public ResultadoOperacion Alta(string nombre, string dni)
        {
            nombre = (nombre ?? string.Empty).Trim();
            dni = (dni ?? string.Empty).Trim();

            if (nombre.Length == 0 || dni.Length == 0)
                return ResultadoOperacion.Error("Completa el nombre y el DNI del empleado.");

            try
            {
                if (empleados.ExisteDni(dni))
                    return ResultadoOperacion.Error(
                        "Ya existe un empleado con ese DNI. Usá Activar / bajar para cambiar su estado.");

                empleados.Insertar(new EmpleadoInfo
                {
                    Nombre = nombre,
                    DNI = dni,
                    Activo = true,
                    FechaAlta = DateTime.Now
                });

                return ResultadoOperacion.Correcto(
                    "Empleado agregado. Ya puede ingresar con su nombre y DNI.");
            }
            catch (Exception ex)
            {
                return ResultadoOperacion.Error("No se pudo guardar: " + ex.Message);
            }
        }

        /// <summary>Activa o da de baja al empleado seleccionado por DNI.</summary>
        public ResultadoOperacion AlternarEstado(string dni)
        {
            dni = (dni ?? string.Empty).Trim();
            if (dni.Length == 0)
                return ResultadoOperacion.Error("Seleccioná un empleado de la tabla.");

            try
            {
                EmpleadoInfo empleado = empleados.BuscarPorDni(dni, false);
                if (empleado == null)
                    return ResultadoOperacion.Error("Empleado no encontrado.");

                empleado.Activo = !empleado.Activo;
                empleados.CambiarEstado(empleado.Id, empleado.Activo);

                return ResultadoOperacion.Correcto(empleado.Nombre +
                    (empleado.Activo ? " activado." : " dado de baja."));
            }
            catch (Exception ex)
            {
                return ResultadoOperacion.Error("No se pudo cambiar el estado: " + ex.Message);
            }
        }

        /// <summary>Informe completo: una fila por empleado con sus ventas.</summary>
        public List<FilaEmpleado> ObtenerInforme()
        {
            if (!EsAdministrador) return new List<FilaEmpleado>();

            List<EmpleadoInfo> listaEmpleados = empleados.Listar();
            List<Venta> listaVentas = ventas.Listar();
            List<FilaEmpleado> filas = new List<FilaEmpleado>();

            foreach (EmpleadoInfo emp in listaEmpleados.OrderBy(x => x.Nombre))
            {
                List<Venta> propias = listaVentas
                    .Where(v => (v.EmpleadoId.HasValue && v.EmpleadoId.Value == emp.Id) ||
                                (!v.EmpleadoId.HasValue &&
                                 string.Equals(v.EmpleadoNombre, emp.Nombre,
                                               StringComparison.OrdinalIgnoreCase)))
                    .ToList();

                decimal total = propias.Sum(v => v.Total);
                int articulos = propias.Sum(v => v.CantidadArticulos);
                decimal unidades = propias.Sum(v => v.Unidades > 0m
                    ? v.Unidades
                    : (v.Items == null ? 0m : v.Items.Sum(i => i.Cantidad)));

                filas.Add(new FilaEmpleado
                {
                    Nombre = emp.Nombre,
                    DNI = emp.DNI,
                    Estado = emp.Activo ? "Activo" : "Baja",
                    Ventas = propias.Count,
                    Articulos = articulos,
                    Unidades = unidades,
                    TotalVendido = total,
                    Comision = propias.Sum(v => v.Comision),
                    UltimaVenta = propias.Count == 0
                        ? "-"
                        : propias.Max(v => v.Fecha).ToString("dd/MM HH:mm"),
                    Promedio = propias.Count == 0 ? 0m : total / propias.Count
                });
            }

            return filas;
        }

    }
}
