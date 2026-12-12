namespace AVManager.Desktop.Equipos
{
    partial class FrmAgregarEquipo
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
            label1 = new Label();
            btnAgregar = new Button();
            btnCerrar = new Button();
            tbxNombre = new TextBox();
            tbxModelo = new TextBox();
            tbxMarca = new TextBox();
            cbxTipo = new ComboBox();
            numAnio = new NumericUpDown();
            cbxEstado = new ComboBox();
            label2 = new Label();
            label3 = new Label();
            label8 = new Label();
            label6 = new Label();
            label7 = new Label();
            label4 = new Label();
            label5 = new Label();
            tbxNroSerie = new TextBox();
            label9 = new Label();
            cbxDeposito = new ComboBox();
            cbxGrupo = new ComboBox();
            label10 = new Label();
            ((System.ComponentModel.ISupportInitialize)numAnio).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.AliceBlue;
            label1.Location = new Point(143, 21);
            label1.Name = "label1";
            label1.Size = new Size(194, 29);
            label1.TabIndex = 0;
            label1.Text = "Agregar Equipo";
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(307, 440);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(101, 34);
            btnAgregar.TabIndex = 1;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnCerrar
            // 
            btnCerrar.Location = new Point(76, 440);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(101, 34);
            btnCerrar.TabIndex = 2;
            btnCerrar.Text = "Cerrar";
            btnCerrar.UseVisualStyleBackColor = true;
            btnCerrar.Click += btnCerrar_Click;
            // 
            // tbxNombre
            // 
            tbxNombre.Location = new Point(32, 165);
            tbxNombre.Name = "tbxNombre";
            tbxNombre.Size = new Size(182, 23);
            tbxNombre.TabIndex = 3;
            // 
            // tbxModelo
            // 
            tbxModelo.Location = new Point(32, 241);
            tbxModelo.Name = "tbxModelo";
            tbxModelo.Size = new Size(182, 23);
            tbxModelo.TabIndex = 5;
            // 
            // tbxMarca
            // 
            tbxMarca.Location = new Point(262, 165);
            tbxMarca.Name = "tbxMarca";
            tbxMarca.Size = new Size(182, 23);
            tbxMarca.TabIndex = 7;
            // 
            // cbxTipo
            // 
            cbxTipo.FormattingEnabled = true;
            cbxTipo.Location = new Point(262, 320);
            cbxTipo.Name = "cbxTipo";
            cbxTipo.Size = new Size(182, 23);
            cbxTipo.TabIndex = 9;
            // 
            // numAnio
            // 
            numAnio.Location = new Point(262, 244);
            numAnio.Maximum = new decimal(new int[] { 3000, 0, 0, 0 });
            numAnio.Minimum = new decimal(new int[] { 1900, 0, 0, 0 });
            numAnio.Name = "numAnio";
            numAnio.Size = new Size(182, 23);
            numAnio.TabIndex = 10;
            numAnio.Value = new decimal(new int[] { 1900, 0, 0, 0 });
            // 
            // cbxEstado
            // 
            cbxEstado.FormattingEnabled = true;
            cbxEstado.Location = new Point(32, 320);
            cbxEstado.Name = "cbxEstado";
            cbxEstado.Size = new Size(182, 23);
            cbxEstado.TabIndex = 13;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label2.ForeColor = Color.AliceBlue;
            label2.Location = new Point(32, 141);
            label2.Name = "label2";
            label2.Size = new Size(73, 21);
            label2.TabIndex = 15;
            label2.Text = "Nombre";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label3.ForeColor = Color.AliceBlue;
            label3.Location = new Point(32, 217);
            label3.Name = "label3";
            label3.Size = new Size(69, 21);
            label3.TabIndex = 16;
            label3.Text = "Modelo";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label8.ForeColor = Color.AliceBlue;
            label8.Location = new Point(262, 220);
            label8.Name = "label8";
            label8.Size = new Size(41, 21);
            label8.TabIndex = 17;
            label8.Text = "Año";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label6.ForeColor = Color.AliceBlue;
            label6.Location = new Point(32, 297);
            label6.Name = "label6";
            label6.Size = new Size(61, 21);
            label6.TabIndex = 18;
            label6.Text = "Estado";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label7.ForeColor = Color.AliceBlue;
            label7.Location = new Point(262, 141);
            label7.Name = "label7";
            label7.Size = new Size(57, 21);
            label7.TabIndex = 19;
            label7.Text = "Marca";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label4.ForeColor = Color.AliceBlue;
            label4.Location = new Point(262, 296);
            label4.Name = "label4";
            label4.Size = new Size(44, 21);
            label4.TabIndex = 20;
            label4.Text = "Tipo";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label5.ForeColor = Color.AliceBlue;
            label5.Location = new Point(32, 74);
            label5.Name = "label5";
            label5.Size = new Size(108, 21);
            label5.TabIndex = 22;
            label5.Text = "Nro. de Serie";
            // 
            // tbxNroSerie
            // 
            tbxNroSerie.Location = new Point(32, 98);
            tbxNroSerie.Name = "tbxNroSerie";
            tbxNroSerie.Size = new Size(412, 23);
            tbxNroSerie.TabIndex = 21;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label9.ForeColor = Color.AliceBlue;
            label9.Location = new Point(32, 360);
            label9.Name = "label9";
            label9.Size = new Size(79, 21);
            label9.TabIndex = 24;
            label9.Text = "Deposito";
            // 
            // cbxDeposito
            // 
            cbxDeposito.FormattingEnabled = true;
            cbxDeposito.Location = new Point(32, 384);
            cbxDeposito.Name = "cbxDeposito";
            cbxDeposito.Size = new Size(182, 23);
            cbxDeposito.TabIndex = 25;
            // 
            // cbxGrupo
            // 
            cbxGrupo.FormattingEnabled = true;
            cbxGrupo.Location = new Point(262, 384);
            cbxGrupo.Name = "cbxGrupo";
            cbxGrupo.Size = new Size(182, 23);
            cbxGrupo.TabIndex = 27;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label10.ForeColor = Color.AliceBlue;
            label10.Location = new Point(262, 360);
            label10.Name = "label10";
            label10.Size = new Size(57, 21);
            label10.TabIndex = 26;
            label10.Text = "Grupo";
            // 
            // FrmAgregarEquipo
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
            Controls.Add(btnAgregar);
            Controls.Add(label1);
            Name = "FrmAgregarEquipo";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Agregar Equipo";
            ((System.ComponentModel.ISupportInitialize)numAnio).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnAgregar;
        private Button btnCerrar;
        private TextBox tbxNombre;
        private TextBox tbxModelo;
        private TextBox tbxMarca;
        private ComboBox cbxTipo;
        private NumericUpDown numAnio;
        private ComboBox cbxEstado;
        private Label label2;
        private Label label3;
        private Label label8;
        private Label label6;
        private Label label7;
        private Label label4;
        private Label label5;
        private TextBox tbxNroSerie;
        private Label label9;
        private ComboBox cbxDeposito;
        private ComboBox cbxGrupo;
        private Label label10;
    }
}