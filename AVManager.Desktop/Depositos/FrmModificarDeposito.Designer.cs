namespace AVManager.Desktop.Depositos
{
    partial class FrmModificarDeposito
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
            tbxTelefono = new TextBox();
            label6 = new Label();
            label3 = new Label();
            label2 = new Label();
            tbxDireccion = new TextBox();
            tbxNombre = new TextBox();
            btnCerrar = new Button();
            btnModificarDeposito = new Button();
            label1 = new Label();
            SuspendLayout();
            // 
            // tbxTelefono
            // 
            tbxTelefono.Location = new Point(78, 291);
            tbxTelefono.Name = "tbxTelefono";
            tbxTelefono.PlaceholderText = "Telefono del deposito";
            tbxTelefono.Size = new Size(288, 23);
            tbxTelefono.TabIndex = 45;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label6.ForeColor = Color.AliceBlue;
            label6.Location = new Point(78, 267);
            label6.Name = "label6";
            label6.Size = new Size(77, 21);
            label6.TabIndex = 44;
            label6.Text = "Telefono";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label3.ForeColor = Color.AliceBlue;
            label3.Location = new Point(78, 187);
            label3.Name = "label3";
            label3.Size = new Size(83, 21);
            label3.TabIndex = 43;
            label3.Text = "Direccion";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label2.ForeColor = Color.AliceBlue;
            label2.Location = new Point(78, 111);
            label2.Name = "label2";
            label2.Size = new Size(73, 21);
            label2.TabIndex = 42;
            label2.Text = "Nombre";
            // 
            // tbxDireccion
            // 
            tbxDireccion.Location = new Point(78, 211);
            tbxDireccion.Name = "tbxDireccion";
            tbxDireccion.PlaceholderText = "Direccion del deposito";
            tbxDireccion.Size = new Size(288, 23);
            tbxDireccion.TabIndex = 41;
            // 
            // tbxNombre
            // 
            tbxNombre.Location = new Point(78, 135);
            tbxNombre.Name = "tbxNombre";
            tbxNombre.PlaceholderText = "Nombre del deposito";
            tbxNombre.Size = new Size(288, 23);
            tbxNombre.TabIndex = 40;
            // 
            // btnCerrar
            // 
            btnCerrar.Location = new Point(78, 456);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(101, 34);
            btnCerrar.TabIndex = 39;
            btnCerrar.Text = "Cerrar";
            btnCerrar.UseVisualStyleBackColor = true;
            btnCerrar.Click += btnCerrar_Click;
            // 
            // btnModificarDeposito
            // 
            btnModificarDeposito.Location = new Point(309, 456);
            btnModificarDeposito.Name = "btnModificarDeposito";
            btnModificarDeposito.Size = new Size(101, 34);
            btnModificarDeposito.TabIndex = 38;
            btnModificarDeposito.Text = "Modificar";
            btnModificarDeposito.UseVisualStyleBackColor = true;
            btnModificarDeposito.Click += this.btnModificarDeposito_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.AliceBlue;
            label1.Location = new Point(128, 40);
            label1.Name = "label1";
            label1.Size = new Size(231, 29);
            label1.TabIndex = 37;
            label1.Text = "Modificar Deposito";
            // 
            // FrmModificarDeposito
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
            Controls.Add(btnModificarDeposito);
            Controls.Add(label1);
            Name = "FrmModificarDeposito";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        



        #endregion

        private TextBox tbxTelefono;
        private Label label6;
        private Label label3;
        private Label label2;
        private TextBox tbxDireccion;
        private TextBox tbxNombre;
        private Button btnCerrar;
        private Button btnModificarDeposito;
        private Label label1;
    }
}