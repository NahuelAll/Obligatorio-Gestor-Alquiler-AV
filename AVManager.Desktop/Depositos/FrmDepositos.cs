using AV.LogicaNegocio;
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

namespace AVManager.Desktop.Depositos
{
    public partial class FrmDepositos : Form
    {
        private GestorDeposito gestor;
        
        public FrmDepositos()
        {
            InitializeComponent();
            IDepositoRepositorio repositorio = new DepositoRepositorio();
            gestor = new GestorDeposito(repositorio);
            MostrarDepositos();
        }
        internal void MostrarDepositos()
        {
            dgvDepositos.DataSource = gestor.ObtenerDepositos();
        }
        private void btnAgregarDeposito_Click(object sender, EventArgs e)
        {
            new FrmAgregarDeposito(this).Show();
        }

        private void btnModificarDeposito_Click(object sender, EventArgs e)
        {
            if (dgvDepositos.CurrentRow == null)
            {
                MessageBox.Show("Selecciona un deposito");
                return;
            }
            Deposito deposito = (Deposito)dgvDepositos.CurrentRow.DataBoundItem;
            new FrmModificarDeposito(deposito, this).Show();
        }

        private void dgvDepositos_DoubleClick(object sender, EventArgs e)
        {
            Deposito deposito = (Deposito)dgvDepositos.CurrentRow.DataBoundItem;

            MessageBox.Show($"Seleccionado {deposito.Nombre}");
        }

        private void btnEliminarDeposito_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvDepositos.CurrentRow == null)
                {
                    MessageBox.Show("Selecciona un deposito");
                    return;
                }
                Deposito deposito = (Deposito)dgvDepositos.CurrentRow.DataBoundItem;

                DialogResult result = MessageBox.Show($"Seguro que quieres eliminar {deposito.Nombre}?", "Eliminar Equipo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                    gestor.EliminarDeposito(deposito);

                MostrarDepositos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se ha podido eliminar el deposito, verificar que no haya un equipo vinculado al deposito", "eliminar Deposito", MessageBoxButtons.OK,MessageBoxIcon.Warning);
            }
        }
    }
}
