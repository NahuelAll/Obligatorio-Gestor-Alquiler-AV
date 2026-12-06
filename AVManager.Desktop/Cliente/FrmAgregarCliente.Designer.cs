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
            lblNuevoCliente = new Label();
            cbxTipoCliente = new ComboBox();
            lblTipoCliente = new Label();
            panelAgregarCliente = new Panel();
            tipoEquipoBindingSource = new BindingSource(components);
            ((System.ComponentModel.ISupportInitialize)tipoEquipoBindingSource).BeginInit();
            SuspendLayout();
            // 
            // lblNuevoCliente
            // 
            lblNuevoCliente.AutoSize = true;
            lblNuevoCliente.Font = new Font("Arial", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNuevoCliente.Location = new Point(122, 25);
            lblNuevoCliente.Name = "lblNuevoCliente";
            lblNuevoCliente.RightToLeft = RightToLeft.No;
            lblNuevoCliente.Size = new Size(198, 32);
            lblNuevoCliente.TabIndex = 2;
            lblNuevoCliente.Text = "Nuevo Cliente";
            lblNuevoCliente.TextAlign = ContentAlignment.TopCenter;
            // 
            // cbxTipoCliente
            // 
            cbxTipoCliente.FormattingEnabled = true;
            cbxTipoCliente.Location = new Point(84, 86);
            cbxTipoCliente.Name = "cbxTipoCliente";
            cbxTipoCliente.Size = new Size(302, 23);
            cbxTipoCliente.TabIndex = 1;
            cbxTipoCliente.SelectedIndexChanged += cbxResponsable_SelectedIndexChanged;
            // 
            // lblTipoCliente
            // 
            lblTipoCliente.AutoSize = true;
            lblTipoCliente.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTipoCliente.Location = new Point(84, 62);
            lblTipoCliente.Name = "lblTipoCliente";
            lblTipoCliente.Size = new Size(123, 21);
            lblTipoCliente.TabIndex = 5;
            lblTipoCliente.Text = "Tipo de cliente:";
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
            Controls.Add(lblTipoCliente);
            Controls.Add(cbxTipoCliente);
            Controls.Add(lblNuevoCliente);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmAgregarCliente";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Agregar Cliente";
            ((System.ComponentModel.ISupportInitialize)tipoEquipoBindingSource).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }



        #endregion

        private Label lblNuevoCliente;
        private ComboBox cbxTipoCliente;
        private Label lblTipoCliente;
        private Panel panelAgregarCliente;
        private BindingSource tipoEquipoBindingSource;
    }
}