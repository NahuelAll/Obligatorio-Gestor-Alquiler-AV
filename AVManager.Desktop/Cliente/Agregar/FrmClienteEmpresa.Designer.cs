namespace AVManager.Desktop.Cliente.Agregar
{
    partial class FrmClienteEmpresa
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
            lblRazonSocial = new Label();
            tbxRazonSocial = new TextBox();
            lblRUT = new Label();
            tbxRUT = new TextBox();
            lblTel = new Label();
            tbxTel = new TextBox();
            lblEmail = new Label();
            tbxEmail = new TextBox();
            SuspendLayout();
            // 
            // btnCerrar
            // 
            btnCerrar.Location = new Point(82, 372);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(101, 35);
            btnCerrar.TabIndex = 12;
            btnCerrar.Text = "Cerrar";
            btnCerrar.UseVisualStyleBackColor = true;
            btnCerrar.Click += btnCerrar_Click;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(233, 372);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(101, 35);
            btnAgregar.TabIndex = 11;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // lblRazonSocial
            // 
            lblRazonSocial.AutoSize = true;
            lblRazonSocial.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblRazonSocial.ForeColor = Color.AliceBlue;
            lblRazonSocial.Location = new Point(82, 218);
            lblRazonSocial.Name = "lblRazonSocial";
            lblRazonSocial.Size = new Size(107, 21);
            lblRazonSocial.TabIndex = 9;
            lblRazonSocial.Text = "Razon Social";
            // 
            // tbxRazonSocial
            // 
            tbxRazonSocial.Location = new Point(82, 242);
            tbxRazonSocial.Multiline = true;
            tbxRazonSocial.Name = "tbxRazonSocial";
            tbxRazonSocial.Size = new Size(252, 23);
            tbxRazonSocial.TabIndex = 10;
            // 
            // lblRUT
            // 
            lblRUT.AutoSize = true;
            lblRUT.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblRUT.ForeColor = Color.AliceBlue;
            lblRUT.Location = new Point(82, 151);
            lblRUT.Name = "lblRUT";
            lblRUT.Size = new Size(41, 21);
            lblRUT.TabIndex = 19;
            lblRUT.Text = "RUT";
            // 
            // tbxRUT
            // 
            tbxRUT.Location = new Point(82, 175);
            tbxRUT.Name = "tbxRUT";
            tbxRUT.Size = new Size(252, 23);
            tbxRUT.TabIndex = 20;
            // 
            // lblTel
            // 
            lblTel.AutoSize = true;
            lblTel.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTel.ForeColor = Color.AliceBlue;
            lblTel.Location = new Point(82, 92);
            lblTel.Name = "lblTel";
            lblTel.Size = new Size(77, 21);
            lblTel.TabIndex = 17;
            lblTel.Text = "Telefono";
            // 
            // tbxTel
            // 
            tbxTel.Location = new Point(82, 116);
            tbxTel.Name = "tbxTel";
            tbxTel.Size = new Size(252, 23);
            tbxTel.TabIndex = 18;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblEmail.ForeColor = Color.AliceBlue;
            lblEmail.Location = new Point(82, 25);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(151, 21);
            lblEmail.TabIndex = 1;
            lblEmail.Text = "Correo Electronico";
            // 
            // tbxEmail
            // 
            tbxEmail.Location = new Point(82, 49);
            tbxEmail.Name = "tbxEmail";
            tbxEmail.Size = new Size(252, 23);
            tbxEmail.TabIndex = 2;
            // 
            // FrmClienteEmpresa
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkSlateGray;
            ClientSize = new Size(420, 450);
            Controls.Add(lblRUT);
            Controls.Add(tbxRUT);
            Controls.Add(lblTel);
            Controls.Add(tbxTel);
            Controls.Add(lblEmail);
            Controls.Add(tbxEmail);
            Controls.Add(btnCerrar);
            Controls.Add(btnAgregar);
            Controls.Add(lblRazonSocial);
            Controls.Add(tbxRazonSocial);
            MaximizeBox = false;
            Name = "FrmClienteEmpresa";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        

        #endregion

        private Button btnCerrar;
        private Button btnAgregar;
        private Label lblRazonSocial;
        private TextBox tbxRazonSocial;
        private Label lblRUT;
        private TextBox tbxRUT;
        private Label lblTel;
        private TextBox tbxTel;
        private Label lblEmail;
        private TextBox tbxEmail;
    }
}