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
            ((System.ComponentModel.ISupportInitialize)nudCantidad).BeginInit();
            SuspendLayout();
            // 
            // nudCantidad
            // 
            nudCantidad.Location = new Point(73, 330);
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
            lblCantidad.Location = new Point(73, 308);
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
            lblCliente.Location = new Point(73, 93);
            lblCliente.Name = "lblCliente";
            lblCliente.Size = new Size(62, 19);
            lblCliente.TabIndex = 2;
            lblCliente.Text = "Cliente";
            // 
            // btnAgregar
            // 
            btnAgregar.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            btnAgregar.Location = new Point(240, 402);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(91, 35);
            btnAgregar.TabIndex = 12;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            // 
            // btnCancelar
            // 
            btnCancelar.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            btnCancelar.Location = new Point(110, 402);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(91, 35);
            btnCancelar.TabIndex = 13;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            // 
            // cbxEvento
            // 
            cbxEvento.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxEvento.FormattingEnabled = true;
            cbxEvento.Location = new Point(73, 167);
            cbxEvento.Name = "cbxEvento";
            cbxEvento.Size = new Size(302, 23);
            cbxEvento.TabIndex = 5;
            // 
            // lblEvento
            // 
            lblEvento.AutoSize = true;
            lblEvento.Font = new Font("Arial", 12F, FontStyle.Bold);
            lblEvento.ForeColor = Color.AliceBlue;
            lblEvento.Location = new Point(73, 143);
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
            lblTitulo.Location = new Point(110, 22);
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
            cbxCliente.Location = new Point(73, 115);
            cbxCliente.Name = "cbxCliente";
            cbxCliente.Size = new Size(302, 23);
            cbxCliente.TabIndex = 3;
            // 
            // cbxEquipo
            // 
            cbxEquipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxEquipo.FormattingEnabled = true;
            cbxEquipo.Location = new Point(73, 225);
            cbxEquipo.Name = "cbxEquipo";
            cbxEquipo.Size = new Size(302, 23);
            cbxEquipo.TabIndex = 7;
            // 
            // lblEquipo
            // 
            lblEquipo.AutoSize = true;
            lblEquipo.Font = new Font("Arial", 12F, FontStyle.Bold);
            lblEquipo.ForeColor = Color.AliceBlue;
            lblEquipo.Location = new Point(73, 201);
            lblEquipo.Name = "lblEquipo";
            lblEquipo.Size = new Size(64, 19);
            lblEquipo.TabIndex = 6;
            lblEquipo.Text = "Equipo";
            // 
            // btnAgregarEquipo
            // 
            btnAgregarEquipo.Location = new Point(229, 265);
            btnAgregarEquipo.Name = "btnAgregarEquipo";
            btnAgregarEquipo.Size = new Size(150, 30);
            btnAgregarEquipo.TabIndex = 8;
            btnAgregarEquipo.Text = "Agregar equipo";
            btnAgregarEquipo.UseVisualStyleBackColor = true;
            // 
            // btnQuitarEquipo
            // 
            btnQuitarEquipo.Location = new Point(73, 265);
            btnQuitarEquipo.Name = "btnQuitarEquipo";
            btnQuitarEquipo.Size = new Size(150, 30);
            btnQuitarEquipo.TabIndex = 9;
            btnQuitarEquipo.Text = "Quitar equipo";
            btnQuitarEquipo.UseVisualStyleBackColor = true;
            // 
            // FrmAgregarSolicitud
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkSlateGray;
            ClientSize = new Size(449, 478);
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
    }
}