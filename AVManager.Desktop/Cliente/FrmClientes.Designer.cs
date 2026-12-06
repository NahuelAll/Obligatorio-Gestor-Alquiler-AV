namespace AVManager.Desktop
{
    partial class FrmClientes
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
            dgvClientes = new DataGridView();
            label1 = new Label();
            button2 = new Button();
            btnAgregarCliente = new Button();
            button3 = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvClientes).BeginInit();
            SuspendLayout();
            // 
            // dgvClientes
            // 
            dgvClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvClientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvClientes.Location = new Point(30, 127);
            dgvClientes.Name = "dgvClientes";
            dgvClientes.Size = new Size(1027, 411);
            dgvClientes.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(460, 48);
            label1.Name = "label1";
            label1.Size = new Size(144, 37);
            label1.TabIndex = 4;
            label1.Text = "Clientes";
            // 
            // button2
            // 
            button2.Location = new Point(466, 662);
            button2.Name = "button2";
            button2.Size = new Size(138, 39);
            button2.TabIndex = 5;
            button2.Text = "Modificar Cliente";
            button2.UseVisualStyleBackColor = true;
            // 
            // btnAgregarCliente
            // 
            btnAgregarCliente.Location = new Point(836, 662);
            btnAgregarCliente.Name = "btnAgregarCliente";
            btnAgregarCliente.Size = new Size(138, 39);
            btnAgregarCliente.TabIndex = 6;
            btnAgregarCliente.Text = "Agregar Cliente";
            btnAgregarCliente.UseVisualStyleBackColor = true;
            btnAgregarCliente.Click += btnAgregarCliente_Click;
            // 
            // button3
            // 
            button3.Location = new Point(134, 662);
            button3.Name = "button3";
            button3.Size = new Size(138, 39);
            button3.TabIndex = 7;
            button3.Text = "Modificar Equipo";
            button3.UseVisualStyleBackColor = true;
            // 
            // FrmClientes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1088, 796);
            Controls.Add(button3);
            Controls.Add(btnAgregarCliente);
            Controls.Add(button2);
            Controls.Add(label1);
            Controls.Add(dgvClientes);
            Name = "FrmClientes";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dgvClientes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvClientes;
        private Label label1;
        private Button button2;
        private Button btnAgregarCliente;
        private Button button3;
    }
}