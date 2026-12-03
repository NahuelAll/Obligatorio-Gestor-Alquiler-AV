namespace AVManager.Desktop.Cliente.Agregar
{
    partial class FrmClienteOrganizacion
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
            btnCerrar = new Button();
            btnAgregar = new Button();
            lblTel = new Label();
            tbxTel = new TextBox();
            lblEmail = new Label();
            tbxEmail = new TextBox();
            lblProposito = new Label();
            tbxProposito = new TextBox();
            lblNombreOrganizacion = new Label();
            tbxNombreOrganizacion = new TextBox();
            lblRUT = new Label();
            tbxRUT = new TextBox();
            SuspendLayout();
            // 
            // btnCerrar
            // 
            btnCerrar.Location = new Point(84, 381);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(101, 35);
            btnCerrar.TabIndex = 12;
            btnCerrar.Text = "Cerrar";
            btnCerrar.UseVisualStyleBackColor = true;
            btnCerrar.Click += btnCerrar_Click;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(235, 381);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(101, 35);
            btnAgregar.TabIndex = 11;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // lblTel
            // 
            lblTel.AutoSize = true;
            lblTel.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTel.ForeColor = Color.AliceBlue;
            lblTel.Location = new Point(84, 115);
            lblTel.Name = "lblTel";
            lblTel.Size = new Size(77, 21);
            lblTel.TabIndex = 3;
            lblTel.Text = "Telefono";
            // 
            // tbxTel
            // 
            tbxTel.Location = new Point(84, 139);
            tbxTel.Name = "tbxTel";
            tbxTel.Size = new Size(252, 23);
            tbxTel.TabIndex = 4;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblEmail.ForeColor = Color.AliceBlue;
            lblEmail.Location = new Point(84, 53);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(151, 21);
            lblEmail.TabIndex = 1;
            lblEmail.Text = "Correo Electronico";
            // 
            // tbxEmail
            // 
            tbxEmail.Location = new Point(84, 77);
            tbxEmail.Name = "tbxEmail";
            tbxEmail.Size = new Size(252, 23);
            tbxEmail.TabIndex = 2;
            // 
            // lblProposito
            // 
            lblProposito.AutoSize = true;
            lblProposito.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblProposito.ForeColor = Color.AliceBlue;
            lblProposito.Location = new Point(84, 274);
            lblProposito.Name = "lblProposito";
            lblProposito.Size = new Size(84, 21);
            lblProposito.TabIndex = 9;
            lblProposito.Text = "Proposito";
            // 
            // tbxProposito
            // 
            tbxProposito.Location = new Point(84, 298);
            tbxProposito.Multiline = true;
            tbxProposito.Name = "tbxProposito";
            tbxProposito.Size = new Size(252, 23);
            tbxProposito.TabIndex = 10;
            // 
            // lblNombreOrganizacion
            // 
            lblNombreOrganizacion.AutoSize = true;
            lblNombreOrganizacion.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblNombreOrganizacion.ForeColor = Color.AliceBlue;
            lblNombreOrganizacion.Location = new Point(84, 219);
            lblNombreOrganizacion.Name = "lblNombreOrganizacion";
            lblNombreOrganizacion.Size = new Size(220, 21);
            lblNombreOrganizacion.TabIndex = 7;
            lblNombreOrganizacion.Text = "Nombre de la Organizacion";
            // 
            // tbxNombreOrganizacion
            // 
            tbxNombreOrganizacion.Location = new Point(84, 243);
            tbxNombreOrganizacion.Name = "tbxNombreOrganizacion";
            tbxNombreOrganizacion.Size = new Size(252, 23);
            tbxNombreOrganizacion.TabIndex = 8;
            // 
            // lblRUT
            // 
            lblRUT.AutoSize = true;
            lblRUT.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblRUT.ForeColor = Color.AliceBlue;
            lblRUT.Location = new Point(84, 169);
            lblRUT.Name = "lblRUT";
            lblRUT.Size = new Size(41, 21);
            lblRUT.TabIndex = 5;
            lblRUT.Text = "RUT";
            // 
            // tbxRUT
            // 
            tbxRUT.Location = new Point(84, 193);
            tbxRUT.Name = "tbxRUT";
            tbxRUT.Size = new Size(252, 23);
            tbxRUT.TabIndex = 6;
            // 
            // FrmClienteOrganizacion
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkSlateGray;
            ClientSize = new Size(420, 450);
            Controls.Add(lblRUT);
            Controls.Add(tbxRUT);
            Controls.Add(btnCerrar);
            Controls.Add(btnAgregar);
            Controls.Add(lblTel);
            Controls.Add(tbxTel);
            Controls.Add(lblEmail);
            Controls.Add(tbxEmail);
            Controls.Add(lblProposito);
            Controls.Add(tbxProposito);
            Controls.Add(lblNombreOrganizacion);
            Controls.Add(tbxNombreOrganizacion);
            MaximizeBox = false;
            Name = "FrmClienteOrganizacion";
            Text = "Organizacion";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCerrar;
        private Button btnAgregar;
        private Label lblTel;
        private TextBox tbxTel;
        private Label lblEmail;
        private TextBox tbxEmail;
        private Label lblProposito;
        private TextBox tbxProposito;
        private Label lblNombreOrganizacion;
        private TextBox tbxNombreOrganizacion;
        private Label lblRUT;
        private TextBox tbxRUT;
    }
}