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
            lblResponsable = new Label();
            cbxResponsable = new ComboBox();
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
            lblTipo.Location = new Point(76, 117);
            lblTipo.Name = "lblTipo";
            lblTipo.Size = new Size(49, 19);
            lblTipo.TabIndex = 4;
            lblTipo.Text = "Tipo:";
            // 
            // cbxTipo
            // 
            cbxTipo.FormattingEnabled = true;
            cbxTipo.Location = new Point(76, 141);
            cbxTipo.Name = "cbxTipo";
            cbxTipo.Size = new Size(302, 23);
            cbxTipo.TabIndex = 5;
            // 
            // lblResponsable
            // 
            lblResponsable.AutoSize = true;
            lblResponsable.Font = new Font("Arial", 12F, FontStyle.Bold);
            lblResponsable.ForeColor = Color.AliceBlue;
            lblResponsable.Location = new Point(76, 57);
            lblResponsable.Name = "lblResponsable";
            lblResponsable.Size = new Size(116, 19);
            lblResponsable.TabIndex = 2;
            lblResponsable.Text = "Responsable:";
            // 
            // cbxResponsable
            // 
            cbxResponsable.FormattingEnabled = true;
            cbxResponsable.Location = new Point(76, 81);
            cbxResponsable.Name = "cbxResponsable";
            cbxResponsable.Size = new Size(302, 23);
            cbxResponsable.TabIndex = 3;
            // 
            // lblFechaInicio
            // 
            lblFechaInicio.AutoSize = true;
            lblFechaInicio.Font = new Font("Arial", 12F, FontStyle.Bold);
            lblFechaInicio.ForeColor = Color.AliceBlue;
            lblFechaInicio.Location = new Point(76, 177);
            lblFechaInicio.Name = "lblFechaInicio";
            lblFechaInicio.Size = new Size(130, 19);
            lblFechaInicio.TabIndex = 6;
            lblFechaInicio.Text = "Fecha de inicio:";
            // 
            // dtpFechaInicio
            // 
            dtpFechaInicio.Checked = false;
            dtpFechaInicio.CustomFormat = "dd/MM/yyyy";
            dtpFechaInicio.Format = DateTimePickerFormat.Short;
            dtpFechaInicio.Location = new Point(76, 201);
            dtpFechaInicio.Name = "dtpFechaInicio";
            dtpFechaInicio.Size = new Size(136, 23);
            dtpFechaInicio.TabIndex = 7;
            // 
            // lblHoraInicio
            // 
            lblHoraInicio.AutoSize = true;
            lblHoraInicio.Font = new Font("Arial", 12F, FontStyle.Bold);
            lblHoraInicio.ForeColor = Color.AliceBlue;
            lblHoraInicio.Location = new Point(76, 240);
            lblHoraInicio.Name = "lblHoraInicio";
            lblHoraInicio.Size = new Size(140, 19);
            lblHoraInicio.TabIndex = 10;
            lblHoraInicio.Text = "Horario de inicio:";
            // 
            // dtpHoraInicio
            // 
            dtpHoraInicio.Checked = false;
            dtpHoraInicio.CustomFormat = "HH : mm tt";
            dtpHoraInicio.Format = DateTimePickerFormat.Custom;
            dtpHoraInicio.Location = new Point(76, 264);
            dtpHoraInicio.Name = "dtpHoraInicio";
            dtpHoraInicio.ShowUpDown = true;
            dtpHoraInicio.Size = new Size(136, 23);
            dtpHoraInicio.TabIndex = 11;
            dtpHoraInicio.Value = new DateTime(2026, 11, 20, 12, 0, 0, 0);
            dtpHoraInicio.ValueChanged += dtpHoraInicio_ValueChanged;
            // 
            // dtpHoraFin
            // 
            dtpHoraFin.Checked = false;
            dtpHoraFin.CustomFormat = "HH : mm tt";
            dtpHoraFin.Format = DateTimePickerFormat.Custom;
            dtpHoraFin.Location = new Point(242, 264);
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
            lblHoraFin.Location = new Point(242, 240);
            lblHoraFin.Name = "lblHoraFin";
            lblHoraFin.Size = new Size(108, 19);
            lblHoraFin.TabIndex = 12;
            lblHoraFin.Text = "Horario final:";
            // 
            // dtpFechaFin
            // 
            dtpFechaFin.Checked = false;
            dtpFechaFin.CustomFormat = "dd/MM/yyyy";
            dtpFechaFin.Format = DateTimePickerFormat.Short;
            dtpFechaFin.Location = new Point(242, 201);
            dtpFechaFin.Name = "dtpFechaFin";
            dtpFechaFin.Size = new Size(136, 23);
            dtpFechaFin.TabIndex = 9;
            // 
            // lblFechaFin
            // 
            lblFechaFin.AutoSize = true;
            lblFechaFin.Font = new Font("Arial", 12F, FontStyle.Bold);
            lblFechaFin.ForeColor = Color.AliceBlue;
            lblFechaFin.Location = new Point(242, 177);
            lblFechaFin.Name = "lblFechaFin";
            lblFechaFin.Size = new Size(103, 19);
            lblFechaFin.TabIndex = 8;
            lblFechaFin.Text = "Fecha Final:";
            // 
            // tbxDireccion
            // 
            tbxDireccion.Location = new Point(76, 324);
            tbxDireccion.Name = "tbxDireccion";
            tbxDireccion.Size = new Size(302, 23);
            tbxDireccion.TabIndex = 15;
            // 
            // lblDireccion
            // 
            lblDireccion.AutoSize = true;
            lblDireccion.Font = new Font("Arial", 12F, FontStyle.Bold);
            lblDireccion.ForeColor = Color.AliceBlue;
            lblDireccion.Location = new Point(76, 300);
            lblDireccion.Name = "lblDireccion";
            lblDireccion.Size = new Size(88, 19);
            lblDireccion.TabIndex = 14;
            lblDireccion.Text = "Direccion:";
            // 
            // btnCancelar
            // 
            btnCancelar.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            btnCancelar.Location = new Point(92, 403);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(91, 35);
            btnCancelar.TabIndex = 16;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnAgregar
            // 
            btnAgregar.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            btnAgregar.Location = new Point(256, 403);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(91, 35);
            btnAgregar.TabIndex = 17;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            // 
            // FrmAgregarEvento
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkSlateGray;
            ClientSize = new Size(449, 478);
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
            Controls.Add(cbxResponsable);
            Controls.Add(lblResponsable);
            Controls.Add(cbxTipo);
            Controls.Add(lblTipo);
            Controls.Add(lblAgregarEvento);
            Name = "FrmAgregarEvento";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Agregar Evento";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblAgregarEvento;
        private Label lblTipo;
        private ComboBox cbxTipo;
        private Label lblResponsable;
        private ComboBox cbxResponsable;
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
    }
}