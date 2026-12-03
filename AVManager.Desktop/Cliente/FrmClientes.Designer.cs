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
            btnModificarCli = new Button();
            btnAgregarCliente = new Button();
            btnEliminarCli = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvClientes).BeginInit();
            SuspendLayout();
            // 
            // dgvClientes
            // 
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
            // btnModificarCli
            // 
            btnModificarCli.Location = new Point(466, 662);
            btnModificarCli.Name = "btnModificarCli";
            btnModificarCli.Size = new Size(138, 39);
            btnModificarCli.TabIndex = 2;
            btnModificarCli.Text = "Modificar Cliente";
            btnModificarCli.UseVisualStyleBackColor = true;
            btnModificarCli.Click += btnModificarCli_Click;
            // 
            // btnAgregarCliente
            // 
            btnAgregarCliente.Location = new Point(836, 662);
            btnAgregarCliente.Name = "btnAgregarCliente";
            btnAgregarCliente.Size = new Size(138, 39);
            btnAgregarCliente.TabIndex = 1;
            btnAgregarCliente.Text = "Agregar Cliente";
            btnAgregarCliente.UseVisualStyleBackColor = true;
            btnAgregarCliente.Click += btnAgregarCliente_Click;
            // 
            // btnEliminarCli
            // 
            btnEliminarCli.Location = new Point(123, 662);
            btnEliminarCli.Name = "btnEliminarCli";
            btnEliminarCli.Size = new Size(138, 39);
            btnEliminarCli.TabIndex = 3;
            btnEliminarCli.Text = "Eliminar Cliente";
            btnEliminarCli.UseVisualStyleBackColor = true;
            btnEliminarCli.Click += btnEliminarCli_Click;
            // 
            // FrmClientes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1088, 796);
            Controls.Add(btnEliminarCli);
            Controls.Add(btnAgregarCliente);
            Controls.Add(btnModificarCli);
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
        private Button btnModificarCli;
        private Button btnAgregarCliente;
        private Button btnEliminarCli;
    }
}