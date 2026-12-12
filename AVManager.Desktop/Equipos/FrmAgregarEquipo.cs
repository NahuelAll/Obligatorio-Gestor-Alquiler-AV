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


namespace AVManager.Desktop.Equipos
{
    public partial class FrmAgregarEquipo : Form
    {
        private GestorDeposito gestorDeposito;
        private List<Deposito> Depositos;
        private FrmEquipo formEquipos;
        public FrmAgregarEquipo(FrmEquipo formEq)
        {
            InitializeComponent();
            IDepositoRepositorio repositorio = new DepositoRepositorio();
            gestorDeposito = new GestorDeposito(repositorio);

            formEquipos = formEq;
            
            Depositos = gestorDeposito.ObtenerDepositos();

            cbxDeposito.DataSource = Depositos;
            cbxDeposito.DisplayMember = "Nombre";
            cbxDeposito.ValueMember = "Id";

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
            string nroSerie = tbxNroSerie.Text;
            string nombre = tbxNombre.Text;
            string modelo = tbxModelo.Text;
            string marca = tbxMarca.Text;
            int anio = (int)numAnio.Value;
            EstadoEquipo estado = (EstadoEquipo)cbxEstado.SelectedValue;
            TipoEquipo tipo = (TipoEquipo)cbxTipo.SelectedValue;
            int deposito = (int)cbxDeposito.SelectedValue;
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
                IdDeposito = deposito,
                grupo = grupo
            };

        }
    }
}
