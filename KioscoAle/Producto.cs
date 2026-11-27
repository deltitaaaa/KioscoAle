using System;

namespace KioscoAle
{
    /// <summary>Modelo de un producto del almacén (tabla MariaDB "productos").</summary>
    public class Producto
    {
        /// <summary>Identificador autoincremental en MariaDB.</summary>
        public long Id { get; set; }

        public string Nombre { get; set; }

        /// <summary>
        /// Código de barras (EAN, UPC, etc.). Se usa para el escaneo del
        /// teléfono y como clave de negocio al dar de alta/reponer stock.
        /// </summary>
        public string CodigoBarras { get; set; }

        public string Categoria { get; set; }

        /// <summary>Unidad de medida: Unidad, Litros, Kilos, Gramos o Mililitros.</summary>
        public string Unidad { get; set; }

        /// <summary>Cantidad expresada en la unidad de medida (ej: 1,5 Litros).</summary>
        public decimal Medida { get; set; }

        public decimal Precio { get; set; }

        public int Cantidad { get; set; }

        /// <summary>Foto del producto guardada en MariaDB (puede ser null).</summary>
        public byte[] Foto { get; set; }

        public DateTime FechaIngreso { get; set; }
    }
}
