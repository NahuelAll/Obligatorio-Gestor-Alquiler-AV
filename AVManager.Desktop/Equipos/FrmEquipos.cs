using AV.Data.Repositorios;
using AV.LogicaNegocio;
using AV.Persistencia.Interfaces;
using AVManager.Desktop.Equipos;
using AV.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AVManager.Desktop
{
    public partial class FrmEquipo : Form
    {
        private GestorEquipo gestorEquipo;
        public FrmEquipo()
        {
            InitializeComponent();

            IEquipoRepositorio repoE = new EquipoRepositorio();
            gestorEquipo = new GestorEquipo(repoE);

            MostrarEquipos();
            this.Activated += FrmEquipo_Activated;
        }

        private void FrmEquipo_Activated(object sender, EventArgs e)
        {
            MostrarEquipos();
        }

        internal void MostrarEquipos()
        {
            List<Equipo> equipos = gestorEquipo.ObtenerEquipos();
            dgvEquipos.DataSource = equipos;

            dgvEquipos.Columns["Deposito"].Visible = false;
            dgvEquipos.Columns["NombreDeposito"].HeaderText = "Deposito";
        }

        private void btnAgregarEquipo_Click(object sender, EventArgs e)
        {
            new FrmAgregarEquipo(this).Show();
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (dgvEquipos.CurrentRow == null)
            {
                MessageBox.Show("Selecciona un equipo");
                return;
            }
            Equipo equipo = (Equipo)dgvEquipos.CurrentRow.DataBoundItem;
            new FrmModificarEquipo(equipo, this).Show();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvEquipos.CurrentRow == null)
            {
                MessageBox.Show("Selecciona un equipo");
                return;
            }

            Equipo equipo = (Equipo)dgvEquipos.CurrentRow.DataBoundItem;
            DialogResult result = MessageBox.Show($"Seguro que quieres eliminar {equipo.Nombre}?", "Eliminar Equipo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.No)
                return;
            try
            {
                gestorEquipo.EliminarEquipo(equipo);
                MessageBox.Show("Se elimino el equipo correctamente");
                MostrarEquipos();
            }
            catch (Exception ex)
            {

                MessageBox.Show("No se elimino el equipo, revise que no este solicitado o en una contratacion " + ex.Message);
            }
        }
    }
}
