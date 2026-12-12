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
    public partial class FrmClienteEmpresa : Form
    {
        GestorClientes gestorClientes;
        private Guid? idExistente = null;
        public FrmClienteEmpresa()
        {
            InitializeComponent();
            ClienteRepositorio repositorio = new ClienteRepositorio();
            gestorClientes = new GestorClientes(repositorio);
            
        }

        public FrmClienteEmpresa(Empresa empresa) : this()
        {
            idExistente = empresa.Id;
            tbxEmail.Text = empresa.Email;
            tbxTel.Text = empresa.Telefono;
            tbxRUT.Text = empresa.RUT;
            tbxRazonSocial.Text = empresa.RazonSocial;

            Text = "Modificar Cliente";
            btnAgregar.Text = "Guardar";
        }
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                Empresa empresa = new Empresa()
                {
                    Id = idExistente ?? Guid.NewGuid(),
                    Email = tbxEmail.Text,
                    Telefono = tbxTel.Text,
                    RUT = tbxRUT.Text,
                    RazonSocial = tbxRazonSocial.Text
                };

                if (idExistente == null)
                    gestorClientes.GuardarCliente(empresa);
                else
                    gestorClientes.ActualizarCliente(empresa);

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
