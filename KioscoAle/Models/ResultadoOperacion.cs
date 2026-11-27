namespace KioscoAle
{
    /// <summary>Resultado de una operación de negocio (éxito + mensaje para la vista).</summary>
    public class ResultadoOperacion
    {
        public bool Ok { get; set; }
        public string Mensaje { get; set; }
        public string Titulo { get; set; }

        public static ResultadoOperacion Correcto(string mensaje, string titulo = "Kiosco Ale")
        {
            return new ResultadoOperacion { Ok = true, Mensaje = mensaje, Titulo = titulo };
        }

        public static ResultadoOperacion Error(string mensaje, string titulo = "Kiosco Ale")
        {
            return new ResultadoOperacion { Ok = false, Mensaje = mensaje, Titulo = titulo };
        }
    }

    /// <summary>Resultado de alta/actualización de un producto.</summary>
    public class ResultadoGuardado : ResultadoOperacion
    {
        /// <summary>"agregado" o "actualizado".</summary>
        public string Accion { get; set; }

        public Producto Producto { get; set; }
    }

    /// <summary>Resultado de cobrar una venta (incluye el ticket generado).</summary>
    public class ResultadoCobro : ResultadoOperacion
    {
        public Venta Venta { get; set; }
        public string TicketTexto { get; set; }
        public string TicketHtml { get; set; }
        public string UrlTicket { get; set; }
    }
}
