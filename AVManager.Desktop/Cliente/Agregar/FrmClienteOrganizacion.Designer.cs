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
            lblCi = new Label();
            tbxCi = new TextBox();
            lblTel = new Label();
            tbxTel = new TextBox();
            lblEmail = new Label();
            tbxEmail = new TextBox();
            lblProposito = new Label();
            tbxProposito = new TextBox();
            lblNombreOrganizacion = new Label();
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
            // lblCi
            // 
            lblCi.AutoSize = true;
            lblCi.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblCi.ForeColor = Color.AliceBlue;
            lblCi.Location = new Point(84, 101);
            lblCi.Name = "lblCi";
            lblCi.Size = new Size(141, 21);
            lblCi.TabIndex = 3;
            lblCi.Text = "Cedula identidad";
            // 
            // tbxCi
            // 
            tbxCi.Location = new Point(84, 125);
            tbxCi.Name = "tbxCi";
            tbxCi.Size = new Size(252, 23);
            tbxCi.TabIndex = 4;
            // 
            // lblTel
            // 
            lblTel.AutoSize = true;
            lblTel.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTel.ForeColor = Color.AliceBlue;
            lblTel.Location = new Point(84, 160);
            lblTel.Name = "lblTel";
            lblTel.Size = new Size(77, 21);
            lblTel.TabIndex = 5;
            lblTel.Text = "Telefono";
            // 
            // tbxTel
            // 
            tbxTel.Location = new Point(84, 184);
            tbxTel.Name = "tbxTel";
            tbxTel.Size = new Size(252, 23);
            tbxTel.TabIndex = 6;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblEmail.ForeColor = Color.AliceBlue;
            lblEmail.Location = new Point(84, 34);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(151, 21);
            lblEmail.TabIndex = 1;
            lblEmail.Text = "Correo Electronico";
            // 
            // tbxEmail
            // 
            tbxEmail.Location = new Point(84, 58);
            tbxEmail.Name = "tbxEmail";
            tbxEmail.Size = new Size(252, 23);
            tbxEmail.TabIndex = 2;
            // 
            // lblProposito
            // 
            lblProposito.AutoSize = true;
            lblProposito.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblProposito.ForeColor = Color.AliceBlue;
            lblProposito.Location = new Point(84, 300);
            lblProposito.Name = "lblProposito";
            lblProposito.Size = new Size(84, 21);
            lblProposito.TabIndex = 9;
            lblProposito.Text = "Proposito";
            // 
            // tbxProposito
            // 
            tbxProposito.Location = new Point(84, 324);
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
            lblNombreOrganizacion.Location = new Point(84, 227);
            lblNombreOrganizacion.Name = "lblNombreOrganizacion";
            lblNombreOrganizacion.Size = new Size(220, 21);
            lblNombreOrganizacion.TabIndex = 7;
            lblNombreOrganizacion.Text = "Nombre de la Organizacion";
            // 
            // tbxRUT
            // 
            tbxRUT.Location = new Point(84, 251);
            tbxRUT.Name = "tbxRUT";
            tbxRUT.Size = new Size(252, 23);
            tbxRUT.TabIndex = 8;
            // 
            // FrmClienteOrganizacion
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkSlateGray;
            ClientSize = new Size(420, 450);
            Controls.Add(btnCerrar);
            Controls.Add(btnAgregar);
            Controls.Add(lblCi);
            Controls.Add(tbxCi);
            Controls.Add(lblTel);
            Controls.Add(tbxTel);
            Controls.Add(lblEmail);
            Controls.Add(tbxEmail);
            Controls.Add(lblProposito);
            Controls.Add(tbxProposito);
            Controls.Add(lblNombreOrganizacion);
            Controls.Add(tbxRUT);
            MaximizeBox = false;
            Name = "FrmClienteOrganizacion";
            Text = "Organizacion";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCerrar;
        private Button btnAgregar;
        private Label lblCi;
        private TextBox tbxCi;
        private Label lblTel;
        private TextBox tbxTel;
        private Label lblEmail;
        private TextBox tbxEmail;
        private Label lblProposito;
        private TextBox tbxProposito;
        private Label lblNombreOrganizacion;
        private TextBox tbxRUT;
    }
}