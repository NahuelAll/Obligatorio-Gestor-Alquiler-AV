using AV.Entities.Enumerators;
using AV.Entities;
using AV.Data.Repositorios;
using AV.Persistencia;
using AV.Persistencia.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Numerics;
using System.Text;
using System.Windows.Forms;
using AV.LogicaNegocio;


namespace AVManager.Desktop.Equipos
{
    public partial class FrmAgregarEquipo : Form
    {
        private GestorDeposito gestorDeposito;
        private GestorEquipo gestorEquipo;
        private FrmEquipo formEquipos;
        public FrmAgregarEquipo(FrmEquipo formEq)
        {
            InitializeComponent();

            IDepositoRepositorio repoD = new DepositoRepositorio();
            gestorDeposito = new GestorDeposito(repoD);

            IEquipoRepositorio repoE = new EquipoRepositorio();
            gestorEquipo = new GestorEquipo(repoE);

            formEquipos = formEq;

            cbxDeposito.DataSource = gestorDeposito.ObtenerDepositos();
            cbxGrupo.SelectedIndexChanged += cbxGrupo_SelectedIndexChanged;
            cbxDeposito.DisplayMember = "Nombre";


            cbxEstado.DataSource = Enum.GetValues(typeof(EstadoEquipo));
            cbxTipo.DataSource = Enum.GetValues(typeof(TipoEquipo));
            cbxGrupo.DataSource = Enum.GetValues(typeof(GrupoEquipo));

        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                string nroSerie = tbxNroSerie.Text;
                string nombre = tbxNombre.Text;
                string modelo = tbxModelo.Text;
                string marca = tbxMarca.Text;
                int anio = (int)numAnio.Value;
                EstadoEquipo estado = (EstadoEquipo)cbxEstado.SelectedValue;
                TipoEquipo tipo = (TipoEquipo)cbxTipo.SelectedValue;
                Deposito deposito = (Deposito)cbxDeposito.SelectedItem;
                GrupoEquipo grupo = (GrupoEquipo)cbxGrupo.SelectedValue;

                Equipo equipo = new Equipo()
                {
                    NumeroSerie = nroSerie,
                    Nombre = nombre,
                    Modelo = modelo,
                    Marca = marca,
                    Anio = anio,
                    Estado = estado,
                    Tipo = tipo,
                    Deposito = deposito,
                    Grupo = grupo,
                    CantidadTotal = (int)nudCantidadTotal.Value,
                    Precio = nudPrecio.Value
                };

                gestorEquipo.AgregarEquipo(equipo);
                formEquipos.MostrarEquipos();
                MessageBox.Show("El equipo se guardo correctamente");
                Close();
            }
            catch (Exception ex)
            {
                Exception error = ex;
                while (error.InnerException != null)
                    error = error.InnerException;

                MessageBox.Show("No se pudo agregar el equipo: " + error.Message);
            }

        }

        private void cbxGrupo_SelectedIndexChanged(object sender, EventArgs e)
        {
            nudCantidadTotal.Enabled = cbxGrupo.SelectedValue is GrupoEquipo grupo && grupo == GrupoEquipo.Cantidad;
        }
    }
}
