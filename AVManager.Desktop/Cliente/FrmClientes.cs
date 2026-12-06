using System.Linq;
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
        private string tipoActual = "Todos";
        public FrmClientes()
        {
            InitializeComponent();
            ClienteRepositorio repositorio = new ClienteRepositorio();
            gestorClientes = new GestorClientes(repositorio);
            MostrarDatos();
        }

        private void MostrarDatos()
        {
            Vista_DataGridView(gestorClientes.LeerClientes());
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
                var cliente = dgvClientes.SelectedRows[0].DataBoundItem as AV.Entities.Clientes.Cliente;
                if (cliente == null)
                    return;

                gestorClientes.EliminarCliente(cliente.Id);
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

        private void Vista_DataGridView(List<AV.Entities.Clientes.Cliente> clientes)
        {
            dgvClientes.DataSource = null;
            dgvClientes.Columns.Clear();
            dgvClientes.AutoGenerateColumns = false;

            switch (tipoActual)
            {
                default:
                    AgregarColumna("Email", "Correo");
                    AgregarColumna("Telefono", "Telefono");
                    AgregarColumna("Tipo", "Tipo de Cliente");
                    dgvClientes.DataSource = clientes;
                    break;

                case "Particulares":
                    AgregarColumna("Email", "Correo");
                    AgregarColumna("Telefono", "Telefono");
                    AgregarColumna("CI", "Cedula");
                    AgregarColumna("Nombre", "Nombre");
                    AgregarColumna("Apellido", "Apellido");
                    var particulares = clientes.Where(c => c is ClienteParticular)
                                        .Cast<ClienteParticular>().ToList();

                    dgvClientes.DataSource = particulares;
                    break;

                case "Empresas":
                    AgregarColumna("Email", "Correo");
                    AgregarColumna("Telefono", "Telefono");
                    AgregarColumna("RUT", "RUT");
                    AgregarColumna("RazonSocial", "Razon Social");
                    var empresas = clientes.Where(c => c is Empresa)
                                        .Cast<Empresa>().ToList();

                    dgvClientes.DataSource = empresas;
                    break;

                case "Organizaciones":
                    AgregarColumna("Email", "Correo");
                    AgregarColumna("Telefono", "Telefono");
                    AgregarColumna("RUT", "RUT");
                    AgregarColumna("NombreOrganizacion", "Nombre Organizacion");
                    AgregarColumna("Proposito", "Proposito");
                    var organizaciones = clientes.Where(c => c is Organizacion)
                                        .Cast<Organizacion>().ToList();

                    dgvClientes.DataSource = organizaciones;
                    break;
            }
        }

        private void AgregarColumna(string propiedad, string textoMuestra)
        {
            DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn()
            {
                Name = propiedad,
                DataPropertyName = propiedad,
                HeaderText = textoMuestra,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            };
            dgvClientes.Columns.Add(column);
        }

        private void btnTodos_Click(object sender, EventArgs e)
        {
            tipoActual = "Todos";
            MostrarDatos();
        }

        private void btnParticular_Click(object sender, EventArgs e)
        {
            tipoActual = "Particulares";
            MostrarDatos();
        }

        private void btnEmpresa_Click(object sender, EventArgs e)
        {
            tipoActual = "Empresas";
            MostrarDatos();
        }

        private void btnOrganizacion_Click(object sender, EventArgs e)
        {
            tipoActual = "Organizaciones";
            MostrarDatos();
        }
    }
}
