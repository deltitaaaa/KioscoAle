using System;
using System.Drawing;
using System.Windows.Forms;

namespace KioscoAle
{
    
    public static class Tema
    {
        // ------------------------------------------------------------------
        //  Paleta de colores
        // ------------------------------------------------------------------

        /// <summary>Morado del logotipo (cabeceras y botones).</summary>
        public static readonly Color Primario = Color.FromArgb(70, 46, 104);

        /// <summary>Morado más claro para detalles.</summary>
        public static readonly Color PrimarioClaro = Color.FromArgb(107, 76, 143);

        /// <summary>Rojo del logotipo (botón principal y franjas).</summary>
        public static readonly Color Acento = Color.FromArgb(231, 74, 91);

        /// <summary>Rojo oscuro para bordes del acento.</summary>
        public static readonly Color AcentoOscuro = Color.FromArgb(190, 58, 72);

        /// <summary>Fondo claro de los formularios.</summary>
        public static readonly Color Fondo = Color.FromArgb(244, 246, 250);

        /// <summary>Superficie blanca de tarjetas y campos.</summary>
        public static readonly Color Superficie = Color.White;

        /// <summary>Color del texto principal.</summary>
        public static readonly Color Texto = Color.FromArgb(31, 41, 55);

        /// <summary>Color del texto secundario.</summary>
        public static readonly Color TextoSuave = Color.FromArgb(107, 114, 128);

        /// <summary>Borde suave de tarjetas y campos.</summary>
        public static readonly Color Borde = Color.FromArgb(203, 213, 225);

        /// <summary>Color de filas alternadas de las tablas.</summary>
        public static readonly Color FilaAlterna = Color.FromArgb(241, 245, 249);

        /// <summary>Azul claro de selección.</summary>
        public static readonly Color Seleccion = Color.FromArgb(219, 234, 254);

        /// <summary>Texto claro sobre fondos oscuros.</summary>
        public static readonly Color TextoSobreOscuro = Color.FromArgb(226, 232, 240);

        /// <summary>Verde para estados correctos.</summary>
        public static readonly Color Verde = Color.FromArgb(16, 185, 129);

        /// <summary>Rojo para estados de error o salida.</summary>
        public static readonly Color Rojo = Color.FromArgb(220, 38, 38);

        public static readonly Font Fuente = new Font("Segoe UI", 9.75F);
        public static readonly Font FuenteBoton = new Font("Segoe UI", 10F, FontStyle.Bold);
        public static readonly Font FuenteCampo = new Font("Segoe UI", 10F);

        // ------------------------------------------------------------------
        //  Aplicación general
        // ------------------------------------------------------------------

        /// <summary>Aplica el fondo y la tipografía base a un formulario.</summary>
        public static void Base(Form form)
        {
            form.AutoScaleMode = AutoScaleMode.None;
            form.BackColor = Fondo;
            form.ForeColor = Texto;
            form.Font = Fuente;
            form.StartPosition = FormStartPosition.CenterScreen;
        }

        /// <summary>
        /// Agrega la cabecera de color con el título y la franja de acento.
        /// Devuelve el panel de cabecera.
        /// </summary>
        public static Panel Cabecera(Form form, string titulo, string subtitulo, int alto)
        {
            Panel cab = new Panel();
            cab.Name = "panelCabecera";
            cab.Location = new Point(0, 0);
            cab.Size = new Size(form.ClientSize.Width, alto);
            cab.BackColor = Primario;
            form.Controls.Add(cab);

            Label tituloLbl = new Label();
            tituloLbl.Text = titulo;
            tituloLbl.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            tituloLbl.ForeColor = Color.White;
            tituloLbl.BackColor = Color.Transparent;
            tituloLbl.AutoSize = true;
            tituloLbl.Location = new Point(20, alto / 2 - 26);
            cab.Controls.Add(tituloLbl);

            if (!string.IsNullOrEmpty(subtitulo))
            {
                Label subLbl = new Label();
                subLbl.Text = subtitulo;
                subLbl.Font = new Font("Segoe UI", 9.75F);
                subLbl.ForeColor = TextoSobreOscuro;
                subLbl.BackColor = Color.Transparent;
                subLbl.AutoSize = true;
                subLbl.Location = new Point(22, alto / 2 + 2);
                cab.Controls.Add(subLbl);
            }

            Panel franja = new Panel();
            franja.Name = "panelFranja";
            franja.Location = new Point(0, alto);
            franja.Size = new Size(form.ClientSize.Width, 4);
            franja.BackColor = Acento;
            form.Controls.Add(franja);

            cab.BringToFront();
            franja.BringToFront();
            return cab;
        }

