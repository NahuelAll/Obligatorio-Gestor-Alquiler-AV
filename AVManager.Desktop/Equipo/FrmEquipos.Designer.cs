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
            dataGridView1 = new DataGridView();
            btnAgregarEquipo = new Button();
            button2 = new Button();
            label1 = new Label();
            button3 = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(30, 127);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(1027, 411);
            dataGridView1.TabIndex = 0;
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
            // button2
            // 
            button2.Location = new Point(466, 662);
            button2.Name = "button2";
            button2.Size = new Size(138, 39);
            button2.TabIndex = 2;
            button2.Text = "Modificar Equipo";
            button2.UseVisualStyleBackColor = true;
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
            // button3
            // 
            button3.Location = new Point(134, 662);
            button3.Name = "button3";
            button3.Size = new Size(138, 39);
            button3.TabIndex = 8;
            button3.Text = "Modificar Equipo";
            button3.UseVisualStyleBackColor = true;
            // 
            // FrmEquipo
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1088, 796);
            Controls.Add(button3);
            Controls.Add(label1);
            Controls.Add(button2);
            Controls.Add(btnAgregarEquipo);
            Controls.Add(dataGridView1);
            Name = "FrmEquipo";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Button btnAgregarEquipo;
        private Button button2;
        private Label label1;
        private Button button3;
    }
}