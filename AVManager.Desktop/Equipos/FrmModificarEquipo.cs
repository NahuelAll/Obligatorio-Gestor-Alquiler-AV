using AV.Data.Repositorios;
using AV.Entities;
using AV.Entities.Enumerators;
using AV.LogicaNegocio;
using AV.Persistencia;
using AV.Persistencia.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AVManager.Desktop.Equipos
{
    public partial class FrmModificarEquipo : Form
    {
        private GestorDeposito gestorDeposito;
        private GestorEquipo gestor;
        private FrmEquipo formEquipo;
        private int IdExistente;
        public FrmModificarEquipo(Equipo equipo, FrmEquipo FE)
        {
            InitializeComponent();

            IEquipoRepositorio repo = new EquipoRepositorio();
            gestor = new GestorEquipo(repo);

            IDepositoRepositorio repoD = new DepositoRepositorio();
            gestorDeposito = new GestorDeposito(repoD);

            formEquipo = FE;

            cbxDeposito.DataSource = gestorDeposito.ObtenerDepositos();
            cbxDeposito.DisplayMember = "Nombre";

            cbxEstado.DataSource = Enum.GetValues(typeof(EstadoEquipo));
            cbxTipo.DataSource = Enum.GetValues(typeof(TipoEquipo));
            cbxGrupo.DataSource = Enum.GetValues(typeof(GrupoEquipo));

            tbxNroSerie.Text = equipo.NumeroSerie;
            tbxNombre.Text = equipo.Nombre;
            tbxMarca.Text = equipo.Marca;
            tbxModelo.Text = equipo.Modelo;
            numAnio.Value = equipo.Anio;

            cbxEstado.SelectedItem = equipo.Estado;
            cbxTipo.SelectedItem = equipo.Tipo;
            cbxGrupo.SelectedItem = equipo.Grupo;
            cbxDeposito.SelectedItem = equipo.Deposito;

            IdExistente = equipo.Id;
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            try
            {
                string nroSerie = tbxNroSerie.Text;
                string nombre = tbxNombre.Text;
                string marca = tbxMarca.Text;
                string modelo = tbxModelo.Text;
                int anio = (int)numAnio.Value;
                EstadoEquipo estado = (EstadoEquipo)cbxEstado.SelectedItem;
                TipoEquipo tipo = (TipoEquipo)cbxEstado.SelectedItem;
                GrupoEquipo grupo = (GrupoEquipo)cbxGrupo.SelectedItem;
                Deposito deposito = (Deposito)cbxDeposito.SelectedItem;

                Equipo equipo = new Equipo()
                {
                    Id = this.IdExistente,
                    NumeroSerie = nroSerie,
                    Nombre = nombre,
                    Marca = marca,
                    Modelo = modelo,
                    Estado = estado,
                    Anio = anio,
                    Tipo = tipo,
                    Grupo = grupo,
                    Deposito = deposito
                };

                gestor.ModificarEquipo(equipo);
                formEquipo.MostrarEquipos();

                MessageBox.Show("Se ha Modificado el equipo correctamente");
            }
            catch (Exception ex)
            {
                throw new Exception("No se pudo modificar el Equipo", ex);
            }
            finally
            {
                this.Close();
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
