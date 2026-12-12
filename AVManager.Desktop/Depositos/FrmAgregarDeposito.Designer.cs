namespace AVManager.Desktop.Depositos
{
    partial class FrmAgregarDeposito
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
            label6 = new Label();
            label3 = new Label();
            label2 = new Label();
            tbxDireccion = new TextBox();
            tbxNombre = new TextBox();
            btnCerrar = new Button();
            btnAgregarDeposito = new Button();
            label1 = new Label();
            tbxTelefono = new TextBox();
            SuspendLayout();
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label6.ForeColor = Color.AliceBlue;
            label6.Location = new Point(82, 269);
            label6.Name = "label6";
            label6.Size = new Size(77, 21);
            label6.TabIndex = 35;
            label6.Text = "Telefono";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label3.ForeColor = Color.AliceBlue;
            label3.Location = new Point(82, 189);
            label3.Name = "label3";
            label3.Size = new Size(83, 21);
            label3.TabIndex = 33;
            label3.Text = "Direccion";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label2.ForeColor = Color.AliceBlue;
            label2.Location = new Point(82, 113);
            label2.Name = "label2";
            label2.Size = new Size(73, 21);
            label2.TabIndex = 32;
            label2.Text = "Nombre";
            // 
            // tbxDireccion
            // 
            tbxDireccion.Location = new Point(82, 213);
            tbxDireccion.Name = "tbxDireccion";
            tbxDireccion.PlaceholderText = "Direccion del deposito";
            tbxDireccion.Size = new Size(288, 23);
            tbxDireccion.TabIndex = 27;
            // 
            // tbxNombre
            // 
            tbxNombre.Location = new Point(82, 137);
            tbxNombre.Name = "tbxNombre";
            tbxNombre.PlaceholderText = "Nombre del deposito";
            tbxNombre.Size = new Size(288, 23);
            tbxNombre.TabIndex = 26;
            // 
            // btnCerrar
            // 
            btnCerrar.Location = new Point(82, 458);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(101, 34);
            btnCerrar.TabIndex = 25;
            btnCerrar.Text = "Cerrar";
            btnCerrar.UseVisualStyleBackColor = true;
            btnCerrar.Click += btnCerrar_Click;
            // 
            // btnAgregarDeposito
            // 
            btnAgregarDeposito.Location = new Point(313, 458);
            btnAgregarDeposito.Name = "btnAgregarDeposito";
            btnAgregarDeposito.Size = new Size(101, 34);
            btnAgregarDeposito.TabIndex = 24;
            btnAgregarDeposito.Text = "Agregar";
            btnAgregarDeposito.UseVisualStyleBackColor = true;
            btnAgregarDeposito.Click += btnAgregarDeposito_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.AliceBlue;
            label1.Location = new Point(132, 42);
            label1.Name = "label1";
            label1.Size = new Size(214, 29);
            label1.TabIndex = 23;
            label1.Text = "Agregar Deposito";
            // 
            // tbxTelefono
            // 
            tbxTelefono.Location = new Point(82, 293);
            tbxTelefono.Name = "tbxTelefono";
            tbxTelefono.PlaceholderText = "Telefono del deposito";
            tbxTelefono.Size = new Size(288, 23);
            tbxTelefono.TabIndex = 36;
            // 
            // FrmAgregarDeposito
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkSlateGray;
            ClientSize = new Size(488, 531);
            Controls.Add(tbxTelefono);
            Controls.Add(label6);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(tbxDireccion);
            Controls.Add(tbxNombre);
            Controls.Add(btnCerrar);
            Controls.Add(btnAgregarDeposito);
            Controls.Add(label1);
            Name = "FrmAgregarDeposito";
            Text = "FrmAgregarDeposito";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label6;
        private Label label3;
        private Label label2;
        private TextBox tbxDireccion;
        private TextBox tbxNombre;
        private Button btnCerrar;
        private Button btnAgregarDeposito;
        private Label label1;
        private TextBox tbxTelefono;
    }
}