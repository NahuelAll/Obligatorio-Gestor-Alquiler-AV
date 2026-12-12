namespace AVManager.Desktop
{
    partial class FrmEquipo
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
            dgvEquipos = new DataGridView();
            btnAgregarEquipo = new Button();
            btnModificar = new Button();
            label1 = new Label();
            btnEliminar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvEquipos).BeginInit();
            SuspendLayout();
            // 
            // dgvEquipos
            // 
            dgvEquipos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEquipos.Location = new Point(30, 127);
            dgvEquipos.Name = "dgvEquipos";
            dgvEquipos.Size = new Size(1027, 411);
            dgvEquipos.TabIndex = 0;
            // 
            // btnAgregarEquipo
            // 
            btnAgregarEquipo.Location = new Point(836, 662);
            btnAgregarEquipo.Name = "btnAgregarEquipo";
            btnAgregarEquipo.Size = new Size(138, 39);
            btnAgregarEquipo.TabIndex = 1;
            btnAgregarEquipo.Text = "Agregar Equipo";
            btnAgregarEquipo.UseVisualStyleBackColor = true;
            btnAgregarEquipo.Click += btnAgregarEquipo_Click;
            // 
            // btnModificar
            // 
            btnModificar.Location = new Point(466, 662);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(138, 39);
            btnModificar.TabIndex = 2;
            btnModificar.Text = "Modificar Equipo";
            btnModificar.UseVisualStyleBackColor = true;
            btnModificar.Click += btnModificar_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(419, 44);
            label1.Name = "label1";
            label1.Size = new Size(228, 37);
            label1.TabIndex = 3;
            label1.Text = "Equipamiento";
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(134, 662);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(138, 39);
            btnEliminar.TabIndex = 8;
            btnEliminar.Text = "Eliminar Equipo";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // FrmEquipo
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1088, 796);
            Controls.Add(btnEliminar);
            Controls.Add(label1);
            Controls.Add(btnModificar);
            Controls.Add(btnAgregarEquipo);
            Controls.Add(dgvEquipos);
            Name = "FrmEquipo";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dgvEquipos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvEquipos;
        private Button btnAgregarEquipo;
        private Button btnModificar;
        private Label label1;
        private Button btnEliminar;
    }
}