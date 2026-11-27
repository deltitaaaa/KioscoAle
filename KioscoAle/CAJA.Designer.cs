namespace KioscoAle
{
    partial class CAJA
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
            this.lblEstado = new System.Windows.Forms.Label();
            this.lblCodigo = new System.Windows.Forms.Label();
            this.txtCodigo = new System.Windows.Forms.TextBox();
            this.btnAgregarCodigo = new System.Windows.Forms.Button();
            this.dgvVenta = new System.Windows.Forms.DataGridView();
            this.colCodigo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colProducto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCategoria = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUnidad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMedida = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPrecio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCantidad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSubtotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panelFoto = new System.Windows.Forms.Panel();
            this.lblFotoTitulo = new System.Windows.Forms.Label();
            this.picFoto = new System.Windows.Forms.PictureBox();
            this.lblFotoProducto = new System.Windows.Forms.Label();
            this.panelCantidad = new System.Windows.Forms.Panel();
            this.lblEditarCantidad = new System.Windows.Forms.Label();
            this.numCantidad = new System.Windows.Forms.NumericUpDown();
            this.btnMenos = new System.Windows.Forms.Button();
            this.btnMas = new System.Windows.Forms.Button();
            this.btnAplicarCantidad = new System.Windows.Forms.Button();
            this.lblCantidadAyuda = new System.Windows.Forms.Label();
            this.panelTotales = new System.Windows.Forms.Panel();
            this.lblResumen = new System.Windows.Forms.Label();
            this.lblTotalTitulo = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.btnQuitar = new System.Windows.Forms.Button();
            this.btnVaciar = new System.Windows.Forms.Button();
            this.btnCobrar = new System.Windows.Forms.Button();
            this.lblMensaje = new System.Windows.Forms.Label();
            this.lblTicketUrl = new System.Windows.Forms.Label();
            this.panelCabecera.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVenta)).BeginInit();
            this.panelFoto.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picFoto)).BeginInit();
            this.panelCantidad.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCantidad)).BeginInit();
            this.panelTotales.SuspendLayout();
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
            this.lblTituloCabecera.Size = new System.Drawing.Size(60, 30);
            this.lblTituloCabecera.TabIndex = 0;
            this.lblTituloCabecera.Text = "CAJA";
            //
            // lblSubtitulo
            //
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.BackColor = System.Drawing.Color.Transparent;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.lblSubtitulo.Location = new System.Drawing.Point(22, 36);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new System.Drawing.Size(310, 17);
            this.lblSubtitulo.TabIndex = 1;
            this.lblSubtitulo.Text = "Cajero de mercado · escaneo desde el teléfono";
            //
            // panelFranja
            //
            this.panelFranja.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(74)))), ((int)(((byte)(91)))));
            this.panelFranja.Location = new System.Drawing.Point(0, 68);
            this.panelFranja.Name = "panelFranja";
            this.panelFranja.Size = new System.Drawing.Size(1000, 4);
            this.panelFranja.TabIndex = 1;
            //
            // lblEstado
            //
            this.lblEstado.AutoSize = false;
            this.lblEstado.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblEstado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblEstado.Location = new System.Drawing.Point(20, 84);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(960, 26);
            this.lblEstado.TabIndex = 2;
            this.lblEstado.Text = " Esperando escaneos...";
            this.lblEstado.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblCodigo
            //
            this.lblCodigo.AutoSize = true;
            this.lblCodigo.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblCodigo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblCodigo.Location = new System.Drawing.Point(20, 119);
            this.lblCodigo.Name = "lblCodigo";
            this.lblCodigo.Size = new System.Drawing.Size(160, 17);
            this.lblCodigo.TabIndex = 3;
            this.lblCodigo.Text = "Código de barras (manual):";
            //
            // txtCodigo
            //
            this.txtCodigo.BackColor = System.Drawing.Color.White;
            this.txtCodigo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCodigo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtCodigo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.txtCodigo.Location = new System.Drawing.Point(20, 142);
            this.txtCodigo.Name = "txtCodigo";
            this.txtCodigo.Padding = new System.Windows.Forms.Padding(3);
            this.txtCodigo.Size = new System.Drawing.Size(320, 32);
            this.txtCodigo.TabIndex = 4;
            this.txtCodigo.Enter += new System.EventHandler(Tema.Campo_Enter);
            this.txtCodigo.Leave += new System.EventHandler(Tema.Campo_Leave);
            this.txtCodigo.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtCodigo_KeyDown);
            //
            // btnAgregarCodigo
            //
            this.btnAgregarCodigo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(76)))), ((int)(((byte)(143)))));
            this.btnAgregarCodigo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAgregarCodigo.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(34)))), ((int)(((byte)(78)))));
            this.btnAgregarCodigo.FlatAppearance.BorderSize = 1;
            this.btnAgregarCodigo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAgregarCodigo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnAgregarCodigo.ForeColor = System.Drawing.Color.White;
            this.btnAgregarCodigo.Location = new System.Drawing.Point(350, 142);
            this.btnAgregarCodigo.Name = "btnAgregarCodigo";
            this.btnAgregarCodigo.Size = new System.Drawing.Size(160, 32);
            this.btnAgregarCodigo.TabIndex = 5;
            this.btnAgregarCodigo.Tag = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(76)))), ((int)(((byte)(143)))));
            this.btnAgregarCodigo.Text = "Agregar código";
            this.btnAgregarCodigo.UseVisualStyleBackColor = false;
            this.btnAgregarCodigo.Click += new System.EventHandler(this.btnAgregarCodigo_Click);
            this.btnAgregarCodigo.MouseEnter += new System.EventHandler(Tema.ResaltarBoton);
            this.btnAgregarCodigo.MouseLeave += new System.EventHandler(Tema.NormalizarBoton);
            //
            // dgvVenta
            //
            this.dgvVenta.AllowUserToAddRows = false;
            this.dgvVenta.AllowUserToDeleteRows = false;
            this.dgvVenta.AutoGenerateColumns = false;
            this.dgvVenta.BackgroundColor = System.Drawing.Color.White;
            this.dgvVenta.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvVenta.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvVenta.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.dgvVenta.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(46)))), ((int)(((byte)(104)))));
            this.dgvVenta.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvVenta.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.dgvVenta.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(46)))), ((int)(((byte)(104)))));
            this.dgvVenta.ColumnHeadersDefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvVenta.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvVenta.DefaultCellStyle.BackColor = System.Drawing.Color.White;
            this.dgvVenta.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.dgvVenta.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dgvVenta.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(234)))), ((int)(((byte)(254)))));
            this.dgvVenta.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.dgvVenta.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.dgvVenta.EnableHeadersVisualStyles = false;
            this.dgvVenta.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.dgvVenta.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCodigo,
            this.colProducto,
            this.colCategoria,
            this.colUnidad,
            this.colMedida,
            this.colPrecio,
            this.colCantidad,
            this.colSubtotal});
            this.dgvVenta.Location = new System.Drawing.Point(20, 190);
            this.dgvVenta.Name = "dgvVenta";
            this.dgvVenta.ReadOnly = false;
            this.dgvVenta.RowHeadersVisible = false;
            this.dgvVenta.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvVenta.Size = new System.Drawing.Size(760, 270);
            this.dgvVenta.TabIndex = 6;
            this.dgvVenta.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvVenta_CellValueChanged);
            this.dgvVenta.CellValidating += new System.Windows.Forms.DataGridViewCellValidatingEventHandler(this.dgvVenta_CellValidating);
            this.dgvVenta.SelectionChanged += new System.EventHandler(this.dgvVenta_SelectionChanged);
            //
            // colCodigo
            //
            this.colCodigo.DataPropertyName = "CodigoBarras";
            this.colCodigo.HeaderText = "Código";
            this.colCodigo.Name = "colCodigo";
            this.colCodigo.ReadOnly = true;
            this.colCodigo.Width = 115;
            //
            // colProducto
            //
            this.colProducto.DataPropertyName = "Nombre";
            this.colProducto.HeaderText = "Producto";
            this.colProducto.Name = "colProducto";
            this.colProducto.ReadOnly = true;
            this.colProducto.Width = 165;
            //
            // colCategoria
            //
            this.colCategoria.DataPropertyName = "Categoria";
            this.colCategoria.HeaderText = "Categoría";
            this.colCategoria.Name = "colCategoria";
            this.colCategoria.ReadOnly = true;
            this.colCategoria.Width = 85;
            //
            // colUnidad
            //
            this.colUnidad.DataPropertyName = "Unidad";
            this.colUnidad.HeaderText = "Unidad";
            this.colUnidad.Name = "colUnidad";
            this.colUnidad.ReadOnly = true;
            this.colUnidad.Width = 70;
            //
            // colMedida
            //
            this.colMedida.DataPropertyName = "Medida";
            this.colMedida.HeaderText = "Peso / LTS";
            this.colMedida.Name = "colMedida";
            this.colMedida.ReadOnly = true;
            this.colMedida.Width = 70;
            //
            // colPrecio
            //
            this.colPrecio.DataPropertyName = "PrecioUnitario";
            this.colPrecio.HeaderText = "Precio";
            this.colPrecio.Name = "colPrecio";
            this.colPrecio.ReadOnly = true;
            this.colPrecio.Width = 80;
            //
            // colCantidad
            //
            this.colCantidad.DataPropertyName = "Cantidad";
            this.colCantidad.HeaderText = "Cantidad";
            this.colCantidad.Name = "colCantidad";
            this.colCantidad.Width = 70;
            //
            // colSubtotal
            //
            this.colSubtotal.DataPropertyName = "Subtotal";
            this.colSubtotal.HeaderText = "Subtotal";
            this.colSubtotal.Name = "colSubtotal";
            this.colSubtotal.ReadOnly = true;
            this.colSubtotal.Width = 90;
            //
            // panelFoto
            //
            this.panelFoto.BackColor = System.Drawing.Color.White;
            this.panelFoto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelFoto.Controls.Add(this.lblFotoTitulo);
            this.panelFoto.Controls.Add(this.picFoto);
            this.panelFoto.Controls.Add(this.lblFotoProducto);
            this.panelFoto.Location = new System.Drawing.Point(790, 190);
            this.panelFoto.Name = "panelFoto";
            this.panelFoto.Size = new System.Drawing.Size(190, 270);
            this.panelFoto.TabIndex = 7;
            //
            // lblFotoTitulo
            //
            this.lblFotoTitulo.AutoSize = true;
            this.lblFotoTitulo.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblFotoTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(46)))), ((int)(((byte)(104)))));
            this.lblFotoTitulo.Location = new System.Drawing.Point(10, 8);
            this.lblFotoTitulo.Name = "lblFotoTitulo";
            this.lblFotoTitulo.Size = new System.Drawing.Size(120, 17);
            this.lblFotoTitulo.TabIndex = 0;
            this.lblFotoTitulo.Text = "Foto del producto";
            //
            // picFoto
            //
            this.picFoto.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(250)))));
            this.picFoto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picFoto.Location = new System.Drawing.Point(10, 32);
            this.picFoto.Name = "picFoto";
            this.picFoto.Size = new System.Drawing.Size(168, 186);
            this.picFoto.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picFoto.TabIndex = 1;
            this.picFoto.TabStop = false;
            //
            // lblFotoProducto
            //
            this.lblFotoProducto.AutoSize = false;
            this.lblFotoProducto.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFotoProducto.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblFotoProducto.Location = new System.Drawing.Point(10, 224);
            this.lblFotoProducto.Name = "lblFotoProducto";
            this.lblFotoProducto.Size = new System.Drawing.Size(168, 30);
            this.lblFotoProducto.TabIndex = 2;
            this.lblFotoProducto.Text = "Sin foto cargada";
            this.lblFotoProducto.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // panelCantidad
            //
            this.panelCantidad.BackColor = System.Drawing.Color.White;
            this.panelCantidad.Controls.Add(this.lblEditarCantidad);
            this.panelCantidad.Controls.Add(this.numCantidad);
            this.panelCantidad.Controls.Add(this.btnMenos);
            this.panelCantidad.Controls.Add(this.btnMas);
            this.panelCantidad.Controls.Add(this.btnAplicarCantidad);
            this.panelCantidad.Controls.Add(this.lblCantidadAyuda);
            this.panelCantidad.Location = new System.Drawing.Point(20, 470);
            this.panelCantidad.Name = "panelCantidad";
            this.panelCantidad.Paint += new System.Windows.Forms.PaintEventHandler(Tema.PintarBorde);
            this.panelCantidad.Size = new System.Drawing.Size(960, 42);
            this.panelCantidad.TabIndex = 8;
            //
            // lblEditarCantidad
            //
            this.lblEditarCantidad.AutoSize = true;
            this.lblEditarCantidad.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblEditarCantidad.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblEditarCantidad.Location = new System.Drawing.Point(12, 11);
            this.lblEditarCantidad.Name = "lblEditarCantidad";
            this.lblEditarCantidad.Size = new System.Drawing.Size(155, 19);
            this.lblEditarCantidad.TabIndex = 0;
            this.lblEditarCantidad.Text = "Cantidad del artículo:";
            //
            // numCantidad
            //
            this.numCantidad.BackColor = System.Drawing.Color.White;
            this.numCantidad.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.numCantidad.DecimalPlaces = 0;
            this.numCantidad.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.numCantidad.Increment = new decimal(new int[] { 1, 0, 0, 0 });
            this.numCantidad.Location = new System.Drawing.Point(175, 7);
            this.numCantidad.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
            this.numCantidad.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            this.numCantidad.Name = "numCantidad";
            this.numCantidad.Size = new System.Drawing.Size(80, 26);
            this.numCantidad.TabIndex = 1;
            this.numCantidad.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            //
            // btnMenos
            //
            this.btnMenos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(76)))), ((int)(((byte)(143)))));
            this.btnMenos.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMenos.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(34)))), ((int)(((byte)(78)))));
            this.btnMenos.FlatAppearance.BorderSize = 1;
            this.btnMenos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenos.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnMenos.ForeColor = System.Drawing.Color.White;
            this.btnMenos.Location = new System.Drawing.Point(265, 6);
            this.btnMenos.Name = "btnMenos";
            this.btnMenos.Size = new System.Drawing.Size(32, 28);
            this.btnMenos.TabIndex = 2;
            this.btnMenos.Tag = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(76)))), ((int)(((byte)(143)))));
            this.btnMenos.Text = "-";
            this.btnMenos.UseVisualStyleBackColor = false;
            this.btnMenos.Click += new System.EventHandler(this.btnMenos_Click);
            this.btnMenos.MouseEnter += new System.EventHandler(Tema.ResaltarBoton);
            this.btnMenos.MouseLeave += new System.EventHandler(Tema.NormalizarBoton);
            //
            // btnMas
            //
            this.btnMas.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(76)))), ((int)(((byte)(143)))));
            this.btnMas.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMas.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(34)))), ((int)(((byte)(78)))));
            this.btnMas.FlatAppearance.BorderSize = 1;
            this.btnMas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMas.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnMas.ForeColor = System.Drawing.Color.White;
            this.btnMas.Location = new System.Drawing.Point(303, 6);
            this.btnMas.Name = "btnMas";
            this.btnMas.Size = new System.Drawing.Size(32, 28);
            this.btnMas.TabIndex = 3;
            this.btnMas.Tag = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(76)))), ((int)(((byte)(143)))));
            this.btnMas.Text = "+";
            this.btnMas.UseVisualStyleBackColor = false;
            this.btnMas.Click += new System.EventHandler(this.btnMas_Click);
            this.btnMas.MouseEnter += new System.EventHandler(Tema.ResaltarBoton);
            this.btnMas.MouseLeave += new System.EventHandler(Tema.NormalizarBoton);
            //
            // btnAplicarCantidad
            //
            this.btnAplicarCantidad.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(46)))), ((int)(((byte)(104)))));
            this.btnAplicarCantidad.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAplicarCantidad.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(29)))), ((int)(((byte)(67)))));
            this.btnAplicarCantidad.FlatAppearance.BorderSize = 1;
            this.btnAplicarCantidad.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAplicarCantidad.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnAplicarCantidad.ForeColor = System.Drawing.Color.White;
            this.btnAplicarCantidad.Location = new System.Drawing.Point(345, 6);
            this.btnAplicarCantidad.Name = "btnAplicarCantidad";
            this.btnAplicarCantidad.Size = new System.Drawing.Size(110, 28);
            this.btnAplicarCantidad.TabIndex = 4;
            this.btnAplicarCantidad.Tag = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(46)))), ((int)(((byte)(104)))));
            this.btnAplicarCantidad.Text = "Aplicar";
            this.btnAplicarCantidad.UseVisualStyleBackColor = false;
            this.btnAplicarCantidad.Click += new System.EventHandler(this.btnAplicarCantidad_Click);
            this.btnAplicarCantidad.MouseEnter += new System.EventHandler(Tema.ResaltarBoton);
            this.btnAplicarCantidad.MouseLeave += new System.EventHandler(Tema.NormalizarBoton);
            //
            // lblCantidadAyuda
            //
            this.lblCantidadAyuda.AutoSize = false;
            this.lblCantidadAyuda.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCantidadAyuda.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblCantidadAyuda.Location = new System.Drawing.Point(470, 8);
            this.lblCantidadAyuda.Name = "lblCantidadAyuda";
            this.lblCantidadAyuda.Size = new System.Drawing.Size(475, 26);
            this.lblCantidadAyuda.TabIndex = 5;
            this.lblCantidadAyuda.Text = "Seleccione un artículo de la tabla para cambiar su cantidad.";
            this.lblCantidadAyuda.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // panelTotales
            //
            this.panelTotales.BackColor = System.Drawing.Color.White;
            this.panelTotales.Controls.Add(this.lblResumen);
            this.panelTotales.Controls.Add(this.lblTotalTitulo);
            this.panelTotales.Controls.Add(this.lblTotal);
            this.panelTotales.Controls.Add(this.btnQuitar);
            this.panelTotales.Controls.Add(this.btnVaciar);
            this.panelTotales.Controls.Add(this.btnCobrar);
            this.panelTotales.Location = new System.Drawing.Point(20, 522);
            this.panelTotales.Name = "panelTotales";
            this.panelTotales.Paint += new System.Windows.Forms.PaintEventHandler(Tema.PintarBorde);
            this.panelTotales.Size = new System.Drawing.Size(960, 96);
            this.panelTotales.TabIndex = 9;
            //
            // lblResumen
            //
            this.lblResumen.BackColor = System.Drawing.Color.Transparent;
            this.lblResumen.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblResumen.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblResumen.Location = new System.Drawing.Point(18, 14);
            this.lblResumen.Name = "lblResumen";
            this.lblResumen.Size = new System.Drawing.Size(400, 26);
            this.lblResumen.TabIndex = 0;
            this.lblResumen.Text = "0 artículo(s)";
            this.lblResumen.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblTotalTitulo
            //
            this.lblTotalTitulo.AutoSize = true;
            this.lblTotalTitulo.BackColor = System.Drawing.Color.Transparent;
            this.lblTotalTitulo.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblTotalTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblTotalTitulo.Location = new System.Drawing.Point(18, 55);
            this.lblTotalTitulo.Name = "lblTotalTitulo";
            this.lblTotalTitulo.Size = new System.Drawing.Size(50, 17);
            this.lblTotalTitulo.TabIndex = 1;
            this.lblTotalTitulo.Text = "TOTAL";
            //
            // lblTotal
            //
            this.lblTotal.BackColor = System.Drawing.Color.Transparent;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(46)))), ((int)(((byte)(104)))));
            this.lblTotal.Location = new System.Drawing.Point(70, 45);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(280, 45);
            this.lblTotal.TabIndex = 2;
            this.lblTotal.Text = "$ 0,00";
            this.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // btnQuitar
            //
            this.btnQuitar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(76)))), ((int)(((byte)(143)))));
            this.btnQuitar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnQuitar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(34)))), ((int)(((byte)(78)))));
            this.btnQuitar.FlatAppearance.BorderSize = 1;
            this.btnQuitar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuitar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnQuitar.ForeColor = System.Drawing.Color.White;
            this.btnQuitar.Location = new System.Drawing.Point(400, 18);
            this.btnQuitar.Name = "btnQuitar";
            this.btnQuitar.Size = new System.Drawing.Size(140, 38);
            this.btnQuitar.TabIndex = 8;
            this.btnQuitar.Tag = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(76)))), ((int)(((byte)(143)))));
            this.btnQuitar.Text = "Quitar";
            this.btnQuitar.UseVisualStyleBackColor = false;
            this.btnQuitar.Click += new System.EventHandler(this.btnQuitar_Click);
            this.btnQuitar.MouseEnter += new System.EventHandler(Tema.ResaltarBoton);
            this.btnQuitar.MouseLeave += new System.EventHandler(Tema.NormalizarBoton);
            //
            // btnVaciar
            //
            this.btnVaciar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.btnVaciar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnVaciar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.btnVaciar.FlatAppearance.BorderSize = 1;
            this.btnVaciar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVaciar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnVaciar.ForeColor = System.Drawing.Color.White;
            this.btnVaciar.Location = new System.Drawing.Point(550, 18);
            this.btnVaciar.Name = "btnVaciar";
            this.btnVaciar.Size = new System.Drawing.Size(140, 38);
            this.btnVaciar.TabIndex = 9;
            this.btnVaciar.Tag = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.btnVaciar.Text = "Vaciar";
            this.btnVaciar.UseVisualStyleBackColor = false;
            this.btnVaciar.Click += new System.EventHandler(this.btnVaciar_Click);
            this.btnVaciar.MouseEnter += new System.EventHandler(Tema.ResaltarBoton);
            this.btnVaciar.MouseLeave += new System.EventHandler(Tema.NormalizarBoton);
            //
            // btnCobrar
            //
            this.btnCobrar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(74)))), ((int)(((byte)(91)))));
            this.btnCobrar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCobrar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(58)))), ((int)(((byte)(72)))));
            this.btnCobrar.FlatAppearance.BorderSize = 1;
            this.btnCobrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCobrar.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.btnCobrar.ForeColor = System.Drawing.Color.White;
            this.btnCobrar.Location = new System.Drawing.Point(710, 12);
            this.btnCobrar.Name = "btnCobrar";
            this.btnCobrar.Size = new System.Drawing.Size(235, 58);
            this.btnCobrar.TabIndex = 10;
            this.btnCobrar.Tag = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(74)))), ((int)(((byte)(91)))));
            this.btnCobrar.Text = "COBRAR";
            this.btnCobrar.UseVisualStyleBackColor = false;
            this.btnCobrar.Click += new System.EventHandler(this.btnCobrar_Click);
            this.btnCobrar.MouseEnter += new System.EventHandler(Tema.ResaltarBoton);
            this.btnCobrar.MouseLeave += new System.EventHandler(Tema.NormalizarBoton);
            //
            // lblMensaje
            //
            this.lblMensaje.AutoSize = false;
            this.lblMensaje.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblMensaje.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblMensaje.Location = new System.Drawing.Point(20, 624);
            this.lblMensaje.Name = "lblMensaje";
            this.lblMensaje.Size = new System.Drawing.Size(960, 24);
            this.lblMensaje.TabIndex = 12;
            this.lblMensaje.Text = "";
            this.lblMensaje.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblTicketUrl
            //
            this.lblTicketUrl.AutoSize = false;
            this.lblTicketUrl.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblTicketUrl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblTicketUrl.Location = new System.Drawing.Point(20, 650);
            this.lblTicketUrl.Name = "lblTicketUrl";
            this.lblTicketUrl.Size = new System.Drawing.Size(960, 20);
            this.lblTicketUrl.TabIndex = 13;
            this.lblTicketUrl.Text = "";
            this.lblTicketUrl.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // CAJA
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1000, 676);
            this.Controls.Add(this.panelFranja);
            this.Controls.Add(this.panelCabecera);
            this.Controls.Add(this.lblEstado);
            this.Controls.Add(this.lblCodigo);
            this.Controls.Add(this.txtCodigo);
            this.Controls.Add(this.btnAgregarCodigo);
            this.Controls.Add(this.dgvVenta);
            this.Controls.Add(this.panelFoto);
            this.Controls.Add(this.panelCantidad);
            this.Controls.Add(this.panelTotales);
            this.Controls.Add(this.lblMensaje);
            this.Controls.Add(this.lblTicketUrl);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.MaximizeBox = false;
            this.Name = "CAJA";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "CAJA - Cajero";
            this.Load += new System.EventHandler(this.CAJA_Load);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.CAJA_FormClosed);
            this.panelCabecera.ResumeLayout(false);
            this.panelCabecera.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVenta)).EndInit();
            this.panelFoto.ResumeLayout(false);
            this.panelFoto.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picFoto)).EndInit();
            this.panelCantidad.ResumeLayout(false);
            this.panelCantidad.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCantidad)).EndInit();
            this.panelTotales.ResumeLayout(false);
            this.panelTotales.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panelCabecera;
        private System.Windows.Forms.Label lblTituloCabecera;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Panel panelFranja;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.Label lblCodigo;
        private System.Windows.Forms.TextBox txtCodigo;
        private System.Windows.Forms.Button btnAgregarCodigo;
        private System.Windows.Forms.DataGridView dgvVenta;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCodigo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProducto;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCategoria;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUnidad;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMedida;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPrecio;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCantidad;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSubtotal;
        private System.Windows.Forms.Panel panelFoto;
        private System.Windows.Forms.Label lblFotoTitulo;
        private System.Windows.Forms.PictureBox picFoto;
        private System.Windows.Forms.Label lblFotoProducto;
        private System.Windows.Forms.Panel panelCantidad;
        private System.Windows.Forms.Label lblEditarCantidad;
        private System.Windows.Forms.NumericUpDown numCantidad;
        private System.Windows.Forms.Button btnMenos;
        private System.Windows.Forms.Button btnMas;
        private System.Windows.Forms.Button btnAplicarCantidad;
        private System.Windows.Forms.Label lblCantidadAyuda;
        private System.Windows.Forms.Panel panelTotales;
        private System.Windows.Forms.Label lblResumen;
        private System.Windows.Forms.Label lblTotalTitulo;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Button btnQuitar;
        private System.Windows.Forms.Button btnVaciar;
        private System.Windows.Forms.Button btnCobrar;
        private System.Windows.Forms.Label lblMensaje;
        private System.Windows.Forms.Label lblTicketUrl;
    }
}
