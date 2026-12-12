namespace AVManager.Desktop.Solicitud
{
    partial class FrmAceptarSolicitud
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblInfo = new Label();
            dgvPrecios = new DataGridView();
            btnCancelar = new Button();
            btnAceptar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvPrecios).BeginInit();
            SuspendLayout();
            // 
            // lblInfo
            // 
            lblInfo.ForeColor = Color.AliceBlue;
            lblInfo.Location = new Point(20, 15);
            lblInfo.Name = "lblInfo";
            lblInfo.Size = new Size(480, 45);
            lblInfo.TabIndex = 0;
            // 
            // dgvPrecios
            // 
            dgvPrecios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPrecios.Location = new Point(20, 70);
            dgvPrecios.Name = "dgvPrecios";
            dgvPrecios.Size = new Size(480, 220);
            dgvPrecios.TabIndex = 1;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(300, 305);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(90, 30);
            btnCancelar.TabIndex = 2;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnAceptar
            // 
            btnAceptar.Location = new Point(410, 305);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(90, 30);
            btnAceptar.TabIndex = 3;
            btnAceptar.Text = "Aceptar";
            btnAceptar.UseVisualStyleBackColor = true;
            btnAceptar.Click += btnAceptar_Click;
            // 
            // FrmAceptarSolicitud
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkSlateGray;
            ClientSize = new Size(520, 355);
            Controls.Add(btnAceptar);
            Controls.Add(btnCancelar);
            Controls.Add(dgvPrecios);
            Controls.Add(lblInfo);
            MaximizeBox = false;
            Name = "FrmAceptarSolicitud";
            SizeGripStyle = SizeGripStyle.Hide;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Aceptar Solicitud";
            ((System.ComponentModel.ISupportInitialize)dgvPrecios).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblInfo;
        private DataGridView dgvPrecios;
        private Button btnCancelar;
        private Button btnAceptar;
    }
}