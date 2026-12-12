namespace AVManager.Desktop.Devolucion
{
    partial class FrmDevolucion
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
            btnGuardar = new Button();
            btnCancelar = new Button();
            dgvLineas = new DataGridView();
            btnQuitarLinea = new Button();
            btnTodoCorrecto = new Button();
            btnAgregarLinea = new Button();
            tbxDetalle = new TextBox();
            lblDetalle = new Label();
            nudCantidad = new NumericUpDown();
            lblCantidad = new Label();
            cbxEstado = new ComboBox();
            lblEstado = new Label();
            lblDetalleEquipo = new Label();
            cbxEquipo = new ComboBox();
            lblEquipo = new Label();
            tbxObservacion = new TextBox();
            lblObservacion = new Label();
            cbxMetodo = new ComboBox();
            lblMetodo = new Label();
            dtpFecha = new DateTimePicker();
            lblFecha = new Label();
            lblTitulo = new Label();
            nudCargo = new NumericUpDown();
            lblCargo = new Label();
            lblContratacion = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvLineas).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudCargo).BeginInit();
            SuspendLayout();
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(499, 709);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(110, 35);
            btnGuardar.TabIndex = 21;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(29, 709);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(110, 35);
            btnCancelar.TabIndex = 22;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            // 
            // dgvLineas
            // 
            dgvLineas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLineas.Location = new Point(29, 451);
            dgvLineas.Name = "dgvLineas";
            dgvLineas.Size = new Size(580, 230);
            dgvLineas.TabIndex = 43;
            // 
            // btnQuitarLinea
            // 
            btnQuitarLinea.Location = new Point(369, 411);
            btnQuitarLinea.Name = "btnQuitarLinea";
            btnQuitarLinea.Size = new Size(150, 30);
            btnQuitarLinea.TabIndex = 19;
            btnQuitarLinea.Text = "Quitar linea";
            btnQuitarLinea.UseVisualStyleBackColor = true;
            // 
            // btnTodoCorrecto
            // 
            btnTodoCorrecto.Location = new Point(189, 411);
            btnTodoCorrecto.Name = "btnTodoCorrecto";
            btnTodoCorrecto.Size = new Size(170, 30);
            btnTodoCorrecto.TabIndex = 20;
            btnTodoCorrecto.Text = "Todo correcto";
            btnTodoCorrecto.UseVisualStyleBackColor = true;
            // 
            // btnAgregarLinea
            // 
            btnAgregarLinea.Location = new Point(29, 411);
            btnAgregarLinea.Name = "btnAgregarLinea";
            btnAgregarLinea.Size = new Size(150, 30);
            btnAgregarLinea.TabIndex = 18;
            btnAgregarLinea.Text = "Agregar linea";
            btnAgregarLinea.UseVisualStyleBackColor = true;
            // 
            // tbxDetalle
            // 
            tbxDetalle.Location = new Point(369, 377);
            tbxDetalle.MaxLength = 250;
            tbxDetalle.Name = "tbxDetalle";
            tbxDetalle.Size = new Size(240, 23);
            tbxDetalle.TabIndex = 17;
            // 
            // lblDetalle
            // 
            lblDetalle.AutoSize = true;
            lblDetalle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblDetalle.ForeColor = Color.AliceBlue;
            lblDetalle.Location = new Point(369, 353);
            lblDetalle.Name = "lblDetalle";
            lblDetalle.Size = new Size(58, 20);
            lblDetalle.TabIndex = 16;
            lblDetalle.Text = "Detalle";
            // 
            // nudCantidad
            // 
            nudCantidad.Location = new Point(229, 377);
            nudCantidad.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudCantidad.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudCantidad.Name = "nudCantidad";
            nudCantidad.Size = new Size(120, 23);
            nudCantidad.TabIndex = 15;
            nudCantidad.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblCantidad.ForeColor = Color.AliceBlue;
            lblCantidad.Location = new Point(229, 353);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(71, 20);
            lblCantidad.TabIndex = 14;
            lblCantidad.Text = "Cantidad";
            // 
            // cbxEstado
            // 
            cbxEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxEstado.FormattingEnabled = true;
            cbxEstado.Location = new Point(29, 377);
            cbxEstado.Name = "cbxEstado";
            cbxEstado.Size = new Size(180, 23);
            cbxEstado.TabIndex = 13;
            cbxEstado.SelectedIndexChanged += cbxEstado_SelectedIndexChanged;
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblEstado.ForeColor = Color.AliceBlue;
            lblEstado.Location = new Point(29, 353);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(56, 20);
            lblEstado.TabIndex = 12;
            lblEstado.Text = "Estado";
            // 
            // lblDetalleEquipo
            // 
            lblDetalleEquipo.AutoSize = true;
            lblDetalleEquipo.ForeColor = Color.AliceBlue;
            lblDetalleEquipo.Location = new Point(29, 323);
            lblDetalleEquipo.Name = "lblDetalleEquipo";
            lblDetalleEquipo.Size = new Size(0, 15);
            lblDetalleEquipo.TabIndex = 33;
            // 
            // cbxEquipo
            // 
            cbxEquipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxEquipo.FormattingEnabled = true;
            cbxEquipo.Location = new Point(29, 259);
            cbxEquipo.Name = "cbxEquipo";
            cbxEquipo.Size = new Size(580, 23);
            cbxEquipo.TabIndex = 9;
            // 
            // lblEquipo
            // 
            lblEquipo.AutoSize = true;
            lblEquipo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblEquipo.ForeColor = Color.AliceBlue;
            lblEquipo.Location = new Point(29, 235);
            lblEquipo.Name = "lblEquipo";
            lblEquipo.Size = new Size(57, 20);
            lblEquipo.TabIndex = 8;
            lblEquipo.Text = "Equipo";
            // 
            // tbxObservacion
            // 
            tbxObservacion.Location = new Point(29, 191);
            tbxObservacion.MaxLength = 250;
            tbxObservacion.Name = "tbxObservacion";
            tbxObservacion.Size = new Size(580, 23);
            tbxObservacion.TabIndex = 7;
            // 
            // lblObservacion
            // 
            lblObservacion.AutoSize = true;
            lblObservacion.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblObservacion.ForeColor = Color.AliceBlue;
            lblObservacion.Location = new Point(29, 167);
            lblObservacion.Name = "lblObservacion";
            lblObservacion.Size = new Size(96, 20);
            lblObservacion.TabIndex = 6;
            lblObservacion.Text = "Observacion";
            // 
            // cbxMetodo
            // 
            cbxMetodo.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxMetodo.FormattingEnabled = true;
            cbxMetodo.Location = new Point(229, 131);
            cbxMetodo.Name = "cbxMetodo";
            cbxMetodo.Size = new Size(180, 23);
            cbxMetodo.TabIndex = 5;
            // 
            // lblMetodo
            // 
            lblMetodo.AutoSize = true;
            lblMetodo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblMetodo.ForeColor = Color.AliceBlue;
            lblMetodo.Location = new Point(229, 107);
            lblMetodo.Name = "lblMetodo";
            lblMetodo.Size = new Size(64, 20);
            lblMetodo.TabIndex = 4;
            lblMetodo.Text = "Metodo";
            // 
            // dtpFecha
            // 
            dtpFecha.Format = DateTimePickerFormat.Short;
            dtpFecha.Location = new Point(29, 131);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(180, 23);
            dtpFecha.TabIndex = 3;
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblFecha.ForeColor = Color.AliceBlue;
            lblFecha.Location = new Point(29, 107);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(49, 20);
            lblFecha.TabIndex = 2;
            lblFecha.Text = "Fecha";
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.AliceBlue;
            lblTitulo.Location = new Point(29, 27);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(254, 32);
            lblTitulo.TabIndex = 1;
            lblTitulo.Text = "Registrar Devolucion";
            // 
            // nudCargo
            // 
            nudCargo.DecimalPlaces = 2;
            nudCargo.Location = new Point(29, 315);
            nudCargo.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudCargo.Name = "nudCargo";
            nudCargo.Size = new Size(580, 23);
            nudCargo.TabIndex = 11;
            nudCargo.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblCargo
            // 
            lblCargo.AutoSize = true;
            lblCargo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblCargo.ForeColor = Color.AliceBlue;
            lblCargo.Location = new Point(29, 292);
            lblCargo.Name = "lblCargo";
            lblCargo.Size = new Size(50, 20);
            lblCargo.TabIndex = 10;
            lblCargo.Text = "Cargo";
            // 
            // lblContratacion
            // 
            lblContratacion.AutoSize = true;
            lblContratacion.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblContratacion.ForeColor = Color.AliceBlue;
            lblContratacion.Location = new Point(38, 68);
            lblContratacion.Name = "lblContratacion";
            lblContratacion.Size = new Size(122, 21);
            lblContratacion.TabIndex = 44;
            lblContratacion.Text = "Contratacion #";
            // 
            // FrmDevolucion
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkSlateGray;
            ClientSize = new Size(645, 796);
            Controls.Add(lblContratacion);
            Controls.Add(nudCargo);
            Controls.Add(lblCargo);
            Controls.Add(btnGuardar);
            Controls.Add(btnCancelar);
            Controls.Add(dgvLineas);
            Controls.Add(btnQuitarLinea);
            Controls.Add(btnTodoCorrecto);
            Controls.Add(btnAgregarLinea);
            Controls.Add(tbxDetalle);
            Controls.Add(lblDetalle);
            Controls.Add(nudCantidad);
            Controls.Add(lblCantidad);
            Controls.Add(cbxEstado);
            Controls.Add(lblEstado);
            Controls.Add(lblDetalleEquipo);
            Controls.Add(cbxEquipo);
            Controls.Add(lblEquipo);
            Controls.Add(tbxObservacion);
            Controls.Add(lblObservacion);
            Controls.Add(cbxMetodo);
            Controls.Add(lblMetodo);
            Controls.Add(dtpFecha);
            Controls.Add(lblFecha);
            Controls.Add(lblTitulo);
            Name = "FrmDevolucion";
            Text = "FrmDevolucion";
            ((System.ComponentModel.ISupportInitialize)dgvLineas).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudCargo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnGuardar;
        private Button btnCancelar;
        private DataGridView dgvLineas;
        private Button btnQuitarLinea;
        private Button btnTodoCorrecto;
        private Button btnAgregarLinea;
        private TextBox tbxDetalle;
        private Label lblDetalle;
        private NumericUpDown nudCantidad;
        private Label lblCantidad;
        private ComboBox cbxEstado;
        private Label lblEstado;
        private Label lblDetalleEquipo;
        private ComboBox cbxEquipo;
        private Label lblEquipo;
        private TextBox tbxObservacion;
        private Label lblObservacion;
        private ComboBox cbxMetodo;
        private Label lblMetodo;
        private DateTimePicker dtpFecha;
        private Label lblFecha;
        private Label lblTitulo;
        private NumericUpDown nudCargo;
        private Label lblCargo;
        private Label lblContratacion;
    }
}