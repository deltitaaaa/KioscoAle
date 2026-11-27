using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Security;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace KioscoAle
{
    /// <summary>Datos que llegan cuando el teléfono envía un código escaneado.</summary>
    public class CodigoEscaneadoEventArgs : EventArgs
    {
        /// <summary>Código de barras recibido.</summary>
        public string Codigo { get; private set; }

        /// <summary>Producto encontrado en la base, o null si es un producto nuevo.</summary>
        public Producto Producto { get; private set; }

        /// <summary>
        /// Mensaje que el formulario puede devolver al teléfono
        /// (por ejemplo "Agregado a la venta" o "No registrado").
        /// </summary>
        public string Mensaje { get; set; }

        /// <summary>Indica si algún formulario tomó el escaneo.</summary>
        public bool Procesado { get; set; }

        /// <summary>El producto existe en MariaDB (debe coincidir con lo que ve el PC).</summary>
        public bool Encontrado { get; set; }

        /// <summary>Resultado real de la operación, usado por el teléfono.</summary>
        public bool Ok { get; set; }

        private readonly ManualResetEvent confirmacion = new ManualResetEvent(false);

        /// <summary>
        /// Canal de destino: "caja", "agregar" o "todos" (compatibilidad con
        /// apps de escaneo que no envían el parámetro destino).
        /// </summary>
        public string Destino { get; private set; }

        public CodigoEscaneadoEventArgs(string codigo, Producto producto, string destino)
        {
            Codigo = codigo;
            Producto = producto;
            Destino = string.IsNullOrEmpty(destino) ? EscaneoService.DestinoTodos : destino;
            Encontrado = producto != null;
            Ok = producto != null;
            Mensaje = producto != null
                ? "Producto encontrado en el sistema"
                : "Producto NO registrado en el sistema";
        }

        /// <summary>
        /// La vista confirma lo que realmente hizo con el escaneo. El servidor
        /// espera esta confirmación antes de responder al teléfono, para que
        /// ambos muestren exactamente el mismo resultado.
        /// </summary>
        public void Confirmar(bool ok, bool procesado, string mensaje)
        {
            lock (confirmacion)
            {
                Ok = ok;
                Procesado = procesado;
                if (!string.IsNullOrWhiteSpace(mensaje)) Mensaje = mensaje.Trim();
                if (Producto != null) Encontrado = true;
                confirmacion.Set();
            }
        }

        /// <summary>Espera la confirmación de la vista; devuelve false si expira.</summary>
        public bool EsperarConfirmacion(int milisegundos)
        {
            return confirmacion.WaitOne(milisegundos);
        }
    }

    /// <summary>
    /// Servidor HTTP/HTTPS muy liviano que escucha los códigos de barras que envía
    /// el teléfono. Usa TcpListener (no requiere permisos de administrador) y escucha
    /// en todas las interfaces de red para que el teléfono pueda alcanzarlo.
    ///
    /// El puerto HTTP (por defecto 8080) es el respaldo "modo foto". El puerto
    /// HTTPS (por defecto 8443) permite getUserMedia y lectura continua de
    /// códigos de barras directamente en el teléfono, sin sacar fotos.
    ///
    /// Direcciones que entiende:
    ///   GET  /scan?codigo=7790895000123
    ///   GET  /scan/7790895000123
    ///   POST /scan      (cuerpo JSON {"codigo":"..."} o formulario codigo=...)
    ///   GET  /ping      (prueba de vida)
    ///   GET  /          (portal para abrir desde el navegador del teléfono)
    ///   GET  /caja      (página con cámara en vivo -> CAJA)
    ///   GET  /agregar   (página con cámara en vivo -> AGREGAR)
    ///   GET  /zxing.min.js (lector local de respaldo)
    ///   POST /scan-imagen  (foto JSON -> OCR de números -> mismo canal)
    /// </summary>
    public static class EscaneoService
    {
        /// <summary>Canales disponibles para separar los escaneos.</summary>
        public const string DestinoCaja = "caja";
        public const string DestinoAgregar = "agregar";
        public const string DestinoTodos = "todos";

        private static TcpListener escucha;
        private static TcpListener escuchaHttps;
        private static Thread hilo;
        private static Thread hiloHttps;
        private static X509Certificate2 certificado;
        private static volatile bool activo;
        private static readonly object candado = new object();

        /// <summary>Se dispara cada vez que llega un código escaneado desde el teléfono.</summary>
        public static event EventHandler<CodigoEscaneadoEventArgs> CodigoEscaneado;

        /// <summary>
        /// Buscador inyectado por el controlador de escaneo. Así el servidor no
        /// depende de la capa de datos ni de los formularios (MVC).
        /// </summary>
        public static Func<string, Producto> BuscadorProductos { get; set; }

        /// <summary>Indica si el servidor está escuchando.</summary>
        public static bool Activo { get { return activo; } }

        /// <summary>Puerto HTTP en el que escucha el servidor.</summary>
        public static int Puerto { get; private set; }

        /// <summary>Puerto HTTPS habilitado para la cámara en vivo (0 si falló).</summary>
        public static int PuertoHttps { get; private set; }

        /// <summary>Indica si el listener HTTPS está activo.</summary>
        public static bool HttpsActivo { get { return activo && escuchaHttps != null; } }

        /// <summary>Último error al iniciar el servidor HTTP (null si todo está bien).</summary>
        public static string UltimoError { get; private set; }

        /// <summary>Último error al iniciar HTTPS (null si todo está bien).</summary>
        public static string UltimoErrorHttps { get; private set; }

        private static string ticketHtml;
        private static string ticketTexto;
        private static int ticketVersion;

        /// <summary>HTML del último ticket generado por el cajero (null si no hay).</summary>
        public static string TicketHtml
        {
            get { lock (candado) { return ticketHtml; } }
        }

        /// <summary>Texto del último ticket generado por el cajero.</summary>
        public static string TicketTexto
        {
            get { lock (candado) { return ticketTexto; } }
        }

        /// <summary>Versión del ticket; aumenta cada vez que se genera uno nuevo.</summary>
        public static int TicketVersion
        {
            get { lock (candado) { return ticketVersion; } }
        }

        /// <summary>Publica el ticket para que el teléfono pueda verlo en /ticket.</summary>
        public static void PublicarTicket(string html, string texto)
        {
            lock (candado)
            {
                ticketHtml = html;
                ticketTexto = texto;
                ticketVersion++;
            }
        }

        /// <summary>URL HTTP de respaldo (modo foto).</summary>
        public static string UrlBase
        {
            get { return "http://" + ObtenerIpLocal() + ":" + Puerto + "/"; }
        }

        /// <summary>URL HTTPS para cámara en vivo.</summary>
        public static string UrlBaseHttps
        {
            get { return "https://" + ObtenerIpLocal() + ":" + PuertoHttps + "/"; }
        }

        /// <summary>Inicia el servidor HTTP y, si es posible, el HTTPS.</summary>
        public static void Iniciar(int puerto, int puertoHttps)
        {
            lock (candado)
            {
                if (activo) return;

                Puerto = puerto;
                PuertoHttps = 0;
                UltimoError = null;
                UltimoErrorHttps = null;

                try
                {
                    escucha = new TcpListener(IPAddress.Any, puerto);
                    escucha.Start();
                    activo = true;

                    hilo = new Thread(BucleEscucha);
                    hilo.IsBackground = true;
                    hilo.Name = "ServidorEscaneo";
                    hilo.Start();
                }
                catch (Exception ex)
                {
                    activo = false;
                    UltimoError = ex.Message;
                    return;
                }

                if (puertoHttps <= 0) return;
                try
                {
                    certificado = CrearCertificado();
                    escuchaHttps = new TcpListener(IPAddress.Any, puertoHttps);
                    escuchaHttps.Start();
                    PuertoHttps = puertoHttps;

                    hiloHttps = new Thread(BucleEscuchaHttps);
                    hiloHttps.IsBackground = true;
                    hiloHttps.Name = "ServidorEscaneoHttps";
                    hiloHttps.Start();
                }
                catch (Exception ex)
                {
                    UltimoErrorHttps = ex.Message;
                    escuchaHttps = null;
                    certificado = null;
                }
            }
        }

        /// <summary>Compatibilidad: inicia solo el canal HTTP.</summary>
        public static void Iniciar(int puerto)
        {
            Iniciar(puerto, 0);
        }

        /// <summary>Detiene ambos canales.</summary>
        public static void Detener()
        {
            lock (candado)
            {
                activo = false;
                try { if (escucha != null) escucha.Stop(); } catch { }
                try { if (escuchaHttps != null) escuchaHttps.Stop(); } catch { }
                escucha = null;
                escuchaHttps = null;
                hilo = null;
                hiloHttps = null;
                PuertoHttps = 0;
                if (certificado != null)
                {
                    try { certificado.Dispose(); } catch { }
                    certificado = null;
                }
            }
        }

        /// <summary>Devuelve la IP local de la PC en la red (para configurar el teléfono).</summary>
        public static string ObtenerIpLocal()
        {
            try
            {
                IPHostEntry host = Dns.GetHostEntry(Dns.GetHostName());
                foreach (IPAddress ip in host.AddressList)
                {
                    if (ip.AddressFamily == AddressFamily.InterNetwork && !IPAddress.IsLoopback(ip))
                        return ip.ToString();
                }
            }
            catch { }
            return "localhost";
        }

        /// <summary>
        /// Crea un certificado autofirmado válido para localhost y para la IP de
        /// la PC en la red. Se genera en memoria al iniciar: no hay que instalar
        /// nada, solo aceptar la advertencia del navegador la primera vez.
        /// </summary>
        private static X509Certificate2 CrearCertificado()
        {
            using (RSA rsa = RSA.Create(2048))
            {
                CertificateRequest solicitud = new CertificateRequest(
                    "CN=KioscoAle", rsa, HashAlgorithmName.SHA256,
                    RSASignaturePadding.Pkcs1);

                SubjectAlternativeNameBuilder nombres = new SubjectAlternativeNameBuilder();
                nombres.AddDnsName("localhost");
                string ip = ObtenerIpLocal();
                IPAddress ipParseada;
                if (IPAddress.TryParse(ip, out ipParseada)) nombres.AddIpAddress(ipParseada);
                nombres.AddIpAddress(IPAddress.Loopback);
                solicitud.CertificateExtensions.Add(nombres.Build());

                solicitud.CertificateExtensions.Add(
                    new X509BasicConstraintsExtension(false, false, 0, false));
                solicitud.CertificateExtensions.Add(
                    new X509KeyUsageExtension(X509KeyUsageFlags.DigitalSignature |
                                              X509KeyUsageFlags.KeyEncipherment, false));
                solicitud.CertificateExtensions.Add(
                    new X509EnhancedKeyUsageExtension(
                        new OidCollection { new Oid("1.3.6.1.5.5.7.3.1") }, false));

                using (X509Certificate2 sinClave = solicitud.CreateSelfSigned(
                    DateTimeOffset.UtcNow.AddDays(-1), DateTimeOffset.UtcNow.AddYears(2)))
                {
                    return new X509Certificate2(sinClave.Export(X509ContentType.Pfx));
                }
            }
        }

        // ------------------------------------------------------------------
        //  Interno
        // ------------------------------------------------------------------

        private static void BucleEscucha()
        {
            while (activo)
            {
                try
                {
                    TcpClient cliente = escucha.AcceptTcpClient();
                    ThreadPool.QueueUserWorkItem(AtenderCliente, cliente);
                }
                catch (SocketException) { /* servidor detenido */ }
                catch (ObjectDisposedException) { /* servidor detenido */ }
                catch (Exception) { /* ignorar y seguir escuchando */ }
            }
        }

        private static void BucleEscuchaHttps()
        {
            while (activo && escuchaHttps != null)
            {
                try
                {
                    TcpClient cliente = escuchaHttps.AcceptTcpClient();
                    ThreadPool.QueueUserWorkItem(AtenderClienteHttps, cliente);
                }
                catch (SocketException) { /* servidor detenido */ }
                catch (ObjectDisposedException) { /* servidor detenido */ }
                catch (Exception) { /* ignorar y seguir escuchando */ }
            }
        }

        private static void AtenderCliente(object estado)
        {
            TcpClient cliente = (TcpClient)estado;
            try
            {
                using (cliente)
                using (NetworkStream flujo = cliente.GetStream())
                {
                    Atender(flujo, cliente);
                }
            }
            catch { /* el teléfono cerró la conexión: se ignora */ }
        }

        private static void AtenderClienteHttps(object estado)
        {
            TcpClient cliente = (TcpClient)estado;
            try
            {
                using (cliente)
                using (NetworkStream red = cliente.GetStream())
                using (SslStream flujo = new SslStream(red, false))
                {
                    X509Certificate2 copia = certificado;
                    if (copia == null) return;
                    flujo.AuthenticateAsServer(copia, false,
                        System.Security.Authentication.SslProtocols.Tls12, false);
                    Atender(flujo, cliente);
                }
            }
            catch { /* conexión rechazada o certificado no aceptado por el teléfono */ }
        }

        private static void Atender(Stream flujo, TcpClient cliente)
        {
            // La foto se envía como base64: necesita más tiempo que un código corto.
            cliente.ReceiveTimeout = 20000;
            cliente.SendTimeout = 20000;

            string metodo, ruta, cuerpo;
            if (!LeerSolicitud(flujo, out metodo, out ruta, out cuerpo))
                return;

            // Respuesta a la comprobación previa (CORS) de los navegadores.
            if (metodo == "OPTIONS")
            {
                Responder(flujo, 204, "text/plain", string.Empty);
                return;
            }

            string tipo;
            string respuesta = Procesar(metodo, ruta, cuerpo, out tipo);
            Responder(flujo, 200, tipo, respuesta);
        }

        private static void Responder(Stream flujo, int codigo, string tipo, string contenido)
        {
            byte[] datos = Encoding.UTF8.GetBytes(contenido);
            string estado = (codigo == 204) ? "204 No Content" : "200 OK";

            string cabecera =
                "HTTP/1.1 " + estado + "\r\n" +
                "Content-Type: " + tipo + "; charset=utf-8\r\n" +
                "Content-Length: " + datos.Length + "\r\n" +
                "Access-Control-Allow-Origin: *\r\n" +
                "Access-Control-Allow-Methods: GET, POST, OPTIONS\r\n" +
                "Access-Control-Allow-Headers: *\r\n" +
                "Cache-Control: no-store\r\n" +
                "Connection: close\r\n\r\n";

            byte[] cab = Encoding.ASCII.GetBytes(cabecera);
            flujo.Write(cab, 0, cab.Length);
            if (datos.Length > 0)
                flujo.Write(datos, 0, datos.Length);
            flujo.Flush();
        }

        /// <summary>Lee una petición HTTP sencilla (cabeceras + cuerpo).</summary>
        private static bool LeerSolicitud(Stream flujo, out string metodo, out string ruta, out string cuerpo)
        {
            metodo = null;
            ruta = null;
            cuerpo = string.Empty;

            MemoryStream memoria = new MemoryStream();
            int b;
            while ((b = flujo.ReadByte()) != -1)
            {
                memoria.WriteByte((byte)b);
                byte[] arr = memoria.GetBuffer();
                int n = (int)memoria.Length;

                // Fin de cabeceras: secuencia CRLF CRLF
                if (n >= 4 &&
                    arr[n - 4] == 13 && arr[n - 3] == 10 &&
                    arr[n - 2] == 13 && arr[n - 1] == 10)
                    break;

                if (n > 65536) break;
            }

            if (memoria.Length == 0)
                return false;

            string texto = Encoding.UTF8.GetString(memoria.GetBuffer(), 0, (int)memoria.Length);
            string[] lineas = texto.Split(new[] { "\r\n" }, StringSplitOptions.None);
            if (lineas.Length == 0 || lineas[0].Length == 0)
                return false;

            string[] partes = lineas[0].Split(' ');
            if (partes.Length < 2)
                return false;

            metodo = partes[0].ToUpperInvariant();
            ruta = partes[1];

            int largo = 0;
            for (int i = 1; i < lineas.Length; i++)
            {
                if (lineas[i].StartsWith("Content-Length:", StringComparison.OrdinalIgnoreCase))
                    int.TryParse(lineas[i].Substring("Content-Length:".Length).Trim(), out largo);
            }

            if (largo > 0)
            {
                byte[] buffer = new byte[largo];
                int leido = 0;
                while (leido < largo)
                {
                    int n = flujo.Read(buffer, leido, largo - leido);
                    if (n <= 0) break;
                    leido += n;
                }
                cuerpo = Encoding.UTF8.GetString(buffer, 0, leido);
            }

            return true;
        }

        private static string Procesar(string metodo, string ruta, string cuerpo, out string tipo)
        {
            tipo = "application/json";

            string camino = ruta;
            string consulta = string.Empty;
            int q = ruta.IndexOf('?');
            if (q >= 0)
            {
                camino = ruta.Substring(0, q);
                consulta = ruta.Substring(q + 1);
            }

            if (camino == "/" || camino.Equals("/index.html", StringComparison.OrdinalIgnoreCase))
            {
                tipo = "text/html";
                return PaginasEscaneo.Portal();
            }

            if (camino.Equals("/caja", StringComparison.OrdinalIgnoreCase))
            {
                tipo = "text/html";
                return PaginasEscaneo.Caja();
            }

            if (camino.Equals("/agregar", StringComparison.OrdinalIgnoreCase))
            {
                tipo = "text/html";
                return PaginasEscaneo.Agregar();
            }

            if (camino.Equals("/zxing.min.js", StringComparison.OrdinalIgnoreCase))
            {
                tipo = "application/javascript";
                try
                {
                    string libreria = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "zxing.min.js");
                    return File.ReadAllText(libreria);
                }
                catch
                {
                    return "// No se pudo cargar zxing.min.js. Verificá que esté junto a KioscoAle.exe.";
                }
            }

            if (camino.Equals("/ping", StringComparison.OrdinalIgnoreCase))
                return "{\"ok\":true,\"mensaje\":\"KioscoAle listo para escanear\"}";

            if (camino.Equals("/favicon.ico", StringComparison.OrdinalIgnoreCase))
            {
                tipo = "text/plain";
                return string.Empty;
            }

            // --- Ticket virtual generado por el cajero (CAJA) ---
            if (camino.Equals("/ticket", StringComparison.OrdinalIgnoreCase))
            {
                tipo = "text/html";
                string html = TicketHtml;
                return html ?? "<!DOCTYPE html><html lang='es'><head><meta charset='utf-8'>" +
                       "<meta name='viewport' content='width=device-width,initial-scale=1'>" +
                       "<title>Ticket</title></head><body style='font-family:Segoe UI;padding:24px'>" +
                       "<h2>Sin ticket todavía</h2><p>Escanea productos y pulsa <b>Cobrar</b> en la caja.</p>" +
                       "</body></html>";
            }

            if (camino.Equals("/ticket.txt", StringComparison.OrdinalIgnoreCase))
            {
                tipo = "text/plain";
                return TicketTexto ?? "Sin ticket todavía";
            }

            if (camino.Equals("/ticket.json", StringComparison.OrdinalIgnoreCase))
                return "{\"version\":" + TicketVersion + ",\"ticket\":" +
                       (TicketHtml == null ? "null" : "true") + "}";

            if (camino.Equals("/ticket/estado", StringComparison.OrdinalIgnoreCase))
                return "{\"hayTicket\":" + (TicketHtml != null ? "true" : "false") +
                       ",\"version\":" + TicketVersion + "}";

            // Si ZXing no pudo leer el código, el teléfono envía la foto y
            // buscamos los números impresos con OCR en la PC.
            if (camino.Equals("/scan-imagen", StringComparison.OrdinalIgnoreCase))
            {
                if (metodo != "POST")
                    return RespuestaError("La foto debe enviarse con POST");
                return ProcesarImagen(cuerpo);
            }

            string codigo = null;

            if (camino.StartsWith("/scan/", StringComparison.OrdinalIgnoreCase))
            {
                codigo = Uri.UnescapeDataString(camino.Substring("/scan/".Length));
            }
            else if (camino.Equals("/scan", StringComparison.OrdinalIgnoreCase) ||
                     camino.Equals("/codigo", StringComparison.OrdinalIgnoreCase) ||
                     camino.Equals("/barcode", StringComparison.OrdinalIgnoreCase) ||
                     camino.Equals("/api/scan", StringComparison.OrdinalIgnoreCase))
            {
                codigo = ObtenerParametro(consulta, "codigo");
                if (string.IsNullOrEmpty(codigo)) codigo = ObtenerParametro(consulta, "code");
                if (string.IsNullOrEmpty(codigo)) codigo = ObtenerParametro(consulta, "barcode");
                if (string.IsNullOrEmpty(codigo)) codigo = ObtenerParametro(consulta, "c");
                if (string.IsNullOrEmpty(codigo) && metodo == "POST") codigo = ExtraerDeCuerpo(cuerpo);
            }

            if (codigo == null)
                return RespuestaError("No se recibió ningún código de barras");

            string destino = ObtenerParametro(consulta, "destino");
            if (string.IsNullOrEmpty(destino)) destino = ObtenerParametro(consulta, "canal");
            if (string.IsNullOrEmpty(destino) && metodo == "POST")
                destino = ExtraerParametroTexto(cuerpo, "destino");

            return ProcesarCodigo(codigo, destino);
        }

        private static string ProcesarCodigo(string codigo, string destino)
        {
            if (codigo == null)
                return RespuestaError("No se recibió ningún código de barras");

            codigo = codigo.Trim();
            if (codigo.Length == 0)
                return RespuestaError("El código llegó vacío");

            Producto encontrado = BuscarProducto(codigo);

            if (string.IsNullOrWhiteSpace(destino)) destino = DestinoTodos;
            destino = destino.Trim().ToLowerInvariant();
            if (destino != DestinoCaja && destino != DestinoAgregar)
                destino = DestinoTodos;

            CodigoEscaneadoEventArgs aviso = new CodigoEscaneadoEventArgs(codigo, encontrado, destino);
            EventHandler<CodigoEscaneadoEventArgs> manejador = CodigoEscaneado;
            if (manejador != null)
            {
                try { manejador(null, aviso); }
                catch { }
            }

            return ConstruirRespuesta(codigo, encontrado, aviso);
        }

        /// <summary>
        /// Fallback: recibe la foto en base64, hace OCR en la PC y procesa el
        /// número encontrado exactamente igual que un escaneo normal.
        /// </summary>
        private static string ProcesarImagen(string cuerpo)
        {
            string imagen = ExtraerCadenaJson(cuerpo, "imagen");
            string destino = ExtraerCadenaJson(cuerpo, "destino");
            if (string.IsNullOrWhiteSpace(destino))
                destino = ExtraerParametroTexto(cuerpo, "destino");
            if (string.IsNullOrWhiteSpace(destino)) destino = DestinoTodos;

            if (string.IsNullOrWhiteSpace(imagen))
                return RespuestaError("No se recibió la foto. Probá otra vez.");

            imagen = imagen.Trim();
            if (imagen.StartsWith("data:", StringComparison.OrdinalIgnoreCase))
            {
                int coma = imagen.IndexOf(',');
                if (coma < 0) return RespuestaError("La foto llegó en un formato desconocido.");
                imagen = imagen.Substring(coma + 1);
            }

            byte[] bytes;
            try
            {
                bytes = Convert.FromBase64String(imagen.Trim());
            }
            catch
            {
                return RespuestaError("No se pudo interpretar la foto. Probá otra vez.");
            }

            if (bytes.Length < 100)
                return RespuestaError("La foto está vacía o es demasiado pequeña.");
            if (bytes.Length > 12 * 1024 * 1024)
                return RespuestaError("La foto es demasiado grande. Probá con otra.");

            string directorio = Path.Combine(Path.GetTempPath(), "KioscoAleOCR");
            string archivo = null;
            string script = null;

            try
            {
                Directory.CreateDirectory(directorio);
                archivo = Path.Combine(directorio, "foto_" + Guid.NewGuid().ToString("N") + ".png");
                script = Path.Combine(directorio, "ocr_" + Guid.NewGuid().ToString("N") + ".ps1");

                File.WriteAllBytes(archivo, bytes);
                File.WriteAllText(script, ScriptOcr(archivo), new UTF8Encoding(false));

                string texto = EjecutarOcr(script);
                if (texto.StartsWith("ERROR:", StringComparison.OrdinalIgnoreCase))
                    return RespuestaError(texto.Substring(6).Trim());

                string codigo = ExtraerCodigoDeTexto(texto);
                if (string.IsNullOrEmpty(codigo))
                    return RespuestaError("No encontré números legibles en la foto. Escribí el código abajo.");

                return ProcesarCodigo(codigo, destino);
            }
            catch (Exception ex)
            {
                return RespuestaError("No se pudo leer la foto: " + ex.Message);
            }
            finally
            {
                try { if (archivo != null && File.Exists(archivo)) File.Delete(archivo); } catch { }
                try { if (script != null && File.Exists(script)) File.Delete(script); } catch { }
            }
        }

        /// <summary>Script de PowerShell que usa el OCR incluido en Windows 10/11.</summary>
        private static string ScriptOcr(string archivo)
        {
            return @"$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Runtime.WindowsRuntime
$null = [Windows.Storage.StorageFile,Windows.Storage,ContentType=WindowsRuntime]
$null = [Windows.Storage.Streams.IRandomAccessStream,Windows.Storage.Streams,ContentType=WindowsRuntime]
$null = [Windows.Graphics.Imaging.BitmapDecoder,Windows.Graphics.Imaging,ContentType=WindowsRuntime]
$null = [Windows.Graphics.Imaging.SoftwareBitmap,Windows.Graphics.Imaging,ContentType=WindowsRuntime]
$null = [Windows.Media.Ocr.OcrEngine,Windows.Media.Ocr,ContentType=WindowsRuntime]
$null = [Windows.Media.Ocr.OcrResult,Windows.Media.Ocr,ContentType=WindowsRuntime]
$null = [Windows.Globalization.Language,Windows.Globalization,ContentType=WindowsRuntime]

function Esperar-WinRT($operacion, [type]$tipoResultado) {
  $metodo = [System.WindowsRuntimeSystemExtensions].GetMethods() | Where-Object {
    $_.Name -eq 'AsTask' -and $_.IsGenericMethodDefinition -and $_.GetParameters().Count -eq 1
  } | Select-Object -First 1
  if ($null -eq $metodo) { throw 'No se pudo crear AsTask' }
  $tarea = $metodo.MakeGenericMethod($tipoResultado).Invoke($null, @($operacion))
  return $tarea.GetAwaiter().GetResult()
}

$archivo = '" + archivo.Replace("'", "''") + @"'
try {
  $objeto = Esperar-WinRT ([Windows.Storage.StorageFile]::GetFileFromPathAsync($archivo)) ([Windows.Storage.StorageFile])
  $flujo = Esperar-WinRT ($objeto.OpenAsync([Windows.Storage.FileAccessMode]::Read)) ([Windows.Storage.Streams.IRandomAccessStream])
  $decodificador = Esperar-WinRT ([Windows.Graphics.Imaging.BitmapDecoder]::CreateAsync($flujo)) ([Windows.Graphics.Imaging.BitmapDecoder])
  $bitmap = Esperar-WinRT ($decodificador.GetSoftwareBitmapAsync()) ([Windows.Graphics.Imaging.SoftwareBitmap])

  $motor = [Windows.Media.Ocr.OcrEngine]::TryCreateFromUserProfileLanguages()
  if ($null -eq $motor) {
    try {
      $idioma = [Windows.Globalization.Language]::new('es-ES')
      $motor = [Windows.Media.Ocr.OcrEngine]::TryCreateFromLanguage($idioma)
    } catch { }
  }
  if ($null -eq $motor) { throw 'OCR de Windows no disponible' }

  $resultado = Esperar-WinRT ($motor.RecognizeAsync($bitmap)) ([Windows.Media.Ocr.OcrResult])
  Write-Output $resultado.Text
} catch {
  Write-Output ('ERROR: ' + $_.Exception.Message)
}
";
        }

        private static string EjecutarOcr(string script)
        {
            ProcessStartInfo inicio = new ProcessStartInfo();
            inicio.FileName = "powershell.exe";
            inicio.Arguments = "-NoProfile -NonInteractive -ExecutionPolicy Bypass -STA -File \"" + script + "\"";
            inicio.UseShellExecute = false;
            inicio.CreateNoWindow = true;
            inicio.RedirectStandardOutput = true;
            inicio.RedirectStandardError = true;
            inicio.StandardOutputEncoding = Encoding.UTF8;
            inicio.StandardErrorEncoding = Encoding.UTF8;

            using (Process proceso = Process.Start(inicio))
            {
                if (proceso == null) return "ERROR: No se pudo iniciar el OCR";
                string salida = proceso.StandardOutput.ReadToEnd();
                string error = proceso.StandardError.ReadToEnd();
                if (!proceso.WaitForExit(20000))
                {
                    try { proceso.Kill(); } catch { }
                    return "ERROR: El OCR tardó demasiado";
                }
                if (string.IsNullOrWhiteSpace(salida) && !string.IsNullOrWhiteSpace(error))
                    return "ERROR: " + error.Trim();
                return salida;
            }
        }

        /// <summary>Lee un valor de texto dentro de un JSON sin parsear toda la foto.</summary>
        private static string ExtraerCadenaJson(string texto, string nombre)
        {
            if (string.IsNullOrEmpty(texto) || string.IsNullOrEmpty(nombre)) return null;

            string patron = "\"?" + Regex.Escape(nombre) + "\"?\\s*:\\s*\"((?:\\\\.|[^\"\\\\])*)\"";
            Match coincidencia = Regex.Match(texto, patron, RegexOptions.IgnoreCase | RegexOptions.Singleline);
            if (!coincidencia.Success) return null;

            return coincidencia.Groups[1].Value
                .Replace("\\/", "/")
                .Replace("\\\"", "\"")
                .Replace("\\\\", "\\");
        }

        /// <summary>Busca el código numérico dentro del texto devuelto por OCR.</summary>
        private static string ExtraerCodigoDeTexto(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto)) return null;

            string normalizado = texto.Replace("\u00A0", " ")
                                      .Replace("\r", " ")
                                      .Replace("\n", " ");
            List<string> candidatos = new List<string>();

            // Números separados por espacios, guiones o puntos (típico en etiquetas).
            foreach (Match m in Regex.Matches(normalizado, @"[0-9][0-9\-\s.]{5,}[0-9]"))
                AgregarCandidato(candidatos, QuitarnoDigitos(m.Value));

            // Y también numbers corridos, por si el OCR no respetó los espacios.
            foreach (Match m in Regex.Matches(normalizado, @"\d+"))
                AgregarCandidato(candidatos, m.Value);

            if (candidatos.Count == 0) return null;

            // Si alguno coincide con un producto cargado, es el código correcto.
            foreach (string candidato in candidatos)
            {
                if (BuscarProducto(candidato) != null) return candidato;
            }

            // Si no está en la base, elegimos la secuencia más parecida a un
            // código de barras (8, 12 o 13 dígitos).
            string mejor = null;
            int mejoresPuntos = -1;
            foreach (string candidato in candidatos)
            {
                int puntos = Math.Min(candidato.Length, 13) * 10;
                if (candidato.Length == 13) puntos += 60;
                else if (candidato.Length == 12) puntos += 40;
                else if (candidato.Length == 8) puntos += 25;
                if (candidato.Length >= 8 && candidato.Length <= 14) puntos += 15;

                if (puntos > mejoresPuntos)
                {
                    mejoresPuntos = puntos;
                    mejor = candidato;
                }
            }
            return mejor;
        }

        private static void AgregarCandidato(List<string> candidatos, string valor)
        {
            if (string.IsNullOrEmpty(valor)) return;
            if (valor.Length < 6 || valor.Length > 20) return;
            if (!candidatos.Contains(valor)) candidatos.Add(valor);
        }

        private static string QuitarnoDigitos(string valor)
        {
            StringBuilder limpio = new StringBuilder();
            foreach (char c in valor)
            {
                if (c >= '0' && c <= '9') limpio.Append(c);
            }
            return limpio.ToString();
        }

        private static string RespuestaError(string mensaje)
        {
            JObject doc = new JObject();
            doc["ok"] = false;
            doc["codigo"] = string.Empty;
            doc["destino"] = DestinoTodos;
            doc["encontrado"] = false;
            doc["mensaje"] = mensaje ?? string.Empty;
            return doc.ToString(Formatting.None);
        }

        private static string ObtenerParametro(string consulta, string nombre)
        {
            if (string.IsNullOrEmpty(consulta)) return null;

            string[] partes = consulta.Split('&');
            foreach (string parte in partes)
            {
                int igual = parte.IndexOf('=');
                string clave = (igual >= 0) ? parte.Substring(0, igual) : parte;
                string valor = (igual >= 0) ? parte.Substring(igual + 1) : string.Empty;

                if (string.Equals(Uri.UnescapeDataString(clave), nombre, StringComparison.OrdinalIgnoreCase))
                    return Uri.UnescapeDataString(valor.Replace("+", " "));
            }
            return null;
        }

        private static string ExtraerParametroTexto(string texto, string nombre)
        {
            if (string.IsNullOrWhiteSpace(texto)) return null;

            string valor = ObtenerParametro(texto, nombre);
            if (!string.IsNullOrEmpty(valor)) return valor;

            string limpio = texto.Trim();
            if (limpio.StartsWith("{"))
            {
                try
                {
                    JObject doc = JObject.Parse(limpio);
                    JToken valorJson = doc[nombre];
                    if (valorJson != null && valorJson.Type != JTokenType.Null)
                        return valorJson.ToString();
                }
                catch { }
            }
            return null;
        }

        private static string ExtraerDeCuerpo(string cuerpo)
        {
            if (string.IsNullOrWhiteSpace(cuerpo)) return null;
            string texto = cuerpo.Trim();

            // 1) Cuerpo JSON: {"codigo":"7790895000123"}
            if (texto.StartsWith("{"))
            {
                try
                {
                    JObject doc = JObject.Parse(texto);
                    string[] claves = { "codigo", "code", "barcode", "codigoBarras", "codigo_barras" };
                    foreach (string clave in claves)
                    {
                        JToken valorJson = doc[clave];
                        if (valorJson != null && valorJson.Type != JTokenType.Null)
                            return valorJson.ToString();
                    }
                }
                catch { }
            }

            // 2) Formulario: codigo=7790895000123
            if (texto.IndexOf('=') >= 0 && texto.IndexOf('{') < 0)
            {
                string valor = ObtenerParametro(texto, "codigo");
                if (string.IsNullOrEmpty(valor)) valor = ObtenerParametro(texto, "code");
                if (string.IsNullOrEmpty(valor)) valor = ObtenerParametro(texto, "barcode");
                if (!string.IsNullOrEmpty(valor)) return valor;
            }

            // 3) Texto plano (el código solo)
            return texto;
        }

        private static Producto BuscarProducto(string codigo)
        {
            Func<string, Producto> buscador = BuscadorProductos;
            if (buscador == null || string.IsNullOrWhiteSpace(codigo)) return null;

            try { return buscador(codigo); }
            catch { return null; }
        }

        private static string ConstruirRespuesta(string codigo, Producto p, CodigoEscaneadoEventArgs aviso)
        {
            JObject doc = new JObject();
            doc["ok"] = true;
            doc["codigo"] = codigo;
            doc["destino"] = aviso == null ? DestinoTodos : aviso.Destino;
            doc["encontrado"] = aviso != null ? aviso.Encontrado : (p != null);

            if (p != null)
            {
                JObject prod = new JObject();
                prod["nombre"] = p.Nombre ?? string.Empty;
                prod["categoria"] = p.Categoria ?? string.Empty;
                prod["unidad"] = p.Unidad ?? string.Empty;
                prod["medida"] = (double)p.Medida;
                prod["precio"] = (double)p.Precio;
                prod["cantidad"] = p.Cantidad;
                doc["producto"] = prod;
                doc["mensaje"] = "Producto encontrado";
            }
            else
            {
                doc["mensaje"] = "Producto no registrado en el sistema";
            }

            // Confirmación del formulario que tomó el escaneo (Caja / Agregar).
            JObject cajero = new JObject();
            cajero["ok"] = aviso == null ? (p != null) : aviso.Ok;
            cajero["procesado"] = aviso != null && aviso.Procesado;
            cajero["mensaje"] = (aviso == null || string.IsNullOrEmpty(aviso.Mensaje))
                ? string.Empty
                : aviso.Mensaje;
            doc["cajero"] = cajero;

            return doc.ToString(Formatting.None);
        }

    }
}
