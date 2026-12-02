namespace AVManager.Desktop
{
    partial class FrmPagos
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
            button3 = new Button();
            btnAgregarEvento = new Button();
            button2 = new Button();
            label1 = new Label();
            dataGridView1 = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // button3
            // 
            button3.Location = new Point(123, 662);
            button3.Name = "button3";
            button3.Size = new Size(138, 39);
            button3.TabIndex = 17;
            button3.Text = "Buscar Pago";
            button3.UseVisualStyleBackColor = true;
            // 
            // btnAgregarEvento
            // 
            btnAgregarEvento.Location = new Point(836, 662);
            btnAgregarEvento.Name = "btnAgregarEvento";
            btnAgregarEvento.Size = new Size(138, 39);
            btnAgregarEvento.TabIndex = 16;
            btnAgregarEvento.Text = "Agregar Pago";
            btnAgregarEvento.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Location = new Point(466, 662);
            button2.Name = "button2";
            button2.Size = new Size(138, 39);
            button2.TabIndex = 15;
            button2.Text = "Modificar Pago";
            button2.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(460, 48);
            label1.Name = "label1";
            label1.Size = new Size(111, 37);
            label1.TabIndex = 14;
            label1.Text = "Pagos";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(30, 127);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(1027, 411);
            dataGridView1.TabIndex = 13;
            // 
            // FrmPagos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1088, 796);
            Controls.Add(button3);
            Controls.Add(btnAgregarEvento);
            Controls.Add(button2);
            Controls.Add(label1);
            Controls.Add(dataGridView1);
            Name = "FrmPagos";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button3;
        private Button btnAgregarEvento;
        private Button button2;
        private Label label1;
        private DataGridView dataGridView1;
    }
}