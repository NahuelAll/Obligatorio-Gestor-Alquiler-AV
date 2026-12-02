namespace AVManager.Desktop.Cliente
{
    partial class FrmAgregarCliente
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
            components = new System.ComponentModel.Container();
            lblAgregarEvento = new Label();
            cbxResponsable = new ComboBox();
            lblResponsable = new Label();
            panelAgregarCliente = new Panel();
            tipoEquipoBindingSource = new BindingSource(components);
            ((System.ComponentModel.ISupportInitialize)tipoEquipoBindingSource).BeginInit();
            SuspendLayout();
            // 
            // lblAgregarEvento
            // 
            lblAgregarEvento.AutoSize = true;
            lblAgregarEvento.Font = new Font("Arial", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAgregarEvento.Location = new Point(122, 25);
            lblAgregarEvento.Name = "lblAgregarEvento";
            lblAgregarEvento.RightToLeft = RightToLeft.No;
            lblAgregarEvento.Size = new Size(198, 32);
            lblAgregarEvento.TabIndex = 2;
            lblAgregarEvento.Text = "Nuevo Cliente";
            lblAgregarEvento.TextAlign = ContentAlignment.TopCenter;
            // 
            // cbxResponsable
            // 
            cbxResponsable.FormattingEnabled = true;
            cbxResponsable.Location = new Point(84, 86);
            cbxResponsable.Name = "cbxResponsable";
            cbxResponsable.Size = new Size(302, 23);
            cbxResponsable.TabIndex = 4;
            cbxResponsable.SelectedIndexChanged += cbxResponsable_SelectedIndexChanged;
            // 
            // lblResponsable
            // 
            lblResponsable.AutoSize = true;
            lblResponsable.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblResponsable.Location = new Point(84, 62);
            lblResponsable.Name = "lblResponsable";
            lblResponsable.Size = new Size(123, 21);
            lblResponsable.TabIndex = 5;
            lblResponsable.Text = "Tipo de cliente:";
            // 
            // panelAgregarCliente
            // 
            panelAgregarCliente.Location = new Point(22, 124);
            panelAgregarCliente.Name = "panelAgregarCliente";
            panelAgregarCliente.Size = new Size(436, 489);
            panelAgregarCliente.TabIndex = 6;
            // 
            // tipoEquipoBindingSource
            // 
            tipoEquipoBindingSource.DataSource = typeof(AV.Entities.Enumerators.TipoEquipo);
            // 
            // FrmAgregarCliente
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(488, 635);
            Controls.Add(panelAgregarCliente);
            Controls.Add(lblResponsable);
            Controls.Add(cbxResponsable);
            Controls.Add(lblAgregarEvento);
            Name = "FrmAgregarCliente";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Agregar Cliente";
            ((System.ComponentModel.ISupportInitialize)tipoEquipoBindingSource).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }



        #endregion

        private Label lblAgregarEvento;
        private ComboBox cbxResponsable;
        private Label lblResponsable;
        private Panel panelAgregarCliente;
        private BindingSource tipoEquipoBindingSource;
    }
}