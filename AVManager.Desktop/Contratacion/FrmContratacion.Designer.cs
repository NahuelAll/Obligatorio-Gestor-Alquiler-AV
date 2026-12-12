namespace AVManager.Desktop.Contratacion
{
    partial class FrmContratacion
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
            btnModificarContratacion = new Button();
            btnCerrar = new Button();
            lblTitulo = new Label();
            dgvSolicitud = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvSolicitud).BeginInit();
            SuspendLayout();
            // 
            // btnModificarContratacion
            // 
            btnModificarContratacion.Location = new Point(695, 686);
            btnModificarContratacion.Name = "btnModificarContratacion";
            btnModificarContratacion.Size = new Size(138, 39);
            btnModificarContratacion.TabIndex = 7;
            btnModificarContratacion.Text = "Modificar Contratacion";
            btnModificarContratacion.UseVisualStyleBackColor = true;
            btnModificarContratacion.Click += btnModificarContratacion_Click;
            // 
            // btnCerrar
            // 
            btnCerrar.Location = new Point(201, 686);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(138, 39);
            btnCerrar.TabIndex = 8;
            btnCerrar.Text = "Cerrar";
            btnCerrar.UseVisualStyleBackColor = true;
            btnCerrar.Click += btnCerrar_Click;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Arial", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.Location = new Point(418, 72);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(215, 37);
            lblTitulo.TabIndex = 5;
            lblTitulo.Text = "Contratacion";
            // 
            // dgvSolicitud
            // 
            dgvSolicitud.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSolicitud.Location = new Point(31, 151);
            dgvSolicitud.Name = "dgvSolicitud";
            dgvSolicitud.Size = new Size(1027, 411);
            dgvSolicitud.TabIndex = 6;
            // 
            // FrmContratacion
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1088, 796);
            Controls.Add(btnModificarContratacion);
            Controls.Add(btnCerrar);
            Controls.Add(lblTitulo);
            Controls.Add(dgvSolicitud);
            Name = "FrmContratacion";
            Text = "FrmContratacion";
            ((System.ComponentModel.ISupportInitialize)dgvSolicitud).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnModificarContratacion;
        private Button btnCerrar;
        private Label lblTitulo;
        private DataGridView dgvSolicitud;
    }
}