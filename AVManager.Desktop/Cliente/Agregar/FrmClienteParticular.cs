using AV.Data.Repositorios;
using AV.Entities.Clientes;
using AV.Entities.Enumerators;
using AV.Persistencia;
using AV.Persistencia.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace AVManager.Desktop.Cliente.Agregar
{
    public partial class FrmClienteParticular : Form
    {
        private FrmAgregarCliente _frmAgregarCliente;
        private GestorClientes gestorClientes;
        public FrmClienteParticular(FrmAgregarCliente frmAgregarCliente)
        {
            InitializeComponent();
            _frmAgregarCliente = frmAgregarCliente;
            ClienteRepositorio repositorio = new ClienteRepositorio();
            gestorClientes = new GestorClientes(repositorio);
            
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                ClienteParticular particular = new ClienteParticular()
                {
                    Id = Guid.NewGuid(),
                    Email = tbxEmail.Text,
                    Telefono = tbxTel.Text,
                    CI = tbxCi.Text,
                    Nombre = tbxNombre.Text,
                    Apellido = tbxApellido.Text
                };

                gestorClientes.GuardarCliente(particular);
                MessageBox.Show("Se guardo con exito el cliente");
                this.Close();
            }
            catch (Exception ex)
            {

                MessageBox.Show("Error al subir el cliente " + ex.Message);
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            _frmAgregarCliente.Close();
            limpiarCampos();
        }

        private void limpiarCampos()
        {
            tbxEmail.Text = string.Empty;
            tbxTel.Text = string.Empty;
            tbxCi.Text = string.Empty;
            tbxNombre.Text = string.Empty;
            tbxApellido.Text = string.Empty;
        }
    }
}