        /// <summary>Baja los controles indicados para dejar espacio a la cabecera.</summary>
        public static void Desplazar(Control[] controles, int dy)
        {
            foreach (Control c in controles)
            {
                if (c.Name == "panelCabecera" || c.Name == "panelFranja")
                    continue;
                c.Top += dy;
            }
        }

        /// <summary>
        /// Aplica la cabecera y estiliza los controles existentes de un formulario.
        /// El título original (lblTitulo) se convierte en subtítulo de sección.
        /// </summary>
        public static void CabeceraYControles(
            Form form, string titulo, string subtitulo, string tituloSeccion, int desplazamiento)
        {
            Base(form);

            Control[] originales = new Control[form.Controls.Count];
            form.Controls.CopyTo(originales, 0);

            Cabecera(form, titulo, subtitulo, 68);
            Desplazar(originales, desplazamiento);

            EstilizarControles(form);

            Label seccion = Buscar<Label>(form, "lblTitulo");
            if (seccion != null && !string.IsNullOrEmpty(tituloSeccion))
            {
                seccion.Text = tituloSeccion;
                seccion.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
                seccion.ForeColor = Primario;
            }
        }

        /// <summary>Recorre los controles y aplica el estilo según su tipo.</summary>
        public static void EstilizarControles(Control contenedor)
        {
            foreach (Control c in contenedor.Controls)
            {
                if (c.Name == "panelCabecera" || c.Name == "panelFranja")
                    continue;

                if (c is Button)
                    Boton((Button)c, Primario);
                else if (c is TextBox)
                    Caja((TextBox)c);
                else if (c is ComboBox)
                    Combo((ComboBox)c);
                else if (c is DataGridView)
                    Grilla((DataGridView)c);
                else if (c is Label)
                    Etiqueta((Label)c);

                if (c.HasChildren)
                    EstilizarControles(c);
            }
        }

        // ------------------------------------------------------------------
        //  Controles
        // ------------------------------------------------------------------

        /// <summary>Botón plano con color, texto blanco y efecto al pasar el mouse.</summary>
        public static void Boton(Button b, Color color)
        {
            // Se quitan primero los manejadores para poder volver a aplicar el
            // estilo (por ejemplo al resaltar el botón principal) sin duplicarlos.
            b.MouseEnter -= ResaltarBoton;
            b.MouseLeave -= NormalizarBoton;

            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 1;
            b.FlatAppearance.BorderColor = Oscurecer(color, 0.18);
            b.BackColor = color;
            b.ForeColor = Color.White;
            b.Font = FuenteBoton;
            b.Cursor = Cursors.Hand;
            b.Tag = color;

            b.MouseEnter += ResaltarBoton;
            b.MouseLeave += NormalizarBoton;
        }

        /// <summary>
        /// Efecto opcional al pasar el mouse. Los colores base ya están asignados
        /// como propiedades en cada .Designer.cs; esto solo los aclara un instante.
        /// </summary>
        public static void ResaltarBoton(object sender, EventArgs e)
        {
            Button b = sender as Button;
            if (b != null && b.Tag is Color)
                b.BackColor = Aclarar((Color)b.Tag, 0.16);
        }

        public static void NormalizarBoton(object sender, EventArgs e)
        {
            Button b = sender as Button;
            if (b != null && b.Tag is Color)
                b.BackColor = (Color)b.Tag;
        }

        /// <summary>Resaltado opcional del campo con el foco.</summary>
        public static void Campo_Enter(object sender, EventArgs e)
        {
            TextBox t = sender as TextBox;
            if (t != null)
                t.BackColor = Color.FromArgb(255, 255, 247, 232);
        }

        public static void Campo_Leave(object sender, EventArgs e)
        {
            TextBox t = sender as TextBox;
            if (t != null)
                t.BackColor = Superficie;
        }

