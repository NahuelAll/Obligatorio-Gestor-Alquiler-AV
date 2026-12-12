namespace AVManager.Desktop
{
    partial class FrmAgregarEvento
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
            lblAgregarEvento = new Label();
            lblTipo = new Label();
            cbxTipo = new ComboBox();
            lblFechaInicio = new Label();
            dtpFechaInicio = new DateTimePicker();
            lblHoraInicio = new Label();
            dtpHoraInicio = new DateTimePicker();
            dtpHoraFin = new DateTimePicker();
            lblHoraFin = new Label();
            dtpFechaFin = new DateTimePicker();
            lblFechaFin = new Label();
            tbxDireccion = new TextBox();
            lblDireccion = new Label();
            btnCancelar = new Button();
            btnAgregar = new Button();
            lblNombre = new Label();
            tbxNombre = new TextBox();
            lblAsistentes = new Label();
            nudAsistentes = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)nudAsistentes).BeginInit();
            SuspendLayout();
            // 
            // lblAgregarEvento
            // 
            lblAgregarEvento.AutoSize = true;
            lblAgregarEvento.Font = new Font("Arial", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAgregarEvento.ForeColor = Color.AliceBlue;
            lblAgregarEvento.Location = new Point(128, 9);
            lblAgregarEvento.Name = "lblAgregarEvento";
            lblAgregarEvento.RightToLeft = RightToLeft.No;
            lblAgregarEvento.Size = new Size(197, 32);
            lblAgregarEvento.TabIndex = 1;
            lblAgregarEvento.Text = "Nuevo Evento";
            lblAgregarEvento.TextAlign = ContentAlignment.TopCenter;
            // 
            // lblTipo
            // 
            lblTipo.AutoSize = true;
            lblTipo.Font = new Font("Arial", 12F, FontStyle.Bold);
            lblTipo.ForeColor = Color.AliceBlue;
            lblTipo.Location = new Point(80, 96);
            lblTipo.Name = "lblTipo";
            lblTipo.Size = new Size(49, 19);
            lblTipo.TabIndex = 4;
            lblTipo.Text = "Tipo:";
            // 
            // cbxTipo
            // 
            cbxTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxTipo.FormattingEnabled = true;
            cbxTipo.Location = new Point(80, 120);
            cbxTipo.Name = "cbxTipo";
            cbxTipo.Size = new Size(302, 23);
            cbxTipo.TabIndex = 5;
            // 
            // lblFechaInicio
            // 
            lblFechaInicio.AutoSize = true;
            lblFechaInicio.Font = new Font("Arial", 12F, FontStyle.Bold);
            lblFechaInicio.ForeColor = Color.AliceBlue;
            lblFechaInicio.Location = new Point(80, 156);
            lblFechaInicio.Name = "lblFechaInicio";
            lblFechaInicio.Size = new Size(130, 19);
            lblFechaInicio.TabIndex = 6;
            lblFechaInicio.Text = "Fecha de inicio:";
            // 
            // dtpFechaInicio
            // 
            dtpFechaInicio.CustomFormat = "dd/MM/yyyy";
            dtpFechaInicio.Format = DateTimePickerFormat.Custom;
            dtpFechaInicio.Location = new Point(80, 180);
            dtpFechaInicio.Name = "dtpFechaInicio";
            dtpFechaInicio.Size = new Size(136, 23);
            dtpFechaInicio.TabIndex = 7;
            // 
            // lblHoraInicio
            // 
            lblHoraInicio.AutoSize = true;
            lblHoraInicio.Font = new Font("Arial", 12F, FontStyle.Bold);
            lblHoraInicio.ForeColor = Color.AliceBlue;
            lblHoraInicio.Location = new Point(80, 219);
            lblHoraInicio.Name = "lblHoraInicio";
            lblHoraInicio.Size = new Size(140, 19);
            lblHoraInicio.TabIndex = 10;
            lblHoraInicio.Text = "Horario de inicio:";
            // 
            // dtpHoraInicio
            // 
            dtpHoraInicio.CustomFormat = "HH:mm";
            dtpHoraInicio.Format = DateTimePickerFormat.Custom;
            dtpHoraInicio.Location = new Point(80, 243);
            dtpHoraInicio.Name = "dtpHoraInicio";
            dtpHoraInicio.ShowUpDown = true;
            dtpHoraInicio.Size = new Size(136, 23);
            dtpHoraInicio.TabIndex = 11;
            dtpHoraInicio.Value = new DateTime(2026, 11, 20, 12, 0, 0, 0);
            // 
            // dtpHoraFin
            // 
            dtpHoraFin.CustomFormat = "HH:mm";
            dtpHoraFin.Format = DateTimePickerFormat.Custom;
            dtpHoraFin.Location = new Point(246, 243);
            dtpHoraFin.Name = "dtpHoraFin";
            dtpHoraFin.ShowUpDown = true;
            dtpHoraFin.Size = new Size(136, 23);
            dtpHoraFin.TabIndex = 13;
            dtpHoraFin.Value = new DateTime(2026, 11, 20, 12, 0, 0, 0);
            // 
            // lblHoraFin
            // 
            lblHoraFin.AutoSize = true;
            lblHoraFin.Font = new Font("Arial", 12F, FontStyle.Bold);
            lblHoraFin.ForeColor = Color.AliceBlue;
            lblHoraFin.Location = new Point(246, 219);
            lblHoraFin.Name = "lblHoraFin";
            lblHoraFin.Size = new Size(108, 19);
            lblHoraFin.TabIndex = 12;
            lblHoraFin.Text = "Horario final:";
            // 
            // dtpFechaFin
            // 
            dtpFechaFin.CustomFormat = "dd/MM/yyyy";
            dtpFechaFin.Format = DateTimePickerFormat.Custom;
            dtpFechaFin.Location = new Point(246, 180);
            dtpFechaFin.Name = "dtpFechaFin";
            dtpFechaFin.Size = new Size(136, 23);
            dtpFechaFin.TabIndex = 9;
            // 
            // lblFechaFin
            // 
            lblFechaFin.AutoSize = true;
            lblFechaFin.Font = new Font("Arial", 12F, FontStyle.Bold);
            lblFechaFin.ForeColor = Color.AliceBlue;
            lblFechaFin.Location = new Point(246, 156);
            lblFechaFin.Name = "lblFechaFin";
            lblFechaFin.Size = new Size(103, 19);
            lblFechaFin.TabIndex = 8;
            lblFechaFin.Text = "Fecha Final:";
            // 
            // tbxDireccion
            // 
            tbxDireccion.Location = new Point(80, 302);
            tbxDireccion.Name = "tbxDireccion";
            tbxDireccion.Size = new Size(302, 23);
            tbxDireccion.TabIndex = 15;
            // 
            // lblDireccion
            // 
            lblDireccion.AutoSize = true;
            lblDireccion.Font = new Font("Arial", 12F, FontStyle.Bold);
            lblDireccion.ForeColor = Color.AliceBlue;
            lblDireccion.Location = new Point(80, 278);
            lblDireccion.Name = "lblDireccion";
            lblDireccion.Size = new Size(88, 19);
            lblDireccion.TabIndex = 14;
            lblDireccion.Text = "Direccion:";
            // 
            // btnCancelar
            // 
            btnCancelar.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            btnCancelar.Location = new Point(92, 410);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(91, 35);
            btnCancelar.TabIndex = 19;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnAgregar
            // 
            btnAgregar.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            btnAgregar.Location = new Point(256, 410);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(91, 35);
            btnAgregar.TabIndex = 18;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Arial", 12F, FontStyle.Bold);
            lblNombre.ForeColor = Color.AliceBlue;
            lblNombre.Location = new Point(80, 46);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(76, 19);
            lblNombre.TabIndex = 2;
            lblNombre.Text = "Nombre:";
            // 
            // tbxNombre
            // 
            tbxNombre.Location = new Point(80, 68);
            tbxNombre.Name = "tbxNombre";
            tbxNombre.Size = new Size(302, 23);
            tbxNombre.TabIndex = 3;
            // 
            // lblAsistentes
            // 
            lblAsistentes.AutoSize = true;
            lblAsistentes.Font = new Font("Arial", 12F, FontStyle.Bold);
            lblAsistentes.ForeColor = Color.AliceBlue;
            lblAsistentes.Location = new Point(80, 338);
            lblAsistentes.Name = "lblAsistentes";
            lblAsistentes.Size = new Size(184, 19);
            lblAsistentes.TabIndex = 16;
            lblAsistentes.Text = "Cantidad de Asistentes";
            // 
            // nudAsistentes
            // 
            nudAsistentes.Location = new Point(80, 360);
            nudAsistentes.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            nudAsistentes.Name = "nudAsistentes";
            nudAsistentes.Size = new Size(302, 23);
            nudAsistentes.TabIndex = 17;
            // 
            // FrmAgregarEvento
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkSlateGray;
            ClientSize = new Size(449, 478);
            Controls.Add(nudAsistentes);
            Controls.Add(lblAsistentes);
            Controls.Add(tbxNombre);
            Controls.Add(lblNombre);
            Controls.Add(btnAgregar);
            Controls.Add(btnCancelar);
            Controls.Add(lblDireccion);
            Controls.Add(tbxDireccion);
            Controls.Add(dtpHoraFin);
            Controls.Add(lblHoraFin);
            Controls.Add(dtpFechaFin);
            Controls.Add(lblFechaFin);
            Controls.Add(dtpHoraInicio);
            Controls.Add(lblHoraInicio);
            Controls.Add(dtpFechaInicio);
            Controls.Add(lblFechaInicio);
            Controls.Add(cbxTipo);
            Controls.Add(lblTipo);
            Controls.Add(lblAgregarEvento);
            Name = "FrmAgregarEvento";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Agregar Evento";
            ((System.ComponentModel.ISupportInitialize)nudAsistentes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblAgregarEvento;
        private Label lblTipo;
        private ComboBox cbxTipo;
        private Label lblFechaInicio;
        private DateTimePicker dtpFechaInicio;
        private Label lblHoraInicio;
        private DateTimePicker dtpHoraInicio;
        private DateTimePicker dtpHoraFin;
        private Label lblHoraFin;
        private DateTimePicker dtpFechaFin;
        private Label lblFechaFin;
        private TextBox tbxDireccion;
        private Label lblDireccion;
        private Button btnCancelar;
        private Button btnAgregar;
        private Label lblNombre;
        private TextBox tbxNombre;
        private Label lblAsistentes;
        private NumericUpDown nudAsistentes;
    }
}