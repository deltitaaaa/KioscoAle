namespace KioscoAle
{
    partial class Inicio
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panelCabecera = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.panelFranja = new System.Windows.Forms.Panel();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.lblIndicacion = new System.Windows.Forms.Label();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button5 = new System.Windows.Forms.Button();
            this.panelInfo = new System.Windows.Forms.Panel();
            this.lblEscaneoTitulo = new System.Windows.Forms.Label();
            this.lblUsuario = new System.Windows.Forms.Label();
            this.lblDetalleEscaneo = new System.Windows.Forms.Label();
            this.lblPie = new System.Windows.Forms.Label();
            this.panelCabecera.SuspendLayout();
            this.panelInfo.SuspendLayout();
            this.SuspendLayout();
            //
            // panelCabecera
            //
            this.panelCabecera.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(46)))), ((int)(((byte)(104)))));
            this.panelCabecera.Controls.Add(this.label1);
            this.panelCabecera.Controls.Add(this.lblSubtitulo);
            this.panelCabecera.Controls.Add(this.picLogo);
            this.panelCabecera.Location = new System.Drawing.Point(0, 0);
            this.panelCabecera.Name = "panelCabecera";
            this.panelCabecera.Size = new System.Drawing.Size(900, 90);
            this.panelCabecera.TabIndex = 0;
            //
            // label1
            //
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(20, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(150, 30);
            this.label1.TabIndex = 0;
            this.label1.Text = "KIOSCO ALE";
            //
            // lblSubtitulo
            //
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.BackColor = System.Drawing.Color.Transparent;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.lblSubtitulo.Location = new System.Drawing.Point(22, 47);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new System.Drawing.Size(105, 17);
            this.lblSubtitulo.TabIndex = 1;
            this.lblSubtitulo.Text = "Menú principal";
            //
            // picLogo
            //
            this.picLogo.BackColor = System.Drawing.Color.Transparent;
            this.picLogo.Image = global::KioscoAle.Properties.Resources.logo;
            this.picLogo.Location = new System.Drawing.Point(810, 10);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(70, 70);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.TabIndex = 2;
            this.picLogo.TabStop = false;
            //
            // panelFranja
            //
            this.panelFranja.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(74)))), ((int)(((byte)(91)))));
            this.panelFranja.Location = new System.Drawing.Point(0, 90);
            this.panelFranja.Name = "panelFranja";
            this.panelFranja.Size = new System.Drawing.Size(900, 4);
            this.panelFranja.TabIndex = 1;
            //
            // lblIndicacion
            //
            this.lblIndicacion.AutoSize = true;
            this.lblIndicacion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblIndicacion.Location = new System.Drawing.Point(60, 120);
            this.lblIndicacion.Name = "lblIndicacion";
            this.lblIndicacion.Size = new System.Drawing.Size(150, 20);
            this.lblIndicacion.TabIndex = 2;
            this.lblIndicacion.Text = "Seleccione una opción";
            //
            // button2 (CAJA)
            //
            this.button2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(46)))), ((int)(((byte)(104)))));
            this.button2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button2.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(29)))), ((int)(((byte)(67)))));
            this.button2.FlatAppearance.BorderSize = 1;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.button2.ForeColor = System.Drawing.Color.White;
            this.button2.Location = new System.Drawing.Point(60, 165);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(170, 70);
            this.button2.TabIndex = 3;
            this.button2.Tag = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(46)))), ((int)(((byte)(104)))));
            this.button2.Text = "CAJA";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            this.button2.MouseEnter += new System.EventHandler(Tema.ResaltarBoton);
            this.button2.MouseLeave += new System.EventHandler(Tema.NormalizarBoton);
            //
            // button1 (ALMACÉN)
            //
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(46)))), ((int)(((byte)(104)))));
            this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(29)))), ((int)(((byte)(67)))));
            this.button1.FlatAppearance.BorderSize = 1;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(250, 165);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(170, 70);
            this.button1.TabIndex = 4;
            this.button1.Tag = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(46)))), ((int)(((byte)(104)))));
            this.button1.Text = "ALMACÉN";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click_1);
            this.button1.MouseEnter += new System.EventHandler(Tema.ResaltarBoton);
            this.button1.MouseLeave += new System.EventHandler(Tema.NormalizarBoton);
            //
            // button4 (AGREGAR)
            //
            this.button4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(74)))), ((int)(((byte)(91)))));
            this.button4.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button4.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(58)))), ((int)(((byte)(72)))));
            this.button4.FlatAppearance.BorderSize = 1;
            this.button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button4.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.button4.ForeColor = System.Drawing.Color.White;
            this.button4.Location = new System.Drawing.Point(440, 165);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(170, 70);
            this.button4.TabIndex = 5;
            this.button4.Tag = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(74)))), ((int)(((byte)(91)))));
            this.button4.Text = "AGREGAR";
            this.button4.UseVisualStyleBackColor = false;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            this.button4.MouseEnter += new System.EventHandler(Tema.ResaltarBoton);
            this.button4.MouseLeave += new System.EventHandler(Tema.NormalizarBoton);
            //
            // button3 (EMPLEADO)
            //
            this.button3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(46)))), ((int)(((byte)(104)))));
            this.button3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button3.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(29)))), ((int)(((byte)(67)))));
            this.button3.FlatAppearance.BorderSize = 1;
            this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button3.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.button3.ForeColor = System.Drawing.Color.White;
            this.button3.Location = new System.Drawing.Point(630, 165);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(170, 70);
            this.button3.TabIndex = 6;
            this.button3.Tag = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(46)))), ((int)(((byte)(104)))));
            this.button3.Text = "EMPLEADO";
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            this.button3.MouseEnter += new System.EventHandler(Tema.ResaltarBoton);
            this.button3.MouseLeave += new System.EventHandler(Tema.NormalizarBoton);
            //
            // button5 (SALIR)
            //
            this.button5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.button5.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button5.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.button5.FlatAppearance.BorderSize = 1;
            this.button5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button5.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.button5.ForeColor = System.Drawing.Color.White;
            this.button5.Location = new System.Drawing.Point(750, 480);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(110, 42);
            this.button5.TabIndex = 7;
            this.button5.Tag = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.button5.Text = "SALIR";
            this.button5.UseVisualStyleBackColor = false;
            this.button5.Click += new System.EventHandler(this.button5_Click);
            this.button5.MouseEnter += new System.EventHandler(Tema.ResaltarBoton);
            this.button5.MouseLeave += new System.EventHandler(Tema.NormalizarBoton);
            //
            // panelInfo
            //
            this.panelInfo.BackColor = System.Drawing.Color.White;
            this.panelInfo.Controls.Add(this.lblEscaneoTitulo);
            this.panelInfo.Controls.Add(this.lblUsuario);
            this.panelInfo.Controls.Add(this.lblDetalleEscaneo);
            this.panelInfo.Location = new System.Drawing.Point(60, 290);
            this.panelInfo.Name = "panelInfo";
            this.panelInfo.Paint += new System.Windows.Forms.PaintEventHandler(Tema.PintarBorde);
            this.panelInfo.Size = new System.Drawing.Size(780, 110);
            this.panelInfo.TabIndex = 8;
            //
            // lblEscaneoTitulo
            //
            this.lblEscaneoTitulo.AutoSize = true;
            this.lblEscaneoTitulo.BackColor = System.Drawing.Color.Transparent;
            this.lblEscaneoTitulo.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblEscaneoTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(46)))), ((int)(((byte)(104)))));
            this.lblEscaneoTitulo.Location = new System.Drawing.Point(20, 18);
            this.lblEscaneoTitulo.Name = "lblEscaneoTitulo";
            this.lblEscaneoTitulo.Size = new System.Drawing.Size(230, 24);
            this.lblEscaneoTitulo.TabIndex = 0;
            this.lblEscaneoTitulo.Text = "Escaneo de códigos de barras";
            //
            // lblUsuario
            //
            this.lblUsuario.BackColor = System.Drawing.Color.Transparent;
            this.lblUsuario.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblUsuario.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(46)))), ((int)(((byte)(104)))));
            this.lblUsuario.Location = new System.Drawing.Point(400, 16);
            this.lblUsuario.Name = "lblUsuario";
            this.lblUsuario.Size = new System.Drawing.Size(360, 24);
            this.lblUsuario.TabIndex = 1;
            this.lblUsuario.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblUsuario.Text = "Usuario: Administrador";
            //
            // lblDetalleEscaneo
            //
            this.lblDetalleEscaneo.AutoSize = true;
            this.lblDetalleEscaneo.BackColor = System.Drawing.Color.Transparent;
            this.lblDetalleEscaneo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDetalleEscaneo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblDetalleEscaneo.Location = new System.Drawing.Point(20, 52);
            this.lblDetalleEscaneo.Name = "lblDetalleEscaneo";
            this.lblDetalleEscaneo.Size = new System.Drawing.Size(300, 17);
            this.lblDetalleEscaneo.TabIndex = 2;
            this.lblDetalleEscaneo.Text = "Servidor de escaneo no disponible";
            //
            // lblPie
            //
            this.lblPie.AutoSize = true;
            this.lblPie.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblPie.Location = new System.Drawing.Point(60, 520);
            this.lblPie.Name = "lblPie";
            this.lblPie.Size = new System.Drawing.Size(240, 17);
            this.lblPie.TabIndex = 9;
            this.lblPie.Text = "Kiosco Ale · Gestión de productos";
            //
            // Inicio
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(900, 560);
            this.Controls.Add(this.panelFranja);
            this.Controls.Add(this.panelCabecera);
            this.Controls.Add(this.button5);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.lblIndicacion);
            this.Controls.Add(this.panelInfo);
            this.Controls.Add(this.lblPie);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.MaximizeBox = false;
            this.Name = "Inicio";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Kiosco Ale - Menú principal";
            this.panelCabecera.ResumeLayout(false);
            this.panelCabecera.PerformLayout();
            this.panelInfo.ResumeLayout(false);
            this.panelInfo.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panelCabecera;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Panel panelFranja;
        private System.Windows.Forms.Label lblIndicacion;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Panel panelInfo;
        private System.Windows.Forms.Label lblEscaneoTitulo;
        private System.Windows.Forms.Label lblUsuario;
        private System.Windows.Forms.Label lblDetalleEscaneo;
        private System.Windows.Forms.Label lblPie;
        private System.Windows.Forms.PictureBox picLogo;
    }
}
