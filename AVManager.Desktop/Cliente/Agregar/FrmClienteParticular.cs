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
using System.Text;
using System.Windows.Forms;

namespace AVManager.Desktop.Cliente.Agregar
{
    public partial class FrmClienteParticular : Form
    {
        private GestorClientes gestorClientes;
        private Guid? idExistente = null;
        public FrmClienteParticular()
        {
            InitializeComponent();
            ClienteRepositorio repositorio = new ClienteRepositorio();
            gestorClientes = new GestorClientes(repositorio);
        }

        public FrmClienteParticular(ClienteParticular particular) : this()
        {
            idExistente = particular.Id;
            tbxEmail.Text = particular.Email;
            tbxTel.Text = particular.Telefono;
            tbxCi.Text = particular.CI;
            tbxNombre.Text = particular.Nombre;
            tbxApellido.Text = particular.Apellido;

            Text = "Modificar Cliente";
            btnAgregar.Text = "Guardar";
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                ClienteParticular particular = new ClienteParticular()
                {
                    Id = idExistente ?? Guid.NewGuid(),
                    Email = tbxEmail.Text,
                    Telefono = tbxTel.Text,
                    CI = tbxCi.Text,
                    Nombre = tbxNombre.Text,
                    Apellido = tbxApellido.Text
                };

                if (idExistente == null)
                    gestorClientes.GuardarCliente(particular);
                else
                    gestorClientes.ActualizarCliente(particular);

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

        //private void limpiarCampos()
        //{
        //    tbxEmail.Text = string.Empty;
        //    tbxTel.Text = string.Empty;
        //    tbxCi.Text = string.Empty;
        //    tbxNombre.Text = string.Empty;
        //    tbxApellido.Text = string.Empty;
        //}

    }
}