        /// <summary>Cuadro de texto blanco con borde y resaltado al enfocarlo.</summary>
        public static void Caja(TextBox t)
        {
            t.BorderStyle = BorderStyle.FixedSingle;
            t.BackColor = Superficie;
            t.ForeColor = Texto;
            t.Font = FuenteCampo;
            t.Padding = new Padding(3, 3, 3, 3);
            t.Enter += Caja_Enter;
            t.Leave += Caja_Leave;
        }

        private static void Caja_Enter(object sender, EventArgs e)
        {
            ((TextBox)sender).BackColor = Color.FromArgb(255, 255, 247, 232);
        }

        private static void Caja_Leave(object sender, EventArgs e)
        {
            ((TextBox)sender).BackColor = Superficie;
        }

        /// <summary>Combo desplegable con el mismo estilo que los campos.</summary>
        public static void Combo(ComboBox c)
        {
            c.FlatStyle = FlatStyle.Flat;
            c.BackColor = Superficie;
            c.ForeColor = Texto;
            c.Font = FuenteCampo;
        }

        /// <summary>Etiqueta con tipografía y color coherentes (respeta la cursiva).</summary>
        public static void Etiqueta(Label l)
        {
            FontStyle estilo = l.Font.Style;
            l.Font = new Font("Segoe UI", 9.75F, estilo);

            if (l.ForeColor == Color.DimGray ||
                l.ForeColor == Color.Gray ||
                l.ForeColor == Color.SteelBlue)
                l.ForeColor = TextoSuave;
        }

        /// <summary>Tabla con cabecera oscura, filas alternadas y selección suave.</summary>
        public static void Grilla(DataGridView g)
        {
            g.BackgroundColor = Superficie;
            g.GridColor = Borde;
            g.BorderStyle = BorderStyle.FixedSingle;
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            g.EnableHeadersVisualStyles = false;

            g.ColumnHeadersDefaultCellStyle.BackColor = Primario;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Primario;
            g.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;

            g.DefaultCellStyle.BackColor = Superficie;
            g.DefaultCellStyle.ForeColor = Texto;
            g.DefaultCellStyle.Font = FuenteCampo;
            g.DefaultCellStyle.SelectionBackColor = Seleccion;
            g.DefaultCellStyle.SelectionForeColor = Texto;

            g.AlternatingRowsDefaultCellStyle.BackColor = FilaAlterna;
            g.RowHeadersVisible = false;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        /// <summary>Dibuja un borde suave alrededor de un panel (tarjeta).</summary>
        public static void PintarBorde(object sender, PaintEventArgs e)
        {
            Control c = (Control)sender;
            ControlPaint.DrawBorder(e.Graphics, c.ClientRectangle, Borde, ButtonBorderStyle.Solid);
        }

        // ------------------------------------------------------------------
        //  Formularios concretos
        // ------------------------------------------------------------------

        /// <summary>Diseño de la pantalla de login.</summary>
        public static void AplicarLogin(Form form)
        {
            Base(form);
            form.Text = "Kiosco Ale - Iniciar sesión";
            form.WindowState = FormWindowState.Normal;
            form.ClientSize = new Size(900, 560);
            form.MaximizeBox = false;
            form.MinimizeBox = false;

            Label titulo = Buscar<Label>(form, "label1");
            Label documento = Buscar<Label>(form, "label2");
            TextBox caja = Buscar<TextBox>(form, "txtDNI");
            Button ingresar = Buscar<Button>(form, "btnIngresar");

            Panel cab = new Panel();
            cab.Name = "panelCabecera";
            cab.Location = new Point(0, 0);
            cab.Size = new Size(900, 110);
            cab.BackColor = Primario;
            form.Controls.Add(cab);

            if (titulo != null)
            {
                titulo.Text = "KIOSCO ALE";
                titulo.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
                titulo.ForeColor = Color.White;
                titulo.BackColor = Color.Transparent;
                titulo.AutoSize = true;
                titulo.Location = new Point(36, 24);
                cab.Controls.Add(titulo);
            }

            Label sub = new Label();
            sub.Text = "Sistema de gestión para kiosco";
            sub.Font = new Font("Segoe UI", 11F);
            sub.ForeColor = TextoSobreOscuro;
            sub.BackColor = Color.Transparent;
            sub.AutoSize = true;
            sub.Location = new Point(38, 72);
            cab.Controls.Add(sub);

            Panel franja = new Panel();
            franja.Name = "panelFranja";
            franja.Location = new Point(0, 110);
            franja.Size = new Size(900, 5);
            franja.BackColor = Acento;
            form.Controls.Add(franja);

            TextBox nombre = Buscar<TextBox>(form, "txtNombre");

            Panel tarjeta = new Panel();
            tarjeta.Name = "panelTarjeta";
            tarjeta.Location = new Point(250, 140);
            tarjeta.Size = new Size(400, 320);
            tarjeta.BackColor = Superficie;
            tarjeta.Paint += PintarBorde;
            form.Controls.Add(tarjeta);

            Label bienvenida = new Label();
            bienvenida.Text = "Inicie sesión";
            bienvenida.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            bienvenida.ForeColor = Primario;
            bienvenida.AutoSize = true;
            bienvenida.Location = new Point(30, 20);
            tarjeta.Controls.Add(bienvenida);

            if (documento != null)
            {
                documento.Text = "NRO. Documento (o clave de administrador)";
                documento.Font = new Font("Segoe UI", 9.5F);
                documento.ForeColor = TextoSuave;
                documento.AutoSize = true;
                documento.Location = new Point(30, 62);
                tarjeta.Controls.Add(documento);
            }

            if (caja != null)
            {
                caja.Location = new Point(30, 84);
                caja.Size = new Size(340, 34);
                Caja(caja);
                caja.Font = new Font("Segoe UI", 12F);
                tarjeta.Controls.Add(caja);
            }

            Label nombreLbl = new Label();
            nombreLbl.Text = "Nombre del empleado (solo si no es administrador)";
            nombreLbl.Font = new Font("Segoe UI", 9.5F);
            nombreLbl.ForeColor = TextoSuave;
            nombreLbl.AutoSize = true;
            nombreLbl.Location = new Point(30, 132);
            tarjeta.Controls.Add(nombreLbl);

            if (nombre != null)
            {
                nombre.Location = new Point(30, 154);
                nombre.Size = new Size(340, 34);
                Caja(nombre);
                nombre.Font = new Font("Segoe UI", 12F);
                tarjeta.Controls.Add(nombre);
            }

            if (ingresar != null)
            {
                ingresar.Location = new Point(30, 210);
                ingresar.Size = new Size(340, 44);
                tarjeta.Controls.Add(ingresar);
                Boton(ingresar, Acento);
                ingresar.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
                form.AcceptButton = ingresar;
            }

            Label pista = new Label();
            pista.Text = "Administrador: clave 1234 · Empleado: nombre + DNI";
            pista.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            pista.ForeColor = TextoSuave;
            pista.AutoSize = true;
            pista.Location = new Point(30, 272);
            tarjeta.Controls.Add(pista);
        }

        /// <summary>Diseño del menú principal.</summary>
        public static void AplicarMenu(Form form)
        {
            Base(form);
            form.Text = "Kiosco Ale - Menú principal";
            form.WindowState = FormWindowState.Normal;
            form.ClientSize = new Size(900, 560);
            form.MaximizeBox = false;

            Cabecera(form, "KIOSCO ALE", "Menú principal", 90);

            Label tituloOriginal = Buscar<Label>(form, "label1");
            if (tituloOriginal != null)
                tituloOriginal.Visible = false;

            Label indicacion = new Label();
            indicacion.Text = "Seleccione una opción";
            indicacion.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            indicacion.ForeColor = TextoSuave;
            indicacion.AutoSize = true;
            indicacion.Location = new Point(60, 120);
            form.Controls.Add(indicacion);

            ColocarBotonMenu(form, "button2", "CAJA", Primario, 60, 165);
            ColocarBotonMenu(form, "button1", "ALMACÉN", Primario, 250, 165);
            ColocarBotonMenu(form, "button4", "AGREGAR", Acento, 440, 165);
            ColocarBotonMenu(form, "button3", "EMPLEADO", Primario, 630, 165);
            ColocarBotonMenu(form, "button5", "SALIR", Rojo, 750, 480, 110, 42);

            Panel info = new Panel();
            info.Name = "panelInfo";
            info.Location = new Point(60, 290);
            info.Size = new Size(780, 110);
            info.BackColor = Superficie;
            info.Paint += PintarBorde;
            form.Controls.Add(info);

            Label infoTitulo = new Label();
            infoTitulo.Text = "Escaneo de códigos de barras";
            infoTitulo.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            infoTitulo.ForeColor = Primario;
            infoTitulo.AutoSize = true;
            infoTitulo.Location = new Point(20, 18);
            info.Controls.Add(infoTitulo);

            Label infoUsuario = new Label();
            infoUsuario.Text = "Usuario: " + SesionActual.Descripcion;
            infoUsuario.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            infoUsuario.ForeColor = Primario;
            infoUsuario.AutoSize = false;
            infoUsuario.Size = new Size(360, 24);
            infoUsuario.TextAlign = ContentAlignment.MiddleRight;
            infoUsuario.Location = new Point(400, 16);
            info.Controls.Add(infoUsuario);

            string estado = EscaneoService.Activo
                ? "Servidor activo en " + EscaneoService.UrlBase + "  (puerto " + EscaneoService.Puerto + ")"
                : "Servidor de escaneo no disponible";

            Label infoDetalle = new Label();
            infoDetalle.Text = estado;
            infoDetalle.Font = new Font("Segoe UI", 10F);
            infoDetalle.ForeColor = TextoSuave;
            infoDetalle.AutoSize = true;
            infoDetalle.Location = new Point(20, 52);
            info.Controls.Add(infoDetalle);

            Label pie = new Label();
            pie.Text = "Kiosco Ale · Gestión de productos";
            pie.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            pie.ForeColor = TextoSuave;
            pie.AutoSize = true;
            pie.Location = new Point(60, 520);
            form.Controls.Add(pie);
        }

        private static void ColocarBotonMenu(
            Form form, string nombre, string texto, Color color, int x, int y, int ancho = 170, int alto = 70)
        {
            Button b = Buscar<Button>(form, nombre);
            if (b == null)
                return;

            b.Text = texto;
            b.Location = new Point(x, y);
            b.Size = new Size(ancho, alto);
            Boton(b, color);
        }

        /// <summary>Diseño para módulos todavía vacíos (CAJA / Empleado).</summary>
        public static void AplicarVacio(Form form, string titulo, string subtitulo, string mensaje)
        {
            Base(form);
            form.ClientSize = new Size(800, 500);
            form.MaximizeBox = false;
            Cabecera(form, titulo, subtitulo, 68);

            Panel tarjeta = new Panel();
            tarjeta.Location = new Point(170, 155);
            tarjeta.Size = new Size(460, 190);
            tarjeta.BackColor = Superficie;
            tarjeta.Paint += PintarBorde;
            form.Controls.Add(tarjeta);

            Label principal = new Label();
            principal.Text = mensaje;
            principal.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            principal.ForeColor = Primario;
            principal.AutoSize = true;
            principal.Location = new Point(50, 60);
            tarjeta.Controls.Add(principal);

            Label detalle = new Label();
            detalle.Text = "Esta sección estará disponible próximamente.";
            detalle.Font = new Font("Segoe UI", 10F);
            detalle.ForeColor = TextoSuave;
            detalle.AutoSize = true;
            detalle.Location = new Point(50, 105);
            tarjeta.Controls.Add(detalle);
        }

        // ------------------------------------------------------------------
        //  Utilidades
        // ------------------------------------------------------------------

        private static T Buscar<T>(Control contenedor, string nombre) where T : Control
        {
            Control[] encontrados = contenedor.Controls.Find(nombre, true);
            return encontrados.Length > 0 ? encontrados[0] as T : null;
        }

        /// <summary>Mezcla un color con blanco para aclararlo.</summary>
        private static Color Aclarar(Color c, double cantidad)
        {
            int r = c.R + (int)((255 - c.R) * cantidad);
            int g = c.G + (int)((255 - c.G) * cantidad);
            int b = c.B + (int)((255 - c.B) * cantidad);
            return Color.FromArgb(r, g, b);
        }

        /// <summary>Mezcla un color con negro para oscurecerlo (bordes).</summary>
        private static Color Oscurecer(Color c, double cantidad)
        {
            int r = (int)(c.R * (1 - cantidad));
            int g = (int)(c.G * (1 - cantidad));
            int b = (int)(c.B * (1 - cantidad));
            return Color.FromArgb(r, g, b);
        }
    }
}
