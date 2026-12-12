namespace AVManager.Desktop.Evento
{
    partial class FrmEvento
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
            btnEliminarEvento = new Button();
            btnAgregarEvento = new Button();
            btnModificarEvento = new Button();
            label1 = new Label();
            dgvEventos = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvEventos).BeginInit();
            SuspendLayout();
            // 
            // btnEliminarEvento
            // 
            btnEliminarEvento.Location = new Point(123, 662);
            btnEliminarEvento.Name = "btnEliminarEvento";
            btnEliminarEvento.Size = new Size(138, 39);
            btnEliminarEvento.TabIndex = 12;
            btnEliminarEvento.Text = "Eliminar Evento";
            btnEliminarEvento.UseVisualStyleBackColor = true;
            btnEliminarEvento.Click += btnEliminarEvento_Click;
            // 
            // btnAgregarEvento
            // 
            btnAgregarEvento.Location = new Point(836, 662);
            btnAgregarEvento.Name = "btnAgregarEvento";
            btnAgregarEvento.Size = new Size(138, 39);
            btnAgregarEvento.TabIndex = 11;
            btnAgregarEvento.Text = "Agregar Evento";
            btnAgregarEvento.UseVisualStyleBackColor = true;
            btnAgregarEvento.Click += btnAgregarEvento_Click;
            // 
            // btnModificarEvento
            // 
            btnModificarEvento.Location = new Point(466, 662);
            btnModificarEvento.Name = "btnModificarEvento";
            btnModificarEvento.Size = new Size(138, 39);
            btnModificarEvento.TabIndex = 10;
            btnModificarEvento.Text = "Modificar Evento";
            btnModificarEvento.UseVisualStyleBackColor = true;
            btnModificarEvento.Click += btnModificarEvento_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(460, 48);
            label1.Name = "label1";
            label1.Size = new Size(140, 37);
            label1.TabIndex = 9;
            label1.Text = "Eventos";
            // 
            // dgvEventos
            // 
            dgvEventos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEventos.Location = new Point(30, 127);
            dgvEventos.Name = "dgvEventos";
            dgvEventos.Size = new Size(1027, 411);
            dgvEventos.TabIndex = 8;
            // 
            // FrmEvento
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1088, 796);
            Controls.Add(btnEliminarEvento);
            Controls.Add(btnAgregarEvento);
            Controls.Add(btnModificarEvento);
            Controls.Add(label1);
            Controls.Add(dgvEventos);
            Name = "FrmEvento";
            Text = "Eventos";
            ((System.ComponentModel.ISupportInitialize)dgvEventos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }



        #endregion

        private Button btnEliminarEvento;
        private Button btnAgregarEvento;
        private Button btnModificarEvento;
        private Label label1;
        private DataGridView dgvEventos;
    }
}