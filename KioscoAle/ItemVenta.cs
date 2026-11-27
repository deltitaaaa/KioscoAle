using System.ComponentModel;

namespace KioscoAle
{
    /// <summary>
    /// Representa una línea de la venta (un producto agregado al carrito).
    /// Cantidad es cuántas unidades se están comprando, no el stock.
    /// </summary>
    public class ItemVenta : INotifyPropertyChanged
    {
        private decimal cantidad;
        private decimal precioUnitario;

        public string CodigoBarras { get; set; }

        /// <summary>Producto de origen en MariaDB (0 si no se guardó).</summary>
        public long IdProducto { get; set; }

        public string Nombre { get; set; }
        public string Categoria { get; set; }
        public string Unidad { get; set; }
        public decimal Medida { get; set; }

        public decimal PrecioUnitario
        {
            get { return precioUnitario; }
            set
            {
                precioUnitario = value;
                OnCambio("PrecioUnitario");
                OnCambio("Subtotal");
            }
        }

        /// <summary>Cantidad comprada (se puede editar en la tabla).</summary>
        public decimal Cantidad
        {
            get { return cantidad; }
            set
            {
                cantidad = value < 0m ? 0m : value;
                OnCambio("Cantidad");
                OnCambio("Subtotal");
            }
        }

        /// <summary>Foto del producto para mostrarla en CAJA mientras se vende.</summary>
        public byte[] Foto { get; set; }

        /// <summary>Precio por la cantidad comprada (calculado, no se guarda).</summary>
        public decimal Subtotal
        {
            get { return PrecioUnitario * Cantidad; }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        private void OnCambio(string nombre)
        {
            PropertyChangedEventHandler manejador = PropertyChanged;
            if (manejador != null)
                manejador(this, new PropertyChangedEventArgs(nombre));
        }
    }
}
