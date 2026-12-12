using AV.Data.Repositorios;
using AV.Entities;
using AV.Persistencia;
using AV.Persistencia.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AVManager.Desktop.Depositos
{
    public partial class FrmModificarDeposito : Form
    {
        
        private GestorDeposito gestor;
        int idExistente;
        private FrmDepositos formDeposito;
        public FrmModificarDeposito(Deposito deposito, FrmDepositos formD)
        {
            InitializeComponent();
            IDepositoRepositorio repositorio = new DepositoRepositorio();
            gestor = new GestorDeposito(repositorio);
            formDeposito = formD;

            idExistente = deposito.Id;
            tbxNombre.Text = deposito.Nombre;
            tbxDireccion.Text = deposito.Direccion;
            tbxTelefono.Text = deposito.Telefono;

        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnModificarDeposito_Click(object sender, EventArgs e)
        {
            try
            {
                Deposito newDeposito = new Deposito()
                {
                    Id = this.idExistente,
                    Nombre = tbxNombre.Text,
                    Direccion = tbxDireccion.Text,
                    Telefono = tbxTelefono.Text
                };
                
                gestor.ActualizarDeposito(newDeposito);

                MessageBox.Show("Se modifico correctamente el deposito");

                
            }
            catch (Exception)
            {
                MessageBox.Show("no se pudo modificar el Deposito seleccionado");
                throw new Exception("Fallo en modificar deposito");
            }
            finally
            {
                this.formDeposito.MostrarDepositos();
                this.Close();
            }
        }
    }
}
