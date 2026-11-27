using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

namespace KioscoAle
{
    /// <summary>
    /// Utilidad para guardar y mostrar la foto de un producto. La imagen se
    /// almacena como JPEG dentro de la columna LONGBLOB de MariaDB.
    /// </summary>
    public static class FotoProducto
    {
        private const int LadoMaximo = 320;
        private const int BytesMaximos = 2 * 1024 * 1024;

        /// <summary>Lee un archivo de imagen y lo devuelve listo para guardar.</summary>
        public static byte[] DesdeArchivo(string ruta)
        {
            if (string.IsNullOrWhiteSpace(ruta) || !File.Exists(ruta))
                throw new FileNotFoundException("No se encontró la imagen.", ruta);

            using (Image original = Image.FromFile(ruta))
                return DesdeImagen(original);
        }

        /// <summary>Reduce la imagen y la convierte a JPEG para no recargar la base.</summary>
        public static byte[] DesdeImagen(Image imagen)
        {
            if (imagen == null) return null;

            int ancho = imagen.Width;
            int alto = imagen.Height;
            if (ancho <= 0 || alto <= 0)
                throw new ArgumentException("La imagen no tiene dimensiones válidas.");

            double escala = Math.Min(1d, (double)LadoMaximo / Math.Max(ancho, alto));
            int nuevoAncho = Math.Max(1, (int)Math.Round(ancho * escala));
            int nuevoAlto = Math.Max(1, (int)Math.Round(alto * escala));

            using (Bitmap copia = new Bitmap(nuevoAncho, nuevoAlto, PixelFormat.Format24bppRgb))
            {
                using (Graphics g = Graphics.FromImage(copia))
                {
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.SmoothingMode = SmoothingMode.HighQuality;
                    g.DrawImage(imagen, 0, 0, nuevoAncho, nuevoAlto);
                }

                byte[] bytes = GuardarJpeg(copia);
                if (bytes.Length > BytesMaximos)
                    throw new InvalidOperationException("La foto es demasiado grande.");
                return bytes;
            }
        }

        /// <summary>Devuelve una imagen independiente del array de bytes.</summary>
        public static Image AImagen(byte[] bytes)
        {
            if (bytes == null || bytes.Length == 0) return null;

            try
            {
                using (MemoryStream ms = new MemoryStream(bytes))
                using (Image temporal = Image.FromStream(ms))
                    return new Bitmap(temporal);
            }
            catch
            {
                return null;
            }
        }

        private static byte[] GuardarJpeg(Image imagen)
        {
            ImageCodecInfo codec = null;
            foreach (ImageCodecInfo info in ImageCodecInfo.GetImageEncoders())
            {
                if (info.MimeType == "image/jpeg")
                {
                    codec = info;
                    break;
                }
            }

            using (EncoderParameters parametros = new EncoderParameters(1))
            {
                parametros.Param[0] = new EncoderParameter(Encoder.Quality, 82L);
                using (MemoryStream ms = new MemoryStream())
                {
                    if (codec == null) imagen.Save(ms, ImageFormat.Jpeg);
                    else imagen.Save(ms, codec, parametros);
                    return ms.ToArray();
                }
            }
        }
    }
}
