using System;
using System.Collections.Generic;

namespace KioscoAle
{
    /// <summary>
    /// Controlador del escáner: une el servicio HTTP con las vistas suscriptas.
    /// Cada formulario se registra en un canal (caja / agregar) y solo recibe
    /// los códigos enviados a ese canal. Las vistas se encargan de pasar la
    /// actualización a su propio hilo de interfaz.
    /// </summary>
    public static class EscaneoController
    {
        private static readonly object candado = new object();
        private static readonly Dictionary<string, List<Action<CodigoEscaneadoEventArgs>>> vistas =
            new Dictionary<string, List<Action<CodigoEscaneadoEventArgs>>>();

        private static readonly ProductoController productos = new ProductoController();
        private static bool suscrito;

        /// <summary>Suscribe el controlador al servidor de escaneo (una sola vez).</summary>
        public static void Iniciar()
        {
            lock (candado)
            {
                if (suscrito) return;
                EscaneoService.CodigoEscaneado += AlRecibir;
                suscrito = true;
            }
        }

        /// <summary>Registra una vista para un canal: caja, agregar o todos.</summary>
        public static void Registrar(string canal, Action<CodigoEscaneadoEventArgs> accion)
        {
            if (accion == null) return;
            canal = Normalizar(canal);

            lock (candado)
            {
                List<Action<CodigoEscaneadoEventArgs>> lista;
                if (!vistas.TryGetValue(canal, out lista))
                {
                    lista = new List<Action<CodigoEscaneadoEventArgs>>();
                    vistas[canal] = lista;
                }
                if (!lista.Contains(accion)) lista.Add(accion);
            }
        }

        /// <summary>Deja de enviar códigos a una vista al cerrar el formulario.</summary>
        public static void Desregistrar(string canal, Action<CodigoEscaneadoEventArgs> accion)
        {
            if (accion == null) return;
            canal = Normalizar(canal);

            lock (candado)
            {
                List<Action<CodigoEscaneadoEventArgs>> lista;
                if (vistas.TryGetValue(canal, out lista))
                {
                    lista.Remove(accion);
                    if (lista.Count == 0) vistas.Remove(canal);
                }
            }
        }

        /// <summary>Buscador usado por el servidor HTTP y por el fallback de OCR.</summary>
        public static Producto BuscarProducto(string codigo)
        {
            return productos.BuscarPorCodigo(codigo);
        }

        private static void AlRecibir(object sender, CodigoEscaneadoEventArgs e)
        {
            if (e == null) return;

            List<Action<CodigoEscaneadoEventArgs>> acciones =
                new List<Action<CodigoEscaneadoEventArgs>>();
            string canal = Normalizar(e.Destino);

            lock (candado)
            {
                List<Action<CodigoEscaneadoEventArgs>> lista;
                if (canal != EscaneoService.DestinoTodos &&
                    vistas.TryGetValue(canal, out lista))
                    acciones.AddRange(lista);

                if (vistas.TryGetValue(EscaneoService.DestinoTodos, out lista))
                    acciones.AddRange(lista);
            }

            // Valores por defecto: si la vista no está abierta, el teléfono debe
            // recibir un mensaje coherente con lo que hay en MariaDB, no un
            // "no registrado" genérico.
            e.Encontrado = e.Producto != null;
            e.Procesado = acciones.Count > 0;
            // En AGREGAR un código nuevo es válido: ahí es donde se da de alta.
            e.Ok = e.Producto != null || canal == EscaneoService.DestinoAgregar;
            e.Mensaje = MensajePorDefecto(canal, e, e.Procesado);

            foreach (Action<CodigoEscaneadoEventArgs> accion in acciones)
            {
                try { accion(e); }
                catch { /* una vista no debe impedir el aviso a las demás */ }
            }

            // Las vistas confirman desde su hilo de interfaz qué hicieron
            // realmente con el código. Se espera un instante antes de responder
            // al teléfono para que PC y celular digan lo mismo.
            if (acciones.Count > 0) e.EsperarConfirmacion(1500);
        }

        private static string MensajePorDefecto(string canal, CodigoEscaneadoEventArgs e, bool hayVista)
        {
            if (e.Producto == null)
            {
                if (canal == EscaneoService.DestinoAgregar)
                {
                    return hayVista
                        ? "Código " + e.Codigo + " recibido. Cargando datos del producto en AGREGAR..."
                        : "Código " + e.Codigo + " recibido. Abra AGREGAR en la PC para darlo de alta.";
                }

                return "PRODUCTO NO REGISTRADO · Código " + e.Codigo +
                       " — debe darlo de alta en AGREGAR antes de venderlo.";
            }

            if (!hayVista)
            {
                return "Producto encontrado: " + e.Producto.Nombre +
                       ". Abra " + (canal == EscaneoService.DestinoCaja ? "CAJA" : "AGREGAR") +
                       " en la PC para procesarlo.";
            }

            return canal == EscaneoService.DestinoCaja
                ? "Producto agregado a la venta: " + e.Producto.Nombre
                : "Datos cargados en el formulario: " + e.Producto.Nombre;
        }

        private static string Normalizar(string canal)
        {
            if (string.IsNullOrWhiteSpace(canal)) return EscaneoService.DestinoTodos;
            canal = canal.Trim().ToLowerInvariant();
            return canal == EscaneoService.DestinoCaja || canal == EscaneoService.DestinoAgregar
                ? canal
                : EscaneoService.DestinoTodos;
        }
    }
}
