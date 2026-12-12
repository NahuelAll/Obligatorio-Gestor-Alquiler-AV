namespace AVManager.Desktop.Pago
{
    partial class FrmAgregarPagos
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
            lblFecha = new Label();
            lblMonto = new Label();
            lblMedioPago = new Label();
            lblContratacion = new Label();
            nudMonto = new NumericUpDown();
            cbxMedioPago = new ComboBox();
            dtpFecha = new DateTimePicker();
            btnAgregar = new Button();
            btnCancelar = new Button();
            nudContratacion = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)nudMonto).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudContratacion).BeginInit();
            SuspendLayout();
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblFecha.ForeColor = Color.AliceBlue;
            lblFecha.Location = new Point(86, 245);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(54, 21);
            lblFecha.TabIndex = 7;
            lblFecha.Text = "Fecha";
            // 
            // lblMonto
            // 
            lblMonto.AutoSize = true;
            lblMonto.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblMonto.ForeColor = Color.AliceBlue;
            lblMonto.Location = new Point(86, 119);
            lblMonto.Name = "lblMonto";
            lblMonto.Size = new Size(61, 21);
            lblMonto.TabIndex = 3;
            lblMonto.Text = "Monto";
            // 
            // lblMedioPago
            // 
            lblMedioPago.AutoSize = true;
            lblMedioPago.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblMedioPago.ForeColor = Color.AliceBlue;
            lblMedioPago.Location = new Point(86, 178);
            lblMedioPago.Name = "lblMedioPago";
            lblMedioPago.Size = new Size(125, 21);
            lblMedioPago.TabIndex = 5;
            lblMedioPago.Text = "Medio de Pago";
            // 
            // lblContratacion
            // 
            lblContratacion.AutoSize = true;
            lblContratacion.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblContratacion.ForeColor = Color.AliceBlue;
            lblContratacion.Location = new Point(86, 52);
            lblContratacion.Name = "lblContratacion";
            lblContratacion.Size = new Size(142, 21);
            lblContratacion.TabIndex = 1;
            lblContratacion.Text = "Nro Contratacion";
            // 
            // nudMonto
            // 
            nudMonto.DecimalPlaces = 2;
            nudMonto.Location = new Point(86, 143);
            nudMonto.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            nudMonto.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudMonto.Name = "nudMonto";
            nudMonto.Size = new Size(252, 23);
            nudMonto.TabIndex = 4;
            nudMonto.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // cbxMedioPago
            // 
            cbxMedioPago.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxMedioPago.FormattingEnabled = true;
            cbxMedioPago.Location = new Point(86, 202);
            cbxMedioPago.Name = "cbxMedioPago";
            cbxMedioPago.Size = new Size(252, 23);
            cbxMedioPago.TabIndex = 6;
            // 
            // dtpFecha
            // 
            dtpFecha.CustomFormat = "dd/MM/yyyy";
            dtpFecha.Format = DateTimePickerFormat.Custom;
            dtpFecha.Location = new Point(86, 269);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(252, 23);
            dtpFecha.TabIndex = 8;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(263, 369);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(75, 23);
            btnAgregar.TabIndex = 9;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(86, 369);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(75, 23);
            btnCancelar.TabIndex = 10;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // nudContratacion
            // 
            nudContratacion.Location = new Point(86, 76);
            nudContratacion.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            nudContratacion.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudContratacion.Name = "nudContratacion";
            nudContratacion.Size = new Size(252, 23);
            nudContratacion.TabIndex = 2;
            nudContratacion.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // FrmAgregarPagos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkSlateGray;
            ClientSize = new Size(420, 450);
            Controls.Add(nudContratacion);
            Controls.Add(btnCancelar);
            Controls.Add(btnAgregar);
            Controls.Add(dtpFecha);
            Controls.Add(cbxMedioPago);
            Controls.Add(nudMonto);
            Controls.Add(lblFecha);
            Controls.Add(lblMonto);
            Controls.Add(lblMedioPago);
            Controls.Add(lblContratacion);
            Name = "FrmAgregarPagos";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Agregar Pago";
            ((System.ComponentModel.ISupportInitialize)nudMonto).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudContratacion).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button2;
        private Button button1;
        private Label label5;
        private TextBox textBox5;
        private Label lblFecha;
        private Label lblMonto;
        private Label lblMedioPago;
        private Label lblContratacion;
        private NumericUpDown nudMonto;
        private ComboBox cbxMedioPago;
        private DateTimePicker dtpFecha;
        private Button btnAgregar;
        private Button btnCancelar;
        private NumericUpDown nudContratacion;
    }
}