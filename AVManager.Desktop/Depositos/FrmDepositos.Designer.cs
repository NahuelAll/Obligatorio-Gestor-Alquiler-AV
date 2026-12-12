namespace AVManager.Desktop.Depositos
{
    partial class FrmDepositos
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
            btnEliminarDeposito = new Button();
            label1 = new Label();
            btnModificarDeposito = new Button();
            btnAgregarEquipo = new Button();
            dgvDepositos = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvDepositos).BeginInit();
            SuspendLayout();
            // 
            // btnEliminarDeposito
            // 
            btnEliminarDeposito.Location = new Point(134, 662);
            btnEliminarDeposito.Name = "btnEliminarDeposito";
            btnEliminarDeposito.Size = new Size(138, 39);
            btnEliminarDeposito.TabIndex = 13;
            btnEliminarDeposito.Text = "Eliminar Deposito";
            btnEliminarDeposito.UseVisualStyleBackColor = true;
            btnEliminarDeposito.Click += btnEliminarDeposito_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(419, 44);
            label1.Name = "label1";
            label1.Size = new Size(172, 37);
            label1.TabIndex = 12;
            label1.Text = "Depositos";
            // 
            // btnModificarDeposito
            // 
            btnModificarDeposito.Location = new Point(466, 662);
            btnModificarDeposito.Name = "btnModificarDeposito";
            btnModificarDeposito.Size = new Size(138, 39);
            btnModificarDeposito.TabIndex = 11;
            btnModificarDeposito.Text = "Modificar Deposito";
            btnModificarDeposito.UseVisualStyleBackColor = true;
            btnModificarDeposito.Click += btnModificarDeposito_Click;
            // 
            // btnAgregarEquipo
            // 
            btnAgregarEquipo.Location = new Point(836, 662);
            btnAgregarEquipo.Name = "btnAgregarEquipo";
            btnAgregarEquipo.Size = new Size(138, 39);
            btnAgregarEquipo.TabIndex = 10;
            btnAgregarEquipo.Text = "Agregar Deposito";
            btnAgregarEquipo.UseVisualStyleBackColor = true;
            btnAgregarEquipo.Click += btnAgregarDeposito_Click;
            // 
            // dgvDepositos
            // 
            dgvDepositos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDepositos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDepositos.Location = new Point(30, 127);
            dgvDepositos.Name = "dgvDepositos";
            dgvDepositos.Size = new Size(1027, 411);
            dgvDepositos.TabIndex = 9;
            dgvDepositos.DoubleClick += dgvDepositos_DoubleClick;
            // 
            // FrmDepositos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1088, 796);
            Controls.Add(btnEliminarDeposito);
            Controls.Add(label1);
            Controls.Add(btnModificarDeposito);
            Controls.Add(btnAgregarEquipo);
            Controls.Add(dgvDepositos);
            Name = "FrmDepositos";
            Text = "FrmDepositos";
            ((System.ComponentModel.ISupportInitialize)dgvDepositos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }



        #endregion

        private Button btnEliminarDeposito;
        private Label label1;
        private Button btnModificarDeposito;
        private Button btnAgregarEquipo;
        private DataGridView dgvDepositos;
    }
}