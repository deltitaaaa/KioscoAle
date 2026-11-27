namespace KioscoAle
{
    partial class Empleado
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.panelCabecera = new System.Windows.Forms.Panel();
            this.lblTituloCabecera = new System.Windows.Forms.Label();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.panelFranja = new System.Windows.Forms.Panel();
            this.lblAviso = new System.Windows.Forms.Label();
            this.panelAlta = new System.Windows.Forms.Panel();
            this.lblAltaTitulo = new System.Windows.Forms.Label();
            this.lblNombreEmpleado = new System.Windows.Forms.Label();
            this.txtNombreEmpleado = new System.Windows.Forms.TextBox();
            this.lblDniEmpleado = new System.Windows.Forms.Label();
            this.txtDniEmpleado = new System.Windows.Forms.TextBox();
            this.btnGuardarEmpleado = new System.Windows.Forms.Button();
            this.btnActivarEmpleado = new System.Windows.Forms.Button();
            this.dgvEmpleados = new System.Windows.Forms.DataGridView();
            this.colNombre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDNI = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEstado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVentas = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colArticulos = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUnidades = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colComision = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUltima = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPromedio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnActualizar = new System.Windows.Forms.Button();
            this.lblMensaje = new System.Windows.Forms.Label();
            this.panelPropio = new System.Windows.Forms.Panel();
            this.lblPropioTitulo = new System.Windows.Forms.Label();
            this.lblPropioNombre = new System.Windows.Forms.Label();
            this.lblPropioDNI = new System.Windows.Forms.Label();
            this.lblPropioDetalle = new System.Windows.Forms.Label();
            this.btnCerrarSesion = new System.Windows.Forms.Button();
            this.panelAlta.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmpleados)).BeginInit();
            this.panelPropio.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelCabecera
            // 
            this.panelCabecera.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(46)))), ((int)(((byte)(104)))));
            this.panelCabecera.Controls.Add(this.lblTituloCabecera);
            this.panelCabecera.Controls.Add(this.lblSubtitulo);
            this.panelCabecera.Location = new System.Drawing.Point(0, 0);
            this.panelCabecera.Name = "panelCabecera";
            this.panelCabecera.Size = new System.Drawing.Size(1000, 68);
            this.panelCabecera.TabIndex = 0;
            // 
            // lblTituloCabecera
            // 
            this.lblTituloCabecera.AutoSize = true;
            this.lblTituloCabecera.BackColor = System.Drawing.Color.Transparent;
            this.lblTituloCabecera.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTituloCabecera.ForeColor = System.Drawing.Color.White;
            this.lblTituloCabecera.Location = new System.Drawing.Point(20, 8);
            this.lblTituloCabecera.Name = "lblTituloCabecera";
            this.lblTituloCabecera.Size = new System.Drawing.Size(115, 30);
            this.lblTituloCabecera.TabIndex = 0;
            this.lblTituloCabecera.Text = "EMPLEADOS";
            // 
            // lblSubtitulo
            // 
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.BackColor = System.Drawing.Color.Transparent;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.lblSubtitulo.Location = new System.Drawing.Point(22, 36);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new System.Drawing.Size(260, 17);
            this.lblSubtitulo.TabIndex = 1;
            this.lblSubtitulo.Text = "Alta de personal e informe de ventas";
            // 
            // panelFranja
            // 
            this.panelFranja.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(74)))), ((int)(((byte)(91)))));
            this.panelFranja.Location = new System.Drawing.Point(0, 68);
            this.panelFranja.Name = "panelFranja";
            this.panelFranja.Size = new System.Drawing.Size(1000, 4);
            this.panelFranja.TabIndex = 1;
            // 
            // lblAviso
            // 
            this.lblAviso.Location = new System.Drawing.Point(20, 84);
            this.lblAviso.Name = "lblAviso";
            this.lblAviso.Size = new System.Drawing.Size(960, 26);
            this.lblAviso.Text = "";
            this.lblAviso.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelAlta
            // 
            this.panelAlta.Controls.Add(this.lblAltaTitulo);
            this.panelAlta.Controls.Add(this.lblNombreEmpleado);
            this.panelAlta.Controls.Add(this.txtNombreEmpleado);
            this.panelAlta.Controls.Add(this.lblDniEmpleado);
            this.panelAlta.Controls.Add(this.txtDniEmpleado);
            this.panelAlta.Controls.Add(this.btnGuardarEmpleado);
            this.panelAlta.Controls.Add(this.btnActivarEmpleado);
            this.panelAlta.Location = new System.Drawing.Point(20, 120);
            this.panelAlta.Name = "panelAlta";
            this.panelAlta.Size = new System.Drawing.Size(960, 110);
            // 
            // lblAltaTitulo
            // 
            this.lblAltaTitulo.AutoSize = true;
            this.lblAltaTitulo.Location = new System.Drawing.Point(18, 12);
            this.lblAltaTitulo.Name = "lblAltaTitulo";
            this.lblAltaTitulo.Size = new System.Drawing.Size(110, 18);
            this.lblAltaTitulo.Text = "Nuevo empleado";
            // 
            // lblNombreEmpleado
            // 
            this.lblNombreEmpleado.AutoSize = true;
            this.lblNombreEmpleado.Location = new System.Drawing.Point(18, 50);
            this.lblNombreEmpleado.Name = "lblNombreEmpleado";
            this.lblNombreEmpleado.Size = new System.Drawing.Size(56, 18);
            this.lblNombreEmpleado.Text = "Nombre:";
            // 
            // txtNombreEmpleado
            // 
            this.txtNombreEmpleado.Location = new System.Drawing.Point(80, 44);
            this.txtNombreEmpleado.Name = "txtNombreEmpleado";
            this.txtNombreEmpleado.Size = new System.Drawing.Size(260, 32);
            this.txtNombreEmpleado.TabIndex = 1;
            // 
            // lblDniEmpleado
            // 
            this.lblDniEmpleado.AutoSize = true;
            this.lblDniEmpleado.Location = new System.Drawing.Point(360, 50);
            this.lblDniEmpleado.Name = "lblDniEmpleado";
            this.lblDniEmpleado.Size = new System.Drawing.Size(34, 18);
            this.lblDniEmpleado.Text = "DNI:";
            // 
            // txtDniEmpleado
            // 
            this.txtDniEmpleado.Location = new System.Drawing.Point(400, 44);
            this.txtDniEmpleado.Name = "txtDniEmpleado";
            this.txtDniEmpleado.Size = new System.Drawing.Size(200, 32);
            this.txtDniEmpleado.TabIndex = 2;
            // 
            // btnGuardarEmpleado
            // 
            this.btnGuardarEmpleado.Location = new System.Drawing.Point(625, 42);
            this.btnGuardarEmpleado.Name = "btnGuardarEmpleado";
            this.btnGuardarEmpleado.Size = new System.Drawing.Size(160, 38);
            this.btnGuardarEmpleado.TabIndex = 3;
            this.btnGuardarEmpleado.Text = "Agregar empleado";
            this.btnGuardarEmpleado.UseVisualStyleBackColor = true;
            this.btnGuardarEmpleado.Click += new System.EventHandler(this.btnGuardarEmpleado_Click);
            // 
            // btnActivarEmpleado
            // 
            this.btnActivarEmpleado.Location = new System.Drawing.Point(795, 42);
            this.btnActivarEmpleado.Name = "btnActivarEmpleado";
            this.btnActivarEmpleado.Size = new System.Drawing.Size(145, 38);
            this.btnActivarEmpleado.TabIndex = 4;
            this.btnActivarEmpleado.Text = "Activar / bajar";
            this.btnActivarEmpleado.UseVisualStyleBackColor = true;
            this.btnActivarEmpleado.Click += new System.EventHandler(this.btnActivarEmpleado_Click);
            // 
            // dgvEmpleados
            // 
            this.dgvEmpleados.AllowUserToAddRows = false;
            this.dgvEmpleados.AllowUserToDeleteRows = false;
            this.dgvEmpleados.AutoGenerateColumns = false;
            this.dgvEmpleados.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvEmpleados.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colNombre, this.colDNI, this.colEstado, this.colVentas, this.colArticulos,
            this.colUnidades, this.colTotal, this.colComision, this.colUltima, this.colPromedio});
            this.dgvEmpleados.Location = new System.Drawing.Point(20, 244);
            this.dgvEmpleados.Name = "dgvEmpleados";
            this.dgvEmpleados.ReadOnly = true;
            this.dgvEmpleados.RowHeadersVisible = false;
            this.dgvEmpleados.Size = new System.Drawing.Size(960, 270);
            this.dgvEmpleados.TabIndex = 5;
            // 
            // colNombre
            // 
            this.colNombre.DataPropertyName = "Nombre";
            this.colNombre.HeaderText = "Empleado";
            this.colNombre.Name = "colNombre";
            this.colNombre.Width = 150;
            // 
            // colDNI
            // 
            this.colDNI.DataPropertyName = "DNI";
            this.colDNI.HeaderText = "DNI";
            this.colDNI.Name = "colDNI";
            this.colDNI.Width = 110;
            // 
            // colEstado
            // 
            this.colEstado.DataPropertyName = "Estado";
            this.colEstado.HeaderText = "Estado";
            this.colEstado.Name = "colEstado";
            this.colEstado.Width = 85;
            // 
            // colVentas
            // 
            this.colVentas.DataPropertyName = "Ventas";
            this.colVentas.HeaderText = "Ventas";
            this.colVentas.Name = "colVentas";
            this.colVentas.Width = 75;
            // 
            // colArticulos
            // 
            this.colArticulos.DataPropertyName = "Articulos";
            this.colArticulos.HeaderText = "Artículos";
            this.colArticulos.Name = "colArticulos";
            this.colArticulos.Width = 85;
            // 
            // colUnidades
            // 
            this.colUnidades.DataPropertyName = "Unidades";
            this.colUnidades.HeaderText = "Unidades";
            this.colUnidades.Name = "colUnidades";
            this.colUnidades.Width = 85;
            // 
            // colTotal
            // 
            this.colTotal.DataPropertyName = "TotalVendido";
            this.colTotal.HeaderText = "Total vendido";
            this.colTotal.Name = "colTotal";
            this.colTotal.Width = 130;
            // 
            // colComision
            // 
            this.colComision.DataPropertyName = "Comision";
            this.colComision.HeaderText = "Comisión";
            this.colComision.Name = "colComision";
            this.colComision.Width = 110;
            // 
            // colUltima
            // 
            this.colUltima.DataPropertyName = "UltimaVenta";
            this.colUltima.HeaderText = "Última venta";
            this.colUltima.Name = "colUltima";
            this.colUltima.Width = 120;
            // 
            // colPromedio
            // 
            this.colPromedio.DataPropertyName = "Promedio";
            this.colPromedio.HeaderText = "Ticket prom.";
            this.colPromedio.Name = "colPromedio";
            this.colPromedio.Width = 110;
            // 
            // btnActualizar
            // 
            this.btnActualizar.Location = new System.Drawing.Point(20, 526);
            this.btnActualizar.Name = "btnActualizar";
            this.btnActualizar.Size = new System.Drawing.Size(150, 38);
            this.btnActualizar.TabIndex = 6;
            this.btnActualizar.Text = "Actualizar";
            this.btnActualizar.UseVisualStyleBackColor = true;
            this.btnActualizar.Click += new System.EventHandler(this.btnActualizar_Click);
            // 
            // lblMensaje
            // 
            this.lblMensaje.Location = new System.Drawing.Point(350, 528);
            this.lblMensaje.Name = "lblMensaje";
            this.lblMensaje.Size = new System.Drawing.Size(630, 34);
            this.lblMensaje.Text = "";
            this.lblMensaje.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelPropio
            // 
            this.panelPropio.Controls.Add(this.lblPropioTitulo);
            this.panelPropio.Controls.Add(this.lblPropioNombre);
            this.panelPropio.Controls.Add(this.lblPropioDNI);
            this.panelPropio.Controls.Add(this.lblPropioDetalle);
            this.panelPropio.Controls.Add(this.btnCerrarSesion);
            this.panelPropio.Location = new System.Drawing.Point(20, 120);
            this.panelPropio.Name = "panelPropio";
            this.panelPropio.Size = new System.Drawing.Size(960, 200);
            this.panelPropio.Visible = false;
            // 
            // lblPropioTitulo
            // 
            this.lblPropioTitulo.AutoSize = true;
            this.lblPropioTitulo.Location = new System.Drawing.Point(30, 24);
            this.lblPropioTitulo.Name = "lblPropioTitulo";
            this.lblPropioTitulo.Size = new System.Drawing.Size(180, 22);
            this.lblPropioTitulo.Text = "Mis datos";
            // 
            // lblPropioNombre
            // 
            this.lblPropioNombre.Location = new System.Drawing.Point(30, 70);
            this.lblPropioNombre.Name = "lblPropioNombre";
            this.lblPropioNombre.Size = new System.Drawing.Size(500, 28);
            this.lblPropioNombre.Text = "";
            // 
            // lblPropioDNI
            // 
            this.lblPropioDNI.Location = new System.Drawing.Point(30, 104);
            this.lblPropioDNI.Name = "lblPropioDNI";
            this.lblPropioDNI.Size = new System.Drawing.Size(500, 28);
            this.lblPropioDNI.Text = "";
            // 
            // lblPropioDetalle
            // 
            this.lblPropioDetalle.Location = new System.Drawing.Point(30, 138);
            this.lblPropioDetalle.Name = "lblPropioDetalle";
            this.lblPropioDetalle.Size = new System.Drawing.Size(600, 28);
            this.lblPropioDetalle.Text = "";
            // 
            // btnCerrarSesion
            // 
            this.btnCerrarSesion.Location = new System.Drawing.Point(760, 70);
            this.btnCerrarSesion.Name = "btnCerrarSesion";
            this.btnCerrarSesion.Size = new System.Drawing.Size(170, 44);
            this.btnCerrarSesion.TabIndex = 8;
            this.btnCerrarSesion.Text = "Cerrar sesión";
            this.btnCerrarSesion.UseVisualStyleBackColor = true;
            this.btnCerrarSesion.Click += new System.EventHandler(this.btnCerrarSesion_Click);
            // 
            // Empleado
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1000, 590);
            this.Controls.Add(this.panelFranja);
            this.Controls.Add(this.panelCabecera);
            this.Controls.Add(this.lblAviso);
            this.Controls.Add(this.panelAlta);
            this.Controls.Add(this.dgvEmpleados);
            this.Controls.Add(this.btnActualizar);
            this.Controls.Add(this.lblMensaje);
            this.Controls.Add(this.panelPropio);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.MaximizeBox = false;
            this.Name = "Empleado";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "EMPLEADO - Personal e informes";
            this.Load += new System.EventHandler(this.Empleado_Load);
            this.panelAlta.ResumeLayout(false);
            this.panelAlta.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmpleados)).EndInit();
            this.panelPropio.ResumeLayout(false);
            this.panelPropio.PerformLayout();
            this.ResumeLayout(false);

            // Todos los colores, fuentes y estilos son propiedades asignadas
            // directamente a los objetos del diseñador, no efectos de código.
            this.lblAviso.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblAviso.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));

            this.panelAlta.BackColor = System.Drawing.Color.White;
            this.panelAlta.Paint += new System.Windows.Forms.PaintEventHandler(Tema.PintarBorde);
            this.panelPropio.BackColor = System.Drawing.Color.White;
            this.panelPropio.Paint += new System.Windows.Forms.PaintEventHandler(Tema.PintarBorde);

            this.lblAltaTitulo.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblAltaTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(46)))), ((int)(((byte)(104)))));
            this.lblNombreEmpleado.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblDniEmpleado.Font = new System.Drawing.Font("Segoe UI", 9.75F);

            this.txtNombreEmpleado.BackColor = System.Drawing.Color.White;
            this.txtNombreEmpleado.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNombreEmpleado.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtNombreEmpleado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.txtNombreEmpleado.Padding = new System.Windows.Forms.Padding(3);
            this.txtNombreEmpleado.Enter += new System.EventHandler(Tema.Campo_Enter);
            this.txtNombreEmpleado.Leave += new System.EventHandler(Tema.Campo_Leave);
            this.txtDniEmpleado.BackColor = System.Drawing.Color.White;
            this.txtDniEmpleado.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDniEmpleado.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtDniEmpleado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.txtDniEmpleado.Padding = new System.Windows.Forms.Padding(3);
            this.txtDniEmpleado.Enter += new System.EventHandler(Tema.Campo_Enter);
            this.txtDniEmpleado.Leave += new System.EventHandler(Tema.Campo_Leave);

            this.btnGuardarEmpleado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(74)))), ((int)(((byte)(91)))));
            this.btnGuardarEmpleado.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGuardarEmpleado.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(58)))), ((int)(((byte)(72)))));
            this.btnGuardarEmpleado.FlatAppearance.BorderSize = 1;
            this.btnGuardarEmpleado.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardarEmpleado.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnGuardarEmpleado.ForeColor = System.Drawing.Color.White;
            this.btnGuardarEmpleado.Tag = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(74)))), ((int)(((byte)(91)))));
            this.btnGuardarEmpleado.UseVisualStyleBackColor = false;
            this.btnCerrarSesion.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(74)))), ((int)(((byte)(91)))));
            this.btnCerrarSesion.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCerrarSesion.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(58)))), ((int)(((byte)(72)))));
            this.btnCerrarSesion.FlatAppearance.BorderSize = 1;
            this.btnCerrarSesion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCerrarSesion.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCerrarSesion.ForeColor = System.Drawing.Color.White;
            this.btnCerrarSesion.Tag = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(74)))), ((int)(((byte)(91)))));
            this.btnCerrarSesion.UseVisualStyleBackColor = false;

            this.btnActivarEmpleado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(76)))), ((int)(((byte)(143)))));
            this.btnActivarEmpleado.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnActivarEmpleado.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(34)))), ((int)(((byte)(78)))));
            this.btnActivarEmpleado.FlatAppearance.BorderSize = 1;
            this.btnActivarEmpleado.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnActivarEmpleado.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnActivarEmpleado.ForeColor = System.Drawing.Color.White;
            this.btnActivarEmpleado.Tag = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(76)))), ((int)(((byte)(143)))));
            this.btnActivarEmpleado.UseVisualStyleBackColor = false;
            this.btnActualizar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(76)))), ((int)(((byte)(143)))));
            this.btnActualizar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnActualizar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(34)))), ((int)(((byte)(78)))));
            this.btnActualizar.FlatAppearance.BorderSize = 1;
            this.btnActualizar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnActualizar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnActualizar.ForeColor = System.Drawing.Color.White;
            this.btnActualizar.Tag = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(76)))), ((int)(((byte)(143)))));
            this.btnActualizar.UseVisualStyleBackColor = false;

            this.dgvEmpleados.BackgroundColor = System.Drawing.Color.White;
            this.dgvEmpleados.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvEmpleados.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvEmpleados.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.dgvEmpleados.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(46)))), ((int)(((byte)(104)))));
            this.dgvEmpleados.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvEmpleados.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.dgvEmpleados.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(46)))), ((int)(((byte)(104)))));
            this.dgvEmpleados.ColumnHeadersDefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvEmpleados.DefaultCellStyle.BackColor = System.Drawing.Color.White;
            this.dgvEmpleados.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.dgvEmpleados.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dgvEmpleados.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(234)))), ((int)(((byte)(254)))));
            this.dgvEmpleados.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.dgvEmpleados.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.dgvEmpleados.EnableHeadersVisualStyles = false;
            this.dgvEmpleados.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));

            this.lblMensaje.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblMensaje.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblPropioTitulo.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblPropioTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(46)))), ((int)(((byte)(104)))));
            this.lblPropioNombre.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblPropioNombre.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(46)))), ((int)(((byte)(104)))));
            this.lblPropioDNI.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblPropioDetalle.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblPropioDetalle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));

            this.btnGuardarEmpleado.MouseEnter += new System.EventHandler(Tema.ResaltarBoton);
            this.btnGuardarEmpleado.MouseLeave += new System.EventHandler(Tema.NormalizarBoton);
            this.btnActivarEmpleado.MouseEnter += new System.EventHandler(Tema.ResaltarBoton);
            this.btnActivarEmpleado.MouseLeave += new System.EventHandler(Tema.NormalizarBoton);
            this.btnActualizar.MouseEnter += new System.EventHandler(Tema.ResaltarBoton);
            this.btnActualizar.MouseLeave += new System.EventHandler(Tema.NormalizarBoton);
            this.btnCerrarSesion.MouseEnter += new System.EventHandler(Tema.ResaltarBoton);
            this.btnCerrarSesion.MouseLeave += new System.EventHandler(Tema.NormalizarBoton);
        }

        #endregion

        private System.Windows.Forms.Panel panelCabecera;
        private System.Windows.Forms.Label lblTituloCabecera;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Panel panelFranja;
        private System.Windows.Forms.Label lblAviso;
        private System.Windows.Forms.Panel panelAlta;
        private System.Windows.Forms.Label lblAltaTitulo;
        private System.Windows.Forms.Label lblNombreEmpleado;
        private System.Windows.Forms.TextBox txtNombreEmpleado;
        private System.Windows.Forms.Label lblDniEmpleado;
        private System.Windows.Forms.TextBox txtDniEmpleado;
        private System.Windows.Forms.Button btnGuardarEmpleado;
        private System.Windows.Forms.Button btnActivarEmpleado;
        private System.Windows.Forms.DataGridView dgvEmpleados;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNombre;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDNI;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEstado;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVentas;
        private System.Windows.Forms.DataGridViewTextBoxColumn colArticulos;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUnidades;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn colComision;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUltima;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPromedio;
        private System.Windows.Forms.Button btnActualizar;
        private System.Windows.Forms.Label lblMensaje;
        private System.Windows.Forms.Panel panelPropio;
        private System.Windows.Forms.Label lblPropioTitulo;
        private System.Windows.Forms.Label lblPropioNombre;
        private System.Windows.Forms.Label lblPropioDNI;
        private System.Windows.Forms.Label lblPropioDetalle;
        private System.Windows.Forms.Button btnCerrarSesion;
    }
}
