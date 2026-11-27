namespace KioscoAle
{
    /// <summary>Fila del informe de ventas por empleado (solo administrador).</summary>
    public class FilaEmpleado
    {
        public string Nombre { get; set; }
        public string DNI { get; set; }
        public string Estado { get; set; }
        public int Ventas { get; set; }
        public int Articulos { get; set; }
        public decimal Unidades { get; set; }
        public decimal TotalVendido { get; set; }
        public decimal Comision { get; set; }
        public string UltimaVenta { get; set; }
        public decimal Promedio { get; set; }
    }
}
