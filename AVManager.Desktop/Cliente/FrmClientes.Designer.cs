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
            btnParticular = new Button();
            btnEmpresa = new Button();
            btnTodos = new Button();
            btnOrganizacion = new Button();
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
            btnModificarCli.TabIndex = 6;
            btnModificarCli.Text = "Modificar Cliente";
            btnModificarCli.UseVisualStyleBackColor = true;
            btnModificarCli.Click += btnModificarCli_Click;
            // 
            // btnAgregarCliente
            // 
            btnAgregarCliente.Location = new Point(836, 662);
            btnAgregarCliente.Name = "btnAgregarCliente";
            btnAgregarCliente.Size = new Size(138, 39);
            btnAgregarCliente.TabIndex = 5;
            btnAgregarCliente.Text = "Agregar Cliente";
            btnAgregarCliente.UseVisualStyleBackColor = true;
            btnAgregarCliente.Click += btnAgregarCliente_Click;
            // 
            // btnEliminarCli
            // 
            btnEliminarCli.Location = new Point(123, 662);
            btnEliminarCli.Name = "btnEliminarCli";
            btnEliminarCli.Size = new Size(138, 39);
            btnEliminarCli.TabIndex = 7;
            btnEliminarCli.Text = "Eliminar Cliente";
            btnEliminarCli.UseVisualStyleBackColor = true;
            btnEliminarCli.Click += btnEliminarCli_Click;
            // 
            // btnParticular
            // 
            btnParticular.Location = new Point(111, 98);
            btnParticular.Name = "btnParticular";
            btnParticular.Size = new Size(75, 23);
            btnParticular.TabIndex = 2;
            btnParticular.Text = "Particular";
            btnParticular.UseVisualStyleBackColor = true;
            btnParticular.Click += btnParticular_Click;
            // 
            // btnEmpresa
            // 
            btnEmpresa.Location = new Point(192, 98);
            btnEmpresa.Name = "btnEmpresa";
            btnEmpresa.Size = new Size(75, 23);
            btnEmpresa.TabIndex = 3;
            btnEmpresa.Text = "Empresa";
            btnEmpresa.UseVisualStyleBackColor = true;
            btnEmpresa.Click += btnEmpresa_Click;
            // 
            // btnTodos
            // 
            btnTodos.Location = new Point(30, 98);
            btnTodos.Name = "btnTodos";
            btnTodos.Size = new Size(75, 23);
            btnTodos.TabIndex = 1;
            btnTodos.Text = "Todos";
            btnTodos.UseVisualStyleBackColor = true;
            btnTodos.Click += btnTodos_Click;
            // 
            // btnOrganizacion
            // 
            btnOrganizacion.Location = new Point(273, 98);
            btnOrganizacion.Name = "btnOrganizacion";
            btnOrganizacion.Size = new Size(92, 23);
            btnOrganizacion.TabIndex = 4;
            btnOrganizacion.Text = "Organizacion";
            btnOrganizacion.UseVisualStyleBackColor = true;
            btnOrganizacion.Click += btnOrganizacion_Click;
            // 
            // FrmClientes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1088, 796);
            Controls.Add(btnOrganizacion);
            Controls.Add(btnTodos);
            Controls.Add(btnEmpresa);
            Controls.Add(btnParticular);
            Controls.Add(btnEliminarCli);
            Controls.Add(btnAgregarCliente);
            Controls.Add(btnModificarCli);
            Controls.Add(label1);
            Controls.Add(dgvClientes);
            Name = "FrmClientes";
            Text = "Clientes";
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
        private Button btnParticular;
        private Button btnEmpresa;
        private Button btnTodos;
        private Button btnOrganizacion;
    }
}