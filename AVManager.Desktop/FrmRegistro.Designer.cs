namespace AVManager.Desktop
{
    partial class FrmRegistro
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmRegistro));
            btnCerrar = new Button();
            textBoxCorreo = new TextBox();
            RegistroTitulo = new Label();
            label1 = new Label();
            label2 = new Label();
            textBoxContraseña = new TextBox();
            btnRegistrar = new Button();
            SuspendLayout();
            // 
            // btnCerrar
            // 
            btnCerrar.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            btnCerrar.Location = new Point(107, 255);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(91, 35);
            btnCerrar.TabIndex = 7;
            btnCerrar.Text = "Cerrar";
            btnCerrar.UseVisualStyleBackColor = true;
            btnCerrar.Click += btnCerrar_Click;
            // 
            // textBoxCorreo
            // 
            textBoxCorreo.Location = new Point(68, 88);
            textBoxCorreo.Name = "textBoxCorreo";
            textBoxCorreo.PlaceholderText = "usuario@gmail.com";
            textBoxCorreo.Size = new Size(325, 23);
            textBoxCorreo.TabIndex = 3;
            // 
            // RegistroTitulo
            // 
            RegistroTitulo.AutoSize = true;
            RegistroTitulo.Font = new Font("Arial Black", 14.25F, FontStyle.Bold);
            RegistroTitulo.Location = new Point(171, 9);
            RegistroTitulo.Name = "RegistroTitulo";
            RegistroTitulo.Size = new Size(100, 27);
            RegistroTitulo.TabIndex = 1;
            RegistroTitulo.Text = "Registro";
            RegistroTitulo.TextAlign = ContentAlignment.TopCenter;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label1.Location = new Point(68, 64);
            label1.Name = "label1";
            label1.Size = new Size(151, 21);
            label1.TabIndex = 2;
            label1.Text = "Correo Electronico:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label2.Location = new Point(68, 170);
            label2.Name = "label2";
            label2.Size = new Size(96, 21);
            label2.TabIndex = 4;
            label2.Text = "Contraseña:";
            // 
            // textBoxContraseña
            // 
            textBoxContraseña.Location = new Point(68, 194);
            textBoxContraseña.Name = "textBoxContraseña";
            textBoxContraseña.PlaceholderText = "contraseña";
            textBoxContraseña.Size = new Size(325, 23);
            textBoxContraseña.TabIndex = 5;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            btnRegistrar.Location = new Point(260, 255);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(91, 35);
            btnRegistrar.TabIndex = 6;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // FrmRegistro
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(456, 357);
            Controls.Add(btnRegistrar);
            Controls.Add(label2);
            Controls.Add(textBoxContraseña);
            Controls.Add(label1);
            Controls.Add(RegistroTitulo);
            Controls.Add(textBoxCorreo);
            Controls.Add(btnCerrar);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmRegistro";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Registro";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCerrar;
        private TextBox textBoxCorreo;
        private Label RegistroTitulo;
        private Label label1;
        private Label label2;
        private TextBox textBoxContraseña;
        private Button btnRegistrar;
    }
}
