using System;
using System.Collections.Generic;

namespace KioscoAle
{
    public class Venta
    {
        public long Id { get; set; }

        public int Numero { get; set; }

        public DateTime Fecha { get; set; }

        public List<ItemVenta> Items { get; set; }

        public decimal Total { get; set; }

        public int CantidadArticulos { get; set; }

        public decimal Unidades { get; set; }

        public long? EmpleadoId { get; set; }

        public string EmpleadoNombre { get; set; }

        public decimal Comision { get; set; }
    }
}
