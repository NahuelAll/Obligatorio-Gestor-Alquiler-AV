namespace AVManager.Desktop.Equipos
{
    partial class FrmModificarEquipo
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
            cbxGrupo = new ComboBox();
            label10 = new Label();
            cbxDeposito = new ComboBox();
            label9 = new Label();
            label5 = new Label();
            tbxNroSerie = new TextBox();
            label4 = new Label();
            label7 = new Label();
            label6 = new Label();
            label8 = new Label();
            label3 = new Label();
            label2 = new Label();
            cbxEstado = new ComboBox();
            numAnio = new NumericUpDown();
            cbxTipo = new ComboBox();
            tbxMarca = new TextBox();
            tbxModelo = new TextBox();
            tbxNombre = new TextBox();
            btnCerrar = new Button();
            btnModificar = new Button();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)numAnio).BeginInit();
            SuspendLayout();
            // 
            // cbxGrupo
            // 
            cbxGrupo.FormattingEnabled = true;
            cbxGrupo.Location = new Point(268, 402);
            cbxGrupo.Name = "cbxGrupo";
            cbxGrupo.Size = new Size(182, 23);
            cbxGrupo.TabIndex = 48;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label10.ForeColor = Color.AliceBlue;
            label10.Location = new Point(268, 378);
            label10.Name = "label10";
            label10.Size = new Size(57, 21);
            label10.TabIndex = 47;
            label10.Text = "Grupo";
            // 
            // cbxDeposito
            // 
            cbxDeposito.FormattingEnabled = true;
            cbxDeposito.Location = new Point(38, 402);
            cbxDeposito.Name = "cbxDeposito";
            cbxDeposito.Size = new Size(182, 23);
            cbxDeposito.TabIndex = 46;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label9.ForeColor = Color.AliceBlue;
            label9.Location = new Point(38, 378);
            label9.Name = "label9";
            label9.Size = new Size(79, 21);
            label9.TabIndex = 45;
            label9.Text = "Deposito";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label5.ForeColor = Color.AliceBlue;
            label5.Location = new Point(38, 92);
            label5.Name = "label5";
            label5.Size = new Size(108, 21);
            label5.TabIndex = 44;
            label5.Text = "Nro. de Serie";
            // 
            // tbxNroSerie
            // 
            tbxNroSerie.Location = new Point(38, 116);
            tbxNroSerie.Name = "tbxNroSerie";
            tbxNroSerie.Size = new Size(412, 23);
            tbxNroSerie.TabIndex = 43;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label4.ForeColor = Color.AliceBlue;
            label4.Location = new Point(268, 314);
            label4.Name = "label4";
            label4.Size = new Size(44, 21);
            label4.TabIndex = 42;
            label4.Text = "Tipo";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label7.ForeColor = Color.AliceBlue;
            label7.Location = new Point(268, 159);
            label7.Name = "label7";
            label7.Size = new Size(57, 21);
            label7.TabIndex = 41;
            label7.Text = "Marca";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label6.ForeColor = Color.AliceBlue;
            label6.Location = new Point(38, 315);
            label6.Name = "label6";
            label6.Size = new Size(61, 21);
            label6.TabIndex = 40;
            label6.Text = "Estado";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label8.ForeColor = Color.AliceBlue;
            label8.Location = new Point(268, 238);
            label8.Name = "label8";
            label8.Size = new Size(41, 21);
            label8.TabIndex = 39;
            label8.Text = "Año";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label3.ForeColor = Color.AliceBlue;
            label3.Location = new Point(38, 235);
            label3.Name = "label3";
            label3.Size = new Size(69, 21);
            label3.TabIndex = 38;
            label3.Text = "Modelo";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label2.ForeColor = Color.AliceBlue;
            label2.Location = new Point(38, 159);
            label2.Name = "label2";
            label2.Size = new Size(73, 21);
            label2.TabIndex = 37;
            label2.Text = "Nombre";
            // 
            // cbxEstado
            // 
            cbxEstado.FormattingEnabled = true;
            cbxEstado.Location = new Point(38, 338);
            cbxEstado.Name = "cbxEstado";
            cbxEstado.Size = new Size(182, 23);
            cbxEstado.TabIndex = 36;
            // 
            // numAnio
            // 
            numAnio.Location = new Point(268, 262);
            numAnio.Maximum = new decimal(new int[] { 3000, 0, 0, 0 });
            numAnio.Minimum = new decimal(new int[] { 1900, 0, 0, 0 });
            numAnio.Name = "numAnio";
            numAnio.Size = new Size(182, 23);
            numAnio.TabIndex = 35;
            numAnio.Value = new decimal(new int[] { 1900, 0, 0, 0 });
            // 
            // cbxTipo
            // 
            cbxTipo.FormattingEnabled = true;
            cbxTipo.Location = new Point(268, 338);
            cbxTipo.Name = "cbxTipo";
            cbxTipo.Size = new Size(182, 23);
            cbxTipo.TabIndex = 34;
            // 
            // tbxMarca
            // 
            tbxMarca.Location = new Point(268, 183);
            tbxMarca.Name = "tbxMarca";
            tbxMarca.Size = new Size(182, 23);
            tbxMarca.TabIndex = 33;
            // 
            // tbxModelo
            // 
            tbxModelo.Location = new Point(38, 259);
            tbxModelo.Name = "tbxModelo";
            tbxModelo.Size = new Size(182, 23);
            tbxModelo.TabIndex = 32;
            // 
            // tbxNombre
            // 
            tbxNombre.Location = new Point(38, 183);
            tbxNombre.Name = "tbxNombre";
            tbxNombre.Size = new Size(182, 23);
            tbxNombre.TabIndex = 31;
            // 
            // btnCerrar
            // 
            btnCerrar.Location = new Point(82, 458);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(101, 34);
            btnCerrar.TabIndex = 30;
            btnCerrar.Text = "Cerrar";
            btnCerrar.UseVisualStyleBackColor = true;
            btnCerrar.Click += btnCerrar_Click;
            // 
            // btnModificar
            // 
            btnModificar.Location = new Point(313, 458);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(101, 34);
            btnModificar.TabIndex = 29;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = true;
            btnModificar.Click += btnModificar_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.AliceBlue;
            label1.Location = new Point(149, 39);
            label1.Name = "label1";
            label1.Size = new Size(211, 29);
            label1.TabIndex = 28;
            label1.Text = "Modificar Equipo";
            // 
            // FrmModificarEquipo
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkSlateGray;
            ClientSize = new Size(488, 531);
            Controls.Add(cbxGrupo);
            Controls.Add(label10);
            Controls.Add(cbxDeposito);
            Controls.Add(label9);
            Controls.Add(label5);
            Controls.Add(tbxNroSerie);
            Controls.Add(label4);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label8);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(cbxEstado);
            Controls.Add(numAnio);
            Controls.Add(cbxTipo);
            Controls.Add(tbxMarca);
            Controls.Add(tbxModelo);
            Controls.Add(tbxNombre);
            Controls.Add(btnCerrar);
            Controls.Add(btnModificar);
            Controls.Add(label1);
            Name = "FrmModificarEquipo";
            Text = "FrmModificarEquipo";
            ((System.ComponentModel.ISupportInitialize)numAnio).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cbxGrupo;
        private Label label10;
        private ComboBox cbxDeposito;
        private Label label9;
        private Label label5;
        private TextBox tbxNroSerie;
        private Label label4;
        private Label label7;
        private Label label6;
        private Label label8;
        private Label label3;
        private Label label2;
        private ComboBox cbxEstado;
        private NumericUpDown numAnio;
        private ComboBox cbxTipo;
        private TextBox tbxMarca;
        private TextBox tbxModelo;
        private TextBox tbxNombre;
        private Button btnCerrar;
        private Button btnModificar;
        private Label label1;
    }
}