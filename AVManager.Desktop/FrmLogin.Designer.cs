namespace AVManager.Desktop
{
    partial class FrmLogin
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmLogin));
            lblLoginTitulo = new Label();
            lblEmail = new Label();
            tbxEmail = new TextBox();
            tbxPassword = new TextBox();
            lblPassword = new Label();
            btnCancelar = new Button();
            btnAcceptar = new Button();
            llblRegister_Link = new LinkLabel();
            SuspendLayout();
            // 
            // lblLoginTitulo
            // 
            lblLoginTitulo.AutoSize = true;
            lblLoginTitulo.Font = new Font("Arial Black", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLoginTitulo.Location = new Point(186, 9);
            lblLoginTitulo.Name = "lblLoginTitulo";
            lblLoginTitulo.Size = new Size(70, 27);
            lblLoginTitulo.TabIndex = 0;
            lblLoginTitulo.Text = "Login";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEmail.Location = new Point(68, 64);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(151, 21);
            lblEmail.TabIndex = 1;
            lblEmail.Text = "Correo Electronico:";
            // 
            // tbxEmail
            // 
            tbxEmail.Cursor = Cursors.IBeam;
            tbxEmail.Location = new Point(68, 88);
            tbxEmail.Name = "tbxEmail";
            tbxEmail.PlaceholderText = "usuario@gmail.com";
            tbxEmail.Size = new Size(325, 23);
            tbxEmail.TabIndex = 2;
            // 
            // tbxPassword
            // 
            tbxPassword.Cursor = Cursors.IBeam;
            tbxPassword.Location = new Point(68, 194);
            tbxPassword.Name = "tbxPassword";
            tbxPassword.PlaceholderText = "contraseña";
            tbxPassword.Size = new Size(325, 23);
            tbxPassword.TabIndex = 4;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPassword.Location = new Point(68, 170);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(96, 21);
            lblPassword.TabIndex = 3;
            lblPassword.Text = "Contraseña:";
            // 
            // btnCancelar
            // 
            btnCancelar.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            btnCancelar.Location = new Point(107, 255);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(91, 35);
            btnCancelar.TabIndex = 6;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnAcceptar
            // 
            btnAcceptar.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            btnAcceptar.Location = new Point(260, 255);
            btnAcceptar.Name = "btnAcceptar";
            btnAcceptar.Size = new Size(91, 35);
            btnAcceptar.TabIndex = 5;
            btnAcceptar.Text = "Acceptar";
            btnAcceptar.UseVisualStyleBackColor = true;
            btnAcceptar.Click += btnAcceptar_Click;
            // 
            // llblRegister_Link
            // 
            llblRegister_Link.AutoSize = true;
            llblRegister_Link.Location = new Point(332, 321);
            llblRegister_Link.Name = "llblRegister_Link";
            llblRegister_Link.Size = new Size(96, 15);
            llblRegister_Link.TabIndex = 7;
            llblRegister_Link.TabStop = true;
            llblRegister_Link.Text = "No tengo cuenta";
            llblRegister_Link.LinkClicked += llblRegister_Link_LinkClicked;
            // 
            // FrmLogin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(456, 357);
            Controls.Add(llblRegister_Link);
            Controls.Add(btnAcceptar);
            Controls.Add(btnCancelar);
            Controls.Add(tbxPassword);
            Controls.Add(lblPassword);
            Controls.Add(tbxEmail);
            Controls.Add(lblEmail);
            Controls.Add(lblLoginTitulo);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblLoginTitulo;
        private Label lblEmail;
        private TextBox tbxEmail;
        private TextBox tbxPassword;
        private Label lblPassword;
        private Button btnCancelar;
        private Button btnAcceptar;
        private LinkLabel llblRegister_Link;
    }
}