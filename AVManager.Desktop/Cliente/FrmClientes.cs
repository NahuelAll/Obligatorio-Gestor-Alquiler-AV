using AV.Data.Repositorios;
using AVManager.Desktop.Cliente;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AVManager.Desktop
{
    public partial class FrmClientes : Form
    {
        public FrmClientes()
        {
            InitializeComponent();
            MostrarDatos();
        }

        private void MostrarDatos()
        {
            dgvClientes.DataSource = new ClienteRepositorio().ObtenerClientes();
        }

        private void linkRegresar_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

        }

        private void btnAgregarCliente_Click(object sender, EventArgs e)
        {
            new FrmAgregarCliente().Show();
        }
    }
}
