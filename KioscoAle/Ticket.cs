using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Text;

namespace KioscoAle
{
    public static class Ticket
    {
        public static string Texto(IList<ItemVenta> items, decimal total, int numero, DateTime fecha,
                                   string empleado = null, decimal comision = 0m)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("========================================");
            sb.AppendLine("              KIOSCO ALE");
            sb.AppendLine("========================================");
            sb.AppendLine("Ticket Nro. " + numero.ToString("00000"));
            sb.AppendLine("Fecha: " + fecha.ToString("dd/MM/yyyy HH:mm:ss"));
            if (!string.IsNullOrEmpty(empleado))
                sb.AppendLine("Atendido por: " + empleado);
            sb.AppendLine("----------------------------------------");

            foreach (ItemVenta it in items)
            {
                sb.AppendLine(it.Cantidad.ToString("0.##") + " x " + it.Nombre);
                sb.AppendLine("   " + MedidaTexto(it) +
                              " | " + Money(it.PrecioUnitario) + " c/u" +
                              "  =  " + Money(it.Subtotal));
            }

            sb.AppendLine("----------------------------------------");
            sb.AppendLine("TOTAL:".PadRight(30) + Money(total));
            if (comision > 0m)
                sb.AppendLine("Comisión:".PadRight(30) + Money(comision));
            sb.AppendLine("----------------------------------------");
            sb.AppendLine("Articulos: " + items.Count);
            sb.AppendLine("      ¡Gracias por su compra!");
            sb.AppendLine("========================================");
            return sb.ToString();
        }

        /// <summary>Ticket en HTML, optimizado para verse en el celular.</summary>
        public static string Html(IList<ItemVenta> items, decimal total, int numero, DateTime fecha,
                                  string empleado = null, decimal comision = 0m)
        {
            StringBuilder sb = new StringBuilder();

            sb.Append("<!DOCTYPE html><html lang='es'><head><meta charset='utf-8'>");
            sb.Append("<meta name='viewport' content='width=device-width,initial-scale=1'>");
            sb.Append("<title>Ticket Kiosco Ale</title>");
            sb.Append("<style>");
            sb.Append("body{font-family:Segoe UI,Arial,sans-serif;background:#F4F6FA;margin:0;padding:20px;color:#1F2937}");
            sb.Append(".ticket{max-width:420px;margin:0 auto;background:#fff;border-radius:14px;overflow:hidden;box-shadow:0 8px 24px rgba(15,23,42,.12)}");
            sb.Append(".cab{background:#462E68;color:#fff;padding:22px;text-align:center}");
            sb.Append(".cab h1{margin:0;font-size:24px;letter-spacing:2px}");
            sb.Append(".cab p{margin:6px 0 0;font-size:12px;color:#E2E8F0}");
            sb.Append(".franja{height:5px;background:#E74A5B}");
            sb.Append(".cuerpo{padding:18px}");
            sb.Append(".meta{display:flex;justify-content:space-between;font-size:12px;color:#6B7280;border-bottom:1px dashed #CBD5E1;padding-bottom:10px}");
            sb.Append("table{width:100%;border-collapse:collapse;margin-top:12px;font-size:14px}");
            sb.Append("th{text-align:left;color:#6B7280;font-size:11px;border-bottom:1px solid #E2E8F0;padding:6px 0}");
            sb.Append("th.r,td.r{text-align:right}");
            sb.Append("td{padding:9px 0;border-bottom:1px solid #F1F5F9;vertical-align:top}");
            sb.Append(".nom{font-weight:600;color:#462E68}");
            sb.Append(".det{font-size:11px;color:#6B7280;margin-top:3px}");
            sb.Append(".total{display:flex;justify-content:space-between;align-items:center;margin-top:14px;padding:14px;background:#462E68;color:#fff;border-radius:10px;font-size:18px;font-weight:bold}");
            sb.Append(".pie{text-align:center;color:#6B7280;font-size:12px;margin-top:18px}");
            sb.Append(".atendido{font-size:12px;color:#6B7280;margin-top:6px}");
            sb.Append(".comision{font-size:12px;color:#6B7280;margin-top:8px;text-align:right}");
            sb.Append(".btn{display:block;width:100%;margin-top:18px;padding:12px;border:0;border-radius:10px;background:#E74A5B;color:#fff;font-size:16px;font-weight:bold}");
            sb.Append("</style></head><body>");
            sb.Append("<div class='ticket'>");
            sb.Append("<div class='cab'><h1>KIOSCO ALE</h1><p>Ticket virtual</p></div>");
            sb.Append("<div class='franja'></div>");
            sb.Append("<div class='cuerpo'>");
            sb.Append("<div class='meta'><span>Ticket Nro. " + numero.ToString("00000") + "</span><span>" +
                      WebUtility.HtmlEncode(fecha.ToString("dd/MM/yyyy HH:mm")) + "</span></div>");
            if (!string.IsNullOrEmpty(empleado))
                sb.Append("<div class='atendido'>Atendido por: " +
                          WebUtility.HtmlEncode(empleado) + "</div>");
            sb.Append("<table><thead><tr><th>Producto</th><th class='r'>Cant.</th><th class='r'>Subtotal</th></tr></thead><tbody>");

            foreach (ItemVenta it in items)
            {
                sb.Append("<tr><td><span class='nom'>" + WebUtility.HtmlEncode(it.Nombre ?? string.Empty) + "</span>" +
                          "<div class='det'>" + WebUtility.HtmlEncode(MedidaTexto(it)) + " · " +
                          WebUtility.HtmlEncode(Money(it.PrecioUnitario)) + " c/u</div></td>" +
                          "<td class='r'>" + it.Cantidad.ToString("0.##") + "</td>" +
                          "<td class='r'>" + WebUtility.HtmlEncode(Money(it.Subtotal)) + "</td></tr>");
            }

            sb.Append("</tbody></table>");
            sb.Append("<div class='total'><span>TOTAL</span><span>" + WebUtility.HtmlEncode(Money(total)) + "</span></div>");
            if (comision > 0m)
                sb.Append("<div class='comision'>Comisión del empleado: " +
                          WebUtility.HtmlEncode(Money(comision)) + "</div>");
            sb.Append("<div class='pie'>" + items.Count + " artículo(s) · ¡Gracias por su compra!</div>");
            sb.Append("<button class='btn' onclick='window.print()'>Imprimir ticket</button>");
            sb.Append("</div></div></body></html>");
            return sb.ToString();
        }

        private static string MedidaTexto(ItemVenta it)
        {
            if (it.Medida > 0m && !string.IsNullOrEmpty(it.Unidad))
                return it.Unidad + " " + it.Medida.ToString("0.##");
            if (!string.IsNullOrEmpty(it.Unidad))
                return it.Unidad;
            return "Unidad";
        }

        private static string Money(decimal valor)
        {
            string simbolo = CultureInfo.CurrentCulture.NumberFormat.CurrencySymbol;
            return simbolo + " " + valor.ToString("N2", CultureInfo.CurrentCulture);
        }
    }
}
