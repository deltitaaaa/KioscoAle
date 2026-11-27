using System;
using System.Configuration;
using System.Globalization;

namespace KioscoAle
{
    /// <summary>Parámetros de negocio configurables en App.config.</summary>
    public static class ConfiguracionNegocio
    {
        /// <summary>Porcentaje de comisión para los empleados (por defecto 5%).</summary>
        public static decimal PorcentajeComision
        {
            get
            {
                decimal valor;
                string configurado = ConfigurationManager.AppSettings["ComisionEmpleado"];
                if (!decimal.TryParse(configurado, NumberStyles.Number,
                        CultureInfo.InvariantCulture, out valor))
                    valor = 5m;
                if (valor < 0m) valor = 0m;
                if (valor > 100m) valor = 100m;
                return valor;
            }
        }

        /// <summary>Comisión que le corresponde a quien cobró la venta.</summary>
        public static decimal CalcularComision(decimal total)
        {
            if (SesionActual.EsAdmin || !SesionActual.EmpleadoId.HasValue)
                return 0m;
            return Math.Round(total * PorcentajeComision / 100m, 2);
        }
    }
}
