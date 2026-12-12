namespace AVManager.Desktop
{
    partial class FrmPagos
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
            btnAgregarPago = new Button();
            lblTitulo = new Label();
            dgvPagos = new DataGridView();
            btnConsultarSaldo = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvPagos).BeginInit();
            SuspendLayout();
            // 
            // btnAgregarPago
            // 
            btnAgregarPago.Location = new Point(629, 662);
            btnAgregarPago.Name = "btnAgregarPago";
            btnAgregarPago.Size = new Size(138, 39);
            btnAgregarPago.TabIndex = 3;
            btnAgregarPago.Text = "Agregar Pago";
            btnAgregarPago.UseVisualStyleBackColor = true;
            btnAgregarPago.Click += btnAgregarPago_Click;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Arial", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.Location = new Point(460, 48);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(111, 37);
            lblTitulo.TabIndex = 1;
            lblTitulo.Text = "Pagos";
            // 
            // dgvPagos
            // 
            dgvPagos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPagos.Location = new Point(30, 127);
            dgvPagos.Name = "dgvPagos";
            dgvPagos.Size = new Size(1027, 411);
            dgvPagos.TabIndex = 2;
            // 
            // btnConsultarSaldo
            // 
            btnConsultarSaldo.Location = new Point(252, 662);
            btnConsultarSaldo.Name = "btnConsultarSaldo";
            btnConsultarSaldo.Size = new Size(138, 39);
            btnConsultarSaldo.TabIndex = 6;
            btnConsultarSaldo.Text = "Consultar Saldo";
            btnConsultarSaldo.UseVisualStyleBackColor = true;
            btnConsultarSaldo.Click += btnConsultarSaldo_Click;
            // 
            // FrmPagos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1088, 796);
            Controls.Add(btnConsultarSaldo);
            Controls.Add(btnAgregarPago);
            Controls.Add(lblTitulo);
            Controls.Add(dgvPagos);
            Name = "FrmPagos";
            Text = "Pagos";
            ((System.ComponentModel.ISupportInitialize)dgvPagos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnAgregarPago;
        private Label lblTitulo;
        private DataGridView dgvPagos;
        private Button btnConsultarSaldo;
    }
}