using System.Drawing;
using System.IO;

namespace KioscoAle.Properties
{
    /// <summary>
    /// Recursos incrustados del proyecto (por ejemplo el logotipo del sistema).
    /// Se leen del PNG incrustado para que funcione también en el Diseñador.
    /// </summary>
    internal static class Resources
    {
        /// <summary>Logotipo de Kiosco Ale (imagen PNG).</summary>
        internal static Bitmap logo
        {
            get
            {
                using (Stream datos = typeof(Resources).Assembly
                    .GetManifestResourceStream("KioscoAle.logo.png"))
                {
                    if (datos == null) return null;
                    using (Bitmap original = new Bitmap(datos))
                        return new Bitmap(original);
                }
            }
        }
    }
}
