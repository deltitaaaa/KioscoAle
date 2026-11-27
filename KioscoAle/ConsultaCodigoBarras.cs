using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using Newtonsoft.Json.Linq;

namespace KioscoAle
{
    /// <summary>Datos de un producto obtenidos de una base de códigos de barras en internet.</summary>
    public class DatosProductoInternet
    {
        public string Nombre { get; set; }
        public string Marca { get; set; }
        public string Categoria { get; set; }
        public string Unidad { get; set; }
        public decimal Medida { get; set; }
        public string Fuente { get; set; }
    }

    /// <summary>
    /// Busca un código de barras en bases públicas de internet (Open Food Facts y
    /// Open Products Facts) para averiguar el nombre del producto y otros datos.
    /// No requiere clave de API. Si no encuentra nada, devuelve null.
    /// </summary>
    public static class ConsultaCodigoBarras
    {
        private const string Campos =
            "product_name,product_name_es,generic_name,brands,categories,categories_tags,quantity";

        private static readonly string[] Plantillas =
        {
            "https://world.openfoodfacts.org/api/v2/product/{0}.json?fields=" + Campos,
            "https://world.openproductsfacts.org/api/v2/product/{0}.json?fields=" + Campos
        };

        private static readonly string[] NombresFuente =
        {
            "Open Food Facts",
            "Open Products Facts"
        };

        /// <summary>Busca el código en internet. Devuelve null si no se encuentra.</summary>
        public static DatosProductoInternet Buscar(string codigo)
        {
            if (string.IsNullOrWhiteSpace(codigo))
                return null;

            try { ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12; }
            catch { }

            for (int i = 0; i < Plantillas.Length; i++)
            {
                try
                {
                    string url = string.Format(Plantillas[i], Uri.EscapeDataString(codigo.Trim()));
                    string json = Descargar(url);
                    if (string.IsNullOrEmpty(json))
                        continue;

                    DatosProductoInternet datos = Interpretar(json);
                    if (datos != null)
                    {
                        datos.Fuente = NombresFuente[i];
                        return datos;
                    }
                }
                catch { /* se intenta la siguiente fuente */ }
            }

            return null;
        }

        private static string Descargar(string url)
        {
            HttpWebRequest peticion = (HttpWebRequest)WebRequest.Create(url);
            peticion.UserAgent = "KioscoAle/1.0 (Windows; .NET Framework 4.7.2)";
            peticion.Timeout = 8000;
            peticion.ReadWriteTimeout = 8000;
            peticion.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;

            using (HttpWebResponse respuesta = (HttpWebResponse)peticion.GetResponse())
            using (Stream flujo = respuesta.GetResponseStream())
            using (StreamReader lector = new StreamReader(flujo, Encoding.UTF8))
            {
                return lector.ReadToEnd();
            }
        }

        private static DatosProductoInternet Interpretar(string json)
        {
            JObject doc;
            try { doc = JObject.Parse(json); }
            catch { return null; }

            JToken estado = doc["status"];
            if (estado == null || (int)estado != 1)
                return null;

            JToken producto = doc["product"];
            if (producto == null || producto.Type != JTokenType.Object)
                return null;

            JObject p = (JObject)producto;

            string nombre = Texto(p, "product_name_es");
            if (string.IsNullOrEmpty(nombre)) nombre = Texto(p, "product_name");
            if (string.IsNullOrEmpty(nombre)) nombre = Texto(p, "generic_name");
            if (string.IsNullOrEmpty(nombre)) return null; // sin nombre no sirve

            DatosProductoInternet datos = new DatosProductoInternet();
            datos.Nombre = nombre;
            datos.Marca = Texto(p, "brands");
            datos.Categoria = MapearCategoria(p);
            ParsearCantidad(Texto(p, "quantity"), datos);
            return datos;
        }

        private static string Texto(JObject doc, string clave)
        {
            if (doc == null) return null;
            JToken v = doc[clave];
            if (v == null || v.Type == JTokenType.Null) return null;
            string s = v.ToString();
            return string.IsNullOrWhiteSpace(s) ? null : s.Trim();
        }

        /// <summary>Intenta traducir la categoría de la web a una de las del kiosco.</summary>
        private static string MapearCategoria(JObject p)
        {
            string texto = string.Empty;

            JToken etiquetas = p["categories_tags"];
            if (etiquetas != null && etiquetas.Type == JTokenType.Array)
            {
                foreach (JToken t in (JArray)etiquetas)
                    texto += " " + t.ToString().ToLowerInvariant();
            }
            JToken categorias = p["categories"];
            if (categorias != null)
                texto += " " + categorias.ToString().ToLowerInvariant();

            if (texto.Contains("beverage") || texto.Contains("drink") || texto.Contains("bebida") ||
                texto.Contains("water") || texto.Contains("juice") || texto.Contains("soda") ||
                texto.Contains("cola") || texto.Contains("gaseosa") || texto.Contains("cerveza"))
                return "Bebidas";

            if (texto.Contains("snack") || texto.Contains("chips") || texto.Contains("aperitivo") ||
                texto.Contains("papas fritas"))
                return "Snacks";

            if (texto.Contains("candy") || texto.Contains("confection") || texto.Contains("chocolate") ||
                texto.Contains("golosina") || texto.Contains("sweet") || texto.Contains("biscuit") ||
                texto.Contains("cookie") || texto.Contains("gallet") || texto.Contains("alfajor"))
                return "Golosinas";

            if (texto.Contains("clean") || texto.Contains("detergent") || texto.Contains("limpieza") ||
                texto.Contains("soap") || texto.Contains("jabon") || texto.Contains("lavandina"))
                return "Limpieza";

            if (texto.Contains("cigarette") || texto.Contains("tobacco") || texto.Contains("cigarrillo"))
                return "Cigarrillos";

            return string.Empty;
        }

        /// <summary>Extrae la cantidad y la unidad desde textos como "1.5 L", "500 ml", "40 g".</summary>
        private static void ParsearCantidad(string cantidad, DatosProductoInternet datos)
        {
            if (string.IsNullOrWhiteSpace(cantidad))
                return;

            Match m = Regex.Match(cantidad,
                @"(\d+[.,]?\d*)\s*(kg|kilo|kilos|lts|lt|litros|litro|mls|mililitros|mililitro|ml|grs|gramos|gramo|gr|cl|l|g)\b",
                RegexOptions.IgnoreCase);

            if (!m.Success)
                return;

            decimal valor;
            if (!decimal.TryParse(m.Groups[1].Value.Replace(',', '.'),
                    NumberStyles.Number, CultureInfo.InvariantCulture, out valor))
                return;

            string u = m.Groups[2].Value.ToLowerInvariant();

            if (u == "l" || u.StartsWith("lt") || u.StartsWith("litro"))
                datos.Unidad = "Litros";
            else if (u == "ml" || u == "mls" || u.StartsWith("mililitro"))
                datos.Unidad = "Mililitros";
            else if (u == "cl")
            {
                datos.Unidad = "Mililitros";
                valor = valor * 10m; // centilitros -> mililitros
            }
            else if (u == "kg" || u.StartsWith("kilo"))
                datos.Unidad = "Kilos";
            else if (u == "g" || u == "gr" || u == "grs" || u.StartsWith("gramo"))
                datos.Unidad = "Gramos";
            else
                return;

            datos.Medida = valor;
        }
    }
}
