using AV.Data.Repositorios;
using AV.Entities.Clientes;
using AV.Persistencia;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AVManager.Desktop.Cliente.Agregar
{
    public partial class FrmClienteOrganizacion : Form
    {
        GestorClientes gestorClientes;
        private Guid? idExistente = null;
        public FrmClienteOrganizacion()
        {
            InitializeComponent();
            ClienteRepositorio repositorio = new ClienteRepositorio();
            gestorClientes = new GestorClientes(repositorio);
        }
        public FrmClienteOrganizacion(Organizacion organizacion) : this()
        {
            idExistente = organizacion.Id;
            tbxEmail.Text = organizacion.Email;
            tbxTel.Text = organizacion.Telefono;
            tbxRUT.Text = organizacion.RUT;
            tbxNombreOrganizacion.Text = organizacion.NombreOrganizacion;
            tbxProposito.Text = organizacion.Proposito;

            Text = "Modificar Cliente";
            btnAgregar.Text = "Guardar";
        }
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                Organizacion organizacion = new Organizacion()
                {
                    Id = idExistente ?? Guid.NewGuid(),
                    Email = tbxEmail.Text,
                    Telefono = tbxTel.Text,
                    RUT = tbxRUT.Text,
                    NombreOrganizacion = tbxNombreOrganizacion.Text,
                    Proposito = tbxProposito.Text
                };

                if (idExistente == null)
                    gestorClientes.GuardarCliente(organizacion);
                else
                    gestorClientes.ActualizarCliente(organizacion);

                MessageBox.Show("Se guardo el cliente");
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al subir el cliente " + ex.Message);
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Form formulario = Application.OpenForms["FrmAgregarCliente"];
            formulario?.Close();
        }
    }
}
