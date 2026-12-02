namespace AVManager.Desktop.Pago
{
    partial class FrmAgregarPagos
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
            button2 = new Button();
            button1 = new Button();
            label5 = new Label();
            textBox5 = new TextBox();
            label4 = new Label();
            textBox4 = new TextBox();
            label3 = new Label();
            textBox3 = new TextBox();
            label1 = new Label();
            textBox2 = new TextBox();
            label2 = new Label();
            textBox1 = new TextBox();
            SuspendLayout();
            // 
            // button2
            // 
            button2.Location = new Point(86, 374);
            button2.Name = "button2";
            button2.Size = new Size(101, 35);
            button2.TabIndex = 28;
            button2.Text = "Cerrar";
            button2.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.Location = new Point(237, 374);
            button1.Name = "button1";
            button1.Size = new Size(101, 35);
            button1.TabIndex = 27;
            button1.Text = "Agregar";
            button1.UseVisualStyleBackColor = true;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label5.ForeColor = Color.AliceBlue;
            label5.Location = new Point(86, 293);
            label5.Name = "label5";
            label5.Size = new Size(75, 21);
            label5.TabIndex = 26;
            label5.Text = "Apellido";
            // 
            // textBox5
            // 
            textBox5.Location = new Point(86, 317);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(252, 23);
            textBox5.TabIndex = 25;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label4.ForeColor = Color.AliceBlue;
            label4.Location = new Point(86, 220);
            label4.Name = "label4";
            label4.Size = new Size(73, 21);
            label4.TabIndex = 24;
            label4.Text = "Nombre";
            // 
            // textBox4
            // 
            textBox4.Location = new Point(86, 244);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(252, 23);
            textBox4.TabIndex = 23;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label3.ForeColor = Color.AliceBlue;
            label3.Location = new Point(86, 94);
            label3.Name = "label3";
            label3.Size = new Size(141, 21);
            label3.TabIndex = 22;
            label3.Text = "Cedula identidad";
            // 
            // textBox3
            // 
            textBox3.Location = new Point(86, 118);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(252, 23);
            textBox3.TabIndex = 21;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label1.ForeColor = Color.AliceBlue;
            label1.Location = new Point(86, 153);
            label1.Name = "label1";
            label1.Size = new Size(77, 21);
            label1.TabIndex = 20;
            label1.Text = "Telefono";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(86, 177);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(252, 23);
            textBox2.TabIndex = 19;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label2.ForeColor = Color.AliceBlue;
            label2.Location = new Point(86, 27);
            label2.Name = "label2";
            label2.Size = new Size(61, 21);
            label2.TabIndex = 18;
            label2.Text = "Monto";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(86, 51);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(252, 23);
            textBox1.TabIndex = 17;
            // 
            // FrmAgregarPagos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkSlateGray;
            ClientSize = new Size(420, 450);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(label5);
            Controls.Add(textBox5);
            Controls.Add(label4);
            Controls.Add(textBox4);
            Controls.Add(label3);
            Controls.Add(textBox3);
            Controls.Add(label1);
            Controls.Add(textBox2);
            Controls.Add(label2);
            Controls.Add(textBox1);
            Name = "FrmAgregarPagos";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Agregar Pago";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button2;
        private Button button1;
        private Label label5;
        private TextBox textBox5;
        private Label label4;
        private TextBox textBox4;
        private Label label3;
        private TextBox textBox3;
        private Label label1;
        private TextBox textBox2;
        private Label label2;
        private TextBox textBox1;
    }
}