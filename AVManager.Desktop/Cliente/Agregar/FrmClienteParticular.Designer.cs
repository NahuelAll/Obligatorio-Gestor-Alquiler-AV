namespace AVManager.Desktop.Cliente.Agregar
{
    partial class FrmClienteParticular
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
            lblEmail = new Label();
            tbxEmail = new TextBox();
            lblTel = new Label();
            tbxTel = new TextBox();
            lblCi = new Label();
            tbxCi = new TextBox();
            lblNombre = new Label();
            tbxNombre = new TextBox();
            lblApellido = new Label();
            tbxApellido = new TextBox();
            btnCerrar = new Button();
            btnAgregar = new Button();
            SuspendLayout();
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
            tbxEmail.TabIndex = 1;
            // 
            // lblTel
            // 
            lblTel.AutoSize = true;
            lblTel.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTel.ForeColor = Color.AliceBlue;
            lblTel.Location = new Point(82, 151);
            lblTel.Name = "lblTel";
            lblTel.Size = new Size(77, 21);
            lblTel.TabIndex = 3;
            lblTel.Text = "Telefono";
            // 
            // tbxTel
            // 
            tbxTel.Location = new Point(82, 175);
            tbxTel.Name = "tbxTel";
            tbxTel.Size = new Size(252, 23);
            tbxTel.TabIndex = 3;
            // 
            // lblCi
            // 
            lblCi.AutoSize = true;
            lblCi.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblCi.ForeColor = Color.AliceBlue;
            lblCi.Location = new Point(82, 92);
            lblCi.Name = "lblCi";
            lblCi.Size = new Size(141, 21);
            lblCi.TabIndex = 2;
            lblCi.Text = "Cedula identidad";
            // 
            // tbxCi
            // 
            tbxCi.Location = new Point(82, 116);
            tbxCi.Name = "tbxCi";
            tbxCi.Size = new Size(252, 23);
            tbxCi.TabIndex = 2;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblNombre.ForeColor = Color.AliceBlue;
            lblNombre.Location = new Point(82, 218);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(73, 21);
            lblNombre.TabIndex = 4;
            lblNombre.Text = "Nombre";
            // 
            // tbxNombre
            // 
            tbxNombre.Location = new Point(82, 242);
            tbxNombre.Name = "tbxNombre";
            tbxNombre.Size = new Size(252, 23);
            tbxNombre.TabIndex = 4;
            // 
            // lblApellido
            // 
            lblApellido.AutoSize = true;
            lblApellido.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblApellido.ForeColor = Color.AliceBlue;
            lblApellido.Location = new Point(82, 278);
            lblApellido.Name = "lblApellido";
            lblApellido.Size = new Size(75, 21);
            lblApellido.TabIndex = 5;
            lblApellido.Text = "Apellido";
            // 
            // tbxApellido
            // 
            tbxApellido.Location = new Point(82, 302);
            tbxApellido.Name = "tbxApellido";
            tbxApellido.Size = new Size(252, 23);
            tbxApellido.TabIndex = 5;
            // 
            // btnCerrar
            // 
            btnCerrar.Location = new Point(82, 372);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(101, 35);
            btnCerrar.TabIndex = 7;
            btnCerrar.Text = "Cerrar";
            btnCerrar.UseVisualStyleBackColor = true;
            btnCerrar.Click += btnCerrar_Click;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(233, 372);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(101, 35);
            btnAgregar.TabIndex = 6;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // FrmClienteParticular
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkSlateGray;
            ClientSize = new Size(420, 450);
            Controls.Add(btnCerrar);
            Controls.Add(btnAgregar);
            Controls.Add(lblApellido);
            Controls.Add(tbxApellido);
            Controls.Add(lblNombre);
            Controls.Add(tbxNombre);
            Controls.Add(lblCi);
            Controls.Add(tbxCi);
            Controls.Add(lblTel);
            Controls.Add(tbxTel);
            Controls.Add(lblEmail);
            Controls.Add(tbxEmail);
            MaximizeBox = false;
            Name = "FrmClienteParticular";
            Text = "Particulares";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblEmail;
        private TextBox tbxEmail;
        private Label lblTel;
        private TextBox tbxTel;
        private Label lblCi;
        private TextBox tbxCi;
        private Label lblNombre;
        private TextBox tbxNombre;
        private Label lblApellido;
        private TextBox tbxApellido;
        private Button btnCerrar;
        private Button btnAgregar;
    }
}