namespace AVManager.Desktop.Solicitud
{
    partial class FrmAgregarSolicitud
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
            nudCantidad = new NumericUpDown();
            lblCantidad = new Label();
            lblCliente = new Label();
            btnAgregar = new Button();
            btnCancelar = new Button();
            cbxEvento = new ComboBox();
            lblEvento = new Label();
            lblTitulo = new Label();
            cbxCliente = new ComboBox();
            cbxEquipo = new ComboBox();
            lblEquipo = new Label();
            btnAgregarEquipo = new Button();
            btnQuitarEquipo = new Button();
            lstEquipos = new ListBox();
            lblDatosEvento = new Label();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).BeginInit();
            SuspendLayout();
            // 
            // nudCantidad
            // 
            nudCantidad.Location = new Point(75, 361);
            nudCantidad.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            nudCantidad.Name = "nudCantidad";
            nudCantidad.Size = new Size(302, 23);
            nudCantidad.TabIndex = 11;
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.Font = new Font("Arial", 12F, FontStyle.Bold);
            lblCantidad.ForeColor = Color.AliceBlue;
            lblCantidad.Location = new Point(75, 339);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(78, 19);
            lblCantidad.TabIndex = 10;
            lblCantidad.Text = "Cantidad";
            // 
            // lblCliente
            // 
            lblCliente.AutoSize = true;
            lblCliente.Font = new Font("Arial", 12F, FontStyle.Bold);
            lblCliente.ForeColor = Color.AliceBlue;
            lblCliente.Location = new Point(75, 131);
            lblCliente.Name = "lblCliente";
            lblCliente.Size = new Size(62, 19);
            lblCliente.TabIndex = 2;
            lblCliente.Text = "Cliente";
            // 
            // btnAgregar
            // 
            btnAgregar.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            btnAgregar.Location = new Point(255, 420);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(115, 35);
            btnAgregar.TabIndex = 12;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            btnCancelar.Location = new Point(72, 420);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(115, 35);
            btnCancelar.TabIndex = 13;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // cbxEvento
            // 
            cbxEvento.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxEvento.FormattingEnabled = true;
            cbxEvento.Location = new Point(75, 205);
            cbxEvento.Name = "cbxEvento";
            cbxEvento.Size = new Size(302, 23);
            cbxEvento.TabIndex = 5;
            cbxEvento.SelectedIndexChanged += cbxEvento_SelectedIndexChanged;
            // 
            // lblEvento
            // 
            lblEvento.AutoSize = true;
            lblEvento.Font = new Font("Arial", 12F, FontStyle.Bold);
            lblEvento.ForeColor = Color.AliceBlue;
            lblEvento.Location = new Point(75, 181);
            lblEvento.Name = "lblEvento";
            lblEvento.Size = new Size(63, 19);
            lblEvento.TabIndex = 4;
            lblEvento.Text = "Evento";
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Arial", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = Color.AliceBlue;
            lblTitulo.Location = new Point(110, 9);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.RightToLeft = RightToLeft.No;
            lblTitulo.Size = new Size(221, 32);
            lblTitulo.TabIndex = 1;
            lblTitulo.Text = "Nueva Solicitud";
            lblTitulo.TextAlign = ContentAlignment.TopCenter;
            // 
            // cbxCliente
            // 
            cbxCliente.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxCliente.FormattingEnabled = true;
            cbxCliente.Location = new Point(75, 153);
            cbxCliente.Name = "cbxCliente";
            cbxCliente.Size = new Size(302, 23);
            cbxCliente.TabIndex = 3;
            // 
            // cbxEquipo
            // 
            cbxEquipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxEquipo.FormattingEnabled = true;
            cbxEquipo.Location = new Point(75, 263);
            cbxEquipo.Name = "cbxEquipo";
            cbxEquipo.Size = new Size(302, 23);
            cbxEquipo.TabIndex = 7;
            // 
            // lblEquipo
            // 
            lblEquipo.AutoSize = true;
            lblEquipo.Font = new Font("Arial", 12F, FontStyle.Bold);
            lblEquipo.ForeColor = Color.AliceBlue;
            lblEquipo.Location = new Point(75, 239);
            lblEquipo.Name = "lblEquipo";
            lblEquipo.Size = new Size(64, 19);
            lblEquipo.TabIndex = 6;
            lblEquipo.Text = "Equipo";
            // 
            // btnAgregarEquipo
            // 
            btnAgregarEquipo.Location = new Point(231, 303);
            btnAgregarEquipo.Name = "btnAgregarEquipo";
            btnAgregarEquipo.Size = new Size(150, 30);
            btnAgregarEquipo.TabIndex = 8;
            btnAgregarEquipo.Text = "Agregar equipo";
            btnAgregarEquipo.UseVisualStyleBackColor = true;
            btnAgregarEquipo.Click += btnAgregarEquipo_Click;
            // 
            // btnQuitarEquipo
            // 
            btnQuitarEquipo.Location = new Point(75, 303);
            btnQuitarEquipo.Name = "btnQuitarEquipo";
            btnQuitarEquipo.Size = new Size(150, 30);
            btnQuitarEquipo.TabIndex = 9;
            btnQuitarEquipo.Text = "Quitar equipo";
            btnQuitarEquipo.UseVisualStyleBackColor = true;
            btnQuitarEquipo.Click += btnQuitarEquipo_Click;
            // 
            // lstEquipos
            // 
            lstEquipos.FormattingEnabled = true;
            lstEquipos.Location = new Point(75, 59);
            lstEquipos.Name = "lstEquipos";
            lstEquipos.Size = new Size(302, 64);
            lstEquipos.TabIndex = 14;
            // 
            // lblDatosEvento
            // 
            lblDatosEvento.ForeColor = Color.AliceBlue;
            lblDatosEvento.Location = new Point(73, 201);
            lblDatosEvento.Name = "lblDatosEvento";
            lblDatosEvento.Size = new Size(302, 70);
            lblDatosEvento.TabIndex = 5;
            // 
            // FrmAgregarSolicitud
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkSlateGray;
            ClientSize = new Size(449, 478);
            Controls.Add(lstEquipos);
            Controls.Add(btnQuitarEquipo);
            Controls.Add(btnAgregarEquipo);
            Controls.Add(cbxEquipo);
            Controls.Add(lblEquipo);
            Controls.Add(cbxCliente);
            Controls.Add(nudCantidad);
            Controls.Add(lblCantidad);
            Controls.Add(lblCliente);
            Controls.Add(btnAgregar);
            Controls.Add(btnCancelar);
            Controls.Add(cbxEvento);
            Controls.Add(lblEvento);
            Controls.Add(lblTitulo);
            Name = "FrmAgregarSolicitud";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Agregar Solicitud";
            ((System.ComponentModel.ISupportInitialize)nudCantidad).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private NumericUpDown nudCantidad;
        private Label lblCantidad;
        private Label lblCliente;
        private Button btnAgregar;
        private Button btnCancelar;
        private ComboBox cbxEvento;
        private Label lblEvento;
        private Label lblTitulo;
        private ComboBox cbxCliente;
        private ComboBox cbxEquipo;
        private Label lblEquipo;
        private Button btnAgregarEquipo;
        private Button btnQuitarEquipo;
        private Label lblDatosEvento;
        private ListBox lstEquipos;
        private Label label1;
    }
}