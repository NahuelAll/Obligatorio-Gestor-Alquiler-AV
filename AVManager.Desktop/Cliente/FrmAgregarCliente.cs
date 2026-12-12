using AV.Entities.Enumerators;
using AVManager.Desktop.Cliente.Agregar;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AVManager.Desktop.Cliente
{
    public partial class FrmAgregarCliente : Form
    {
        public FrmAgregarCliente()
        {
            InitializeComponent();
            cbxTipoCliente.DataSource = Enum.GetValues(typeof(TipoCliente));
        }

        private void AbrirFormulario(Form formulario)
        {
            panelAgregarCliente.Controls.Clear();

            formulario.TopLevel = false;
            formulario.FormBorderStyle = FormBorderStyle.None;
            formulario.Dock = DockStyle.Fill;

            panelAgregarCliente.Controls.Add(formulario);
            formulario.Show();
        }

        private void cbxResponsable_SelectedIndexChanged(object sender, EventArgs e)
        {

            TipoCliente seleccionado = (TipoCliente)cbxTipoCliente.SelectedItem;

            if (seleccionado == TipoCliente.ClienteParticular)
                AbrirFormulario(new FrmClienteParticular());
            else if(seleccionado == TipoCliente.ClienteEmpresa)
                AbrirFormulario(new FrmClienteEmpresa());
            else if(seleccionado == TipoCliente.ClienteOrganizacion)
                AbrirFormulario(new FrmClienteOrganizacion());
        }
    }
}
