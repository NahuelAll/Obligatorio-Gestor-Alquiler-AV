using AV.Data.Repositorios;
using AV.Entities.Clientes;
using AV.Persistencia;
using AVManager.Desktop.Cliente;
using AVManager.Desktop.Cliente.Agregar;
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
        GestorClientes gestorClientes;
        public FrmClientes()
        {
            InitializeComponent();
            ClienteRepositorio repositorio = new ClienteRepositorio();
            gestorClientes = new GestorClientes(repositorio);
            MostrarDatos();

        }

        private void MostrarDatos()
        {
            dgvClientes.DataSource = gestorClientes.LeerClientes();
        }

        private void linkRegresar_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

        }

        private void btnAgregarCliente_Click(object sender, EventArgs e)
        {
            FrmAgregarCliente frmAgregarCliente = new FrmAgregarCliente();
            frmAgregarCliente.ShowDialog();
            MostrarDatos();
        }

        private void btnEliminarCli_Click(object sender, EventArgs e)
        {

            if (dgvClientes.SelectedRows.Count == 0)
            {
                MessageBox.Show("No hay cliente seleccionado");
                return;
            }

            DialogResult resultado = MessageBox.Show("Estas seguro que quire eliminar al cliente?", "Eliminar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (resultado == DialogResult.No)
                return;

            try
            {
                Guid id = (Guid)dgvClientes.SelectedRows[0].Cells["Id"].Value;
                gestorClientes.EliminarCliente(id);
                MessageBox.Show("Cliente eliminado");
                MostrarDatos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnModificarCli_Click(object sender, EventArgs e)
        {
            if (dgvClientes.SelectedRows.Count == 0)
            {
                MessageBox.Show("Sin cliente seleccionado");
                return;
            }

            AV.Entities.Clientes.Cliente? cliente = dgvClientes.SelectedRows[0].DataBoundItem as AV.Entities.Clientes.Cliente;
            if (cliente == null)
                return;

            Form form;
            if (cliente is ClienteParticular particular)
                form = new FrmClienteParticular(particular);
            else if (cliente is Empresa empresa)
                form = new FrmClienteEmpresa(empresa);
            else if (cliente is Organizacion organizacion)
                form = new FrmClienteOrganizacion(organizacion);
            else
                return;

            form.ShowDialog();
            MostrarDatos();
        }
    }
}
