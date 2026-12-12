namespace AVManager.Desktop
{
    partial class FrmSolicitud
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
            btnAgregarSolicitud = new Button();
            btnModificarSolicitud = new Button();
            lblTitulo = new Label();
            dgvSolicitud = new DataGridView();
            btnContrataciones = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvSolicitud).BeginInit();
            SuspendLayout();
            // 
            // btnAgregarSolicitud
            // 
            btnAgregarSolicitud.Location = new Point(813, 662);
            btnAgregarSolicitud.Name = "btnAgregarSolicitud";
            btnAgregarSolicitud.Size = new Size(138, 39);
            btnAgregarSolicitud.TabIndex = 3;
            btnAgregarSolicitud.Text = "Agregar Solicitud";
            btnAgregarSolicitud.UseVisualStyleBackColor = true;
            btnAgregarSolicitud.Click += btnAgregarSolicitud_Click;
            // 
            // btnModificarSolicitud
            // 
            btnModificarSolicitud.Location = new Point(144, 662);
            btnModificarSolicitud.Name = "btnModificarSolicitud";
            btnModificarSolicitud.Size = new Size(138, 39);
            btnModificarSolicitud.TabIndex = 4;
            btnModificarSolicitud.Text = "Modificar Solicitud";
            btnModificarSolicitud.UseVisualStyleBackColor = true;
            btnModificarSolicitud.Click += btnModificarSolicitud_Click;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Arial", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.Location = new Point(460, 48);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(154, 37);
            lblTitulo.TabIndex = 1;
            lblTitulo.Text = "Solicitud";
            // 
            // dgvSolicitud
            // 
            dgvSolicitud.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSolicitud.Location = new Point(30, 127);
            dgvSolicitud.Name = "dgvSolicitud";
            dgvSolicitud.Size = new Size(1027, 411);
            dgvSolicitud.TabIndex = 2;
            // 
            // btnContrataciones
            // 
            btnContrataciones.Location = new Point(476, 662);
            btnContrataciones.Name = "btnContrataciones";
            btnContrataciones.Size = new Size(138, 39);
            btnContrataciones.TabIndex = 5;
            btnContrataciones.Text = "Ver Contrataciones";
            btnContrataciones.UseVisualStyleBackColor = true;
            btnContrataciones.Click += btnContrataciones_Click;
            // 
            // FrmSolicitud
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1088, 796);
            Controls.Add(btnContrataciones);
            Controls.Add(btnAgregarSolicitud);
            Controls.Add(btnModificarSolicitud);
            Controls.Add(lblTitulo);
            Controls.Add(dgvSolicitud);
            Name = "FrmSolicitud";
            Text = "Solicitud";
            ((System.ComponentModel.ISupportInitialize)dgvSolicitud).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnAgregarSolicitud;
        private Button btnModificarSolicitud;
        private Label lblTitulo;
        private DataGridView dgvSolicitud;
        private Button btnContrataciones;
    }
}