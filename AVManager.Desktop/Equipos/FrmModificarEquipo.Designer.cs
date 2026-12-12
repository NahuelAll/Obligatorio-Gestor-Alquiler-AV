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
            lblGrupo = new Label();
            cbxDeposito = new ComboBox();
            lblDeposito = new Label();
            lblNroSerie = new Label();
            tbxNroSerie = new TextBox();
            lblTipo = new Label();
            lblMarca = new Label();
            lblEstado = new Label();
            lblAnio = new Label();
            lblModelo = new Label();
            lblNombre = new Label();
            cbxEstado = new ComboBox();
            numAnio = new NumericUpDown();
            cbxTipo = new ComboBox();
            tbxMarca = new TextBox();
            tbxModelo = new TextBox();
            tbxNombre = new TextBox();
            btnCerrar = new Button();
            btnModificar = new Button();
            lblTitulo = new Label();
            nudCantidadTotal = new NumericUpDown();
            lblCantidadTotal = new Label();
            nudPrecio = new NumericUpDown();
            lblPrecio = new Label();
            ((System.ComponentModel.ISupportInitialize)numAnio).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudCantidadTotal).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudPrecio).BeginInit();
            SuspendLayout();
            // 
            // cbxGrupo
            // 
            cbxGrupo.FormattingEnabled = true;
            cbxGrupo.Location = new Point(268, 382);
            cbxGrupo.Name = "cbxGrupo";
            cbxGrupo.Size = new Size(182, 23);
            cbxGrupo.TabIndex = 21;
            cbxGrupo.SelectedIndexChanged += cbxGrupo_SelectedIndexChanged;
            // 
            // lblGrupo
            // 
            lblGrupo.AutoSize = true;
            lblGrupo.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblGrupo.ForeColor = Color.AliceBlue;
            lblGrupo.Location = new Point(268, 358);
            lblGrupo.Name = "lblGrupo";
            lblGrupo.Size = new Size(57, 21);
            lblGrupo.TabIndex = 20;
            lblGrupo.Text = "Grupo";
            // 
            // cbxDeposito
            // 
            cbxDeposito.FormattingEnabled = true;
            cbxDeposito.Location = new Point(38, 382);
            cbxDeposito.Name = "cbxDeposito";
            cbxDeposito.Size = new Size(197, 23);
            cbxDeposito.TabIndex = 19;
            // 
            // lblDeposito
            // 
            lblDeposito.AutoSize = true;
            lblDeposito.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblDeposito.ForeColor = Color.AliceBlue;
            lblDeposito.Location = new Point(38, 358);
            lblDeposito.Name = "lblDeposito";
            lblDeposito.Size = new Size(79, 21);
            lblDeposito.TabIndex = 18;
            lblDeposito.Text = "Deposito";
            // 
            // lblNroSerie
            // 
            lblNroSerie.AutoSize = true;
            lblNroSerie.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblNroSerie.ForeColor = Color.AliceBlue;
            lblNroSerie.Location = new Point(38, 92);
            lblNroSerie.Name = "lblNroSerie";
            lblNroSerie.Size = new Size(108, 21);
            lblNroSerie.TabIndex = 2;
            lblNroSerie.Text = "Nro. de Serie";
            // 
            // tbxNroSerie
            // 
            tbxNroSerie.Location = new Point(38, 116);
            tbxNroSerie.Name = "tbxNroSerie";
            tbxNroSerie.Size = new Size(197, 23);
            tbxNroSerie.TabIndex = 3;
            // 
            // lblTipo
            // 
            lblTipo.AutoSize = true;
            lblTipo.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTipo.ForeColor = Color.AliceBlue;
            lblTipo.Location = new Point(268, 295);
            lblTipo.Name = "lblTipo";
            lblTipo.Size = new Size(44, 21);
            lblTipo.TabIndex = 16;
            lblTipo.Text = "Tipo";
            // 
            // lblMarca
            // 
            lblMarca.AutoSize = true;
            lblMarca.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblMarca.ForeColor = Color.AliceBlue;
            lblMarca.Location = new Point(268, 92);
            lblMarca.Name = "lblMarca";
            lblMarca.Size = new Size(57, 21);
            lblMarca.TabIndex = 6;
            lblMarca.Text = "Marca";
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblEstado.ForeColor = Color.AliceBlue;
            lblEstado.Location = new Point(38, 295);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(61, 21);
            lblEstado.TabIndex = 14;
            lblEstado.Text = "Estado";
            // 
            // lblAnio
            // 
            lblAnio.AutoSize = true;
            lblAnio.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblAnio.ForeColor = Color.AliceBlue;
            lblAnio.Location = new Point(268, 159);
            lblAnio.Name = "lblAnio";
            lblAnio.Size = new Size(41, 21);
            lblAnio.TabIndex = 10;
            lblAnio.Text = "Año";
            // 
            // lblModelo
            // 
            lblModelo.AutoSize = true;
            lblModelo.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblModelo.ForeColor = Color.AliceBlue;
            lblModelo.Location = new Point(38, 227);
            lblModelo.Name = "lblModelo";
            lblModelo.Size = new Size(69, 21);
            lblModelo.TabIndex = 8;
            lblModelo.Text = "Modelo";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblNombre.ForeColor = Color.AliceBlue;
            lblNombre.Location = new Point(38, 159);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(73, 21);
            lblNombre.TabIndex = 4;
            lblNombre.Text = "Nombre";
            // 
            // cbxEstado
            // 
            cbxEstado.FormattingEnabled = true;
            cbxEstado.Location = new Point(38, 318);
            cbxEstado.Name = "cbxEstado";
            cbxEstado.Size = new Size(197, 23);
            cbxEstado.TabIndex = 15;
            // 
            // numAnio
            // 
            numAnio.Location = new Point(268, 183);
            numAnio.Maximum = new decimal(new int[] { 3000, 0, 0, 0 });
            numAnio.Minimum = new decimal(new int[] { 1900, 0, 0, 0 });
            numAnio.Name = "numAnio";
            numAnio.Size = new Size(182, 23);
            numAnio.TabIndex = 11;
            numAnio.Value = new decimal(new int[] { 1900, 0, 0, 0 });
            // 
            // cbxTipo
            // 
            cbxTipo.FormattingEnabled = true;
            cbxTipo.Location = new Point(268, 319);
            cbxTipo.Name = "cbxTipo";
            cbxTipo.Size = new Size(182, 23);
            cbxTipo.TabIndex = 17;
            // 
            // tbxMarca
            // 
            tbxMarca.Location = new Point(268, 116);
            tbxMarca.Name = "tbxMarca";
            tbxMarca.Size = new Size(182, 23);
            tbxMarca.TabIndex = 7;
            // 
            // tbxModelo
            // 
            tbxModelo.Location = new Point(38, 251);
            tbxModelo.Name = "tbxModelo";
            tbxModelo.Size = new Size(197, 23);
            tbxModelo.TabIndex = 9;
            // 
            // tbxNombre
            // 
            tbxNombre.Location = new Point(38, 183);
            tbxNombre.Name = "tbxNombre";
            tbxNombre.Size = new Size(197, 23);
            tbxNombre.TabIndex = 5;
            // 
            // btnCerrar
            // 
            btnCerrar.Location = new Point(86, 507);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(101, 34);
            btnCerrar.TabIndex = 25;
            btnCerrar.Text = "Cerrar";
            btnCerrar.UseVisualStyleBackColor = true;
            btnCerrar.Click += btnCerrar_Click;
            // 
            // btnModificar
            // 
            btnModificar.Location = new Point(304, 507);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(101, 34);
            btnModificar.TabIndex = 24;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = true;
            btnModificar.Click += btnModificar_Click;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Arial", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = Color.AliceBlue;
            lblTitulo.Location = new Point(149, 39);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(211, 29);
            lblTitulo.TabIndex = 1;
            lblTitulo.Text = "Modificar Equipo";
            // 
            // nudCantidadTotal
            // 
            nudCantidadTotal.Location = new Point(268, 251);
            nudCantidadTotal.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudCantidadTotal.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudCantidadTotal.Name = "nudCantidadTotal";
            nudCantidadTotal.Size = new Size(182, 23);
            nudCantidadTotal.TabIndex = 13;
            nudCantidadTotal.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblCantidadTotal
            // 
            lblCantidadTotal.AutoSize = true;
            lblCantidadTotal.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblCantidadTotal.ForeColor = Color.AliceBlue;
            lblCantidadTotal.Location = new Point(268, 227);
            lblCantidadTotal.Name = "lblCantidadTotal";
            lblCantidadTotal.Size = new Size(121, 21);
            lblCantidadTotal.TabIndex = 12;
            lblCantidadTotal.Text = "Cantidad Total";
            // 
            // nudPrecio
            // 
            nudPrecio.DecimalPlaces = 2;
            nudPrecio.Location = new Point(38, 445);
            nudPrecio.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudPrecio.Name = "nudPrecio";
            nudPrecio.Size = new Size(197, 23);
            nudPrecio.TabIndex = 23;
            nudPrecio.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblPrecio
            // 
            lblPrecio.AutoSize = true;
            lblPrecio.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblPrecio.ForeColor = Color.AliceBlue;
            lblPrecio.Location = new Point(38, 421);
            lblPrecio.Name = "lblPrecio";
            lblPrecio.Size = new Size(58, 21);
            lblPrecio.TabIndex = 22;
            lblPrecio.Text = "Precio";
            // 
            // FrmModificarEquipo
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkSlateGray;
            ClientSize = new Size(488, 574);
            Controls.Add(nudPrecio);
            Controls.Add(lblPrecio);
            Controls.Add(nudCantidadTotal);
            Controls.Add(lblCantidadTotal);
            Controls.Add(cbxGrupo);
            Controls.Add(lblGrupo);
            Controls.Add(cbxDeposito);
            Controls.Add(lblDeposito);
            Controls.Add(lblNroSerie);
            Controls.Add(tbxNroSerie);
            Controls.Add(lblTipo);
            Controls.Add(lblMarca);
            Controls.Add(lblEstado);
            Controls.Add(lblAnio);
            Controls.Add(lblModelo);
            Controls.Add(lblNombre);
            Controls.Add(cbxEstado);
            Controls.Add(numAnio);
            Controls.Add(cbxTipo);
            Controls.Add(tbxMarca);
            Controls.Add(tbxModelo);
            Controls.Add(tbxNombre);
            Controls.Add(btnCerrar);
            Controls.Add(btnModificar);
            Controls.Add(lblTitulo);
            Name = "FrmModificarEquipo";
            Text = "FrmModificarEquipo";
            ((System.ComponentModel.ISupportInitialize)numAnio).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudCantidadTotal).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudPrecio).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cbxGrupo;
        private Label lblGrupo;
        private ComboBox cbxDeposito;
        private Label lblDeposito;
        private Label lblNroSerie;
        private TextBox tbxNroSerie;
        private Label lblTipo;
        private Label lblMarca;
        private Label lblEstado;
        private Label lblAnio;
        private Label lblModelo;
        private Label lblNombre;
        private ComboBox cbxEstado;
        private NumericUpDown numAnio;
        private ComboBox cbxTipo;
        private TextBox tbxMarca;
        private TextBox tbxModelo;
        private TextBox tbxNombre;
        private Button btnCerrar;
        private Button btnModificar;
        private Label lblTitulo;
        private NumericUpDown nudCantidadTotal;
        private Label lblCantidadTotal;
        private NumericUpDown nudPrecio;
        private Label lblPrecio;
    }
}