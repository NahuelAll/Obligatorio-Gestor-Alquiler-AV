using AV.Entities;
using AV.Data.Repositorios;
using AV.Persistencia;
using AV.Persistencia.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using AV.LogicaNegocio;

namespace AVManager.Desktop.Depositos
{
    public partial class FrmAgregarDeposito : Form
    {
        private GestorDeposito gestor;
        private FrmDepositos formDepositos;
        public FrmAgregarDeposito(FrmDepositos formD)
        {
            InitializeComponent();
            IDepositoRepositorio repositorio = new DepositoRepositorio();
            gestor = new GestorDeposito(repositorio);
            formDepositos = formD;

        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAgregarDeposito_Click(object sender, EventArgs e)
        {
            string nombre = tbxNombre.Text;
            string direccion = tbxDireccion.Text;
            string Telefono = tbxTelefono.Text;

            Deposito deposito = new Deposito()
            {
                Nombre = nombre,
                Direccion = direccion,
                Telefono = Telefono

            };

            try
            {
                gestor.GuardarDeposito(deposito);
                MessageBox.Show("El deposito se ha guardado correctamente");
                tbxNombre.Text = string.Empty;
                tbxDireccion.Text = string.Empty;
                tbxTelefono.Text = string.Empty;
                formDepositos.MostrarDepositos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se ha podido guardar los datos del deposito: " + ex.Message);
            }
        }
    }
}
