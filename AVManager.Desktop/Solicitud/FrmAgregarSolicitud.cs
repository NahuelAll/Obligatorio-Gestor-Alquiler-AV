using AV.Data.Repositorios;
using AV.Entities;
using AV.Entities.Enumerators;
using AV.LogicaNegocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AVManager.Desktop.Solicitud
{
    public partial class FrmAgregarSolicitud : Form
    {
        private GestorSolicitud gestorSolicitud;
        private GestorClientes gestorCliente;
        private GestorEvento gestorEvento;
        private GestorEquipo gestorEquipo;
        private AV.Entities.Solicitud solicitud = new AV.Entities.Solicitud();
        private bool esNueva = true;

        public FrmAgregarSolicitud()
        {
            InitializeComponent();
            SolicitudRepositorio repositorio1 = new SolicitudRepositorio();
            ClienteRepositorio repositorio2 = new ClienteRepositorio();
            EventoRepositorio repositorio3 = new EventoRepositorio();
            EquipoRepositorio repositorio4 = new EquipoRepositorio();

            gestorSolicitud = new GestorSolicitud(repositorio1);
            gestorCliente = new GestorClientes(repositorio2);
            gestorEvento = new GestorEvento(repositorio3);
            gestorEquipo = new GestorEquipo(repositorio4);
            CargarCombos();
        }

        public FrmAgregarSolicitud(AV.Entities.Solicitud solicitud) : this()
        {
            this.solicitud = solicitud;
            esNueva = false;
            cbxCliente.SelectedValue = solicitud.IdCliente;
            cbxEvento.SelectedValue = solicitud.IdEvento;
            MostrarDatos();

            lblTitulo.Text = "Modificar Solicitud";
            Text = "Modificar Solicitud";
            btnAgregar.Text = "Guardar";
        }

        private void CargarCombos()
        {
            try
            {
                cbxCliente.DisplayMember = "Email";
                cbxCliente.ValueMember = "Id";
                cbxCliente.DataSource = gestorCliente.LeerClientes();
                cbxCliente.SelectedIndex = -1;

                cbxEvento.DisplayMember = "Nombre";
                cbxEvento.ValueMember = "Id";
                cbxEvento.DataSource = gestorEvento.LeerEventos();
                cbxEvento.SelectedIndex = -1;

                cbxEquipo.DisplayMember = "Nombre";
                cbxEquipo.ValueMember = "Id";
                cbxEquipo.DataSource = gestorEquipo.ObtenerEquipos();
                cbxEquipo.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudieron cargar los datos " + ex.Message);
            }
        }
        private void btnAgregarEquipo_Click(object sender, EventArgs e)
        {
            try
            {
                AV.Entities.Equipo? equipo = cbxEquipo.SelectedItem as AV.Entities.Equipo;
                if (equipo == null)
                {
                    MessageBox.Show("Selecciona un equipo");
                    return;
                }

                int cantidad = (int)nudCantidad.Value;
                if (equipo.Grupo == GrupoEquipo.Individual && cantidad != 1)
                {
                    MessageBox.Show("Los equipos individuales se piden de a 1 unidad");
                    return;
                }

                solicitud.Equipos.Add(new AV.Entities.SolicitudEquipo()
                {
                    IdEquipo = equipo.Id,
                    NombreEquipo = equipo.Nombre,
                    CantidadRequerida = (int)nudCantidad.Value
                });
                MostrarDatos();
            }
            catch (Exception ex)
            {

                MessageBox.Show($"No se ha podido registrar el equipo: {ex.Message}","Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
        }

        private void btnQuitarEquipo_Click(object sender, EventArgs e)
        {
            if (lstEquipos.SelectedIndex < 0)
            {
                MessageBox.Show("Selecciona un equipo de la lista para quitarlo");
                return;
            }
            solicitud.Equipos.RemoveAt(lstEquipos.SelectedIndex);
            MostrarDatos();
        }
        private string NombreCliente(AV.Entities.Clientes.Cliente cliente)
        {
            if (cliente is AV.Entities.Clientes.ClienteParticular particular)
                return particular.Nombre + " " + particular.Apellido;
            if (cliente is AV.Entities.Clientes.Empresa empresa)
                return empresa.RazonSocial;
            if (cliente is AV.Entities.Clientes.Organizacion organizacion)
                return organizacion.NombreOrganizacion;
            return cliente.Email;
        }

        private void cbxEvento_SelectedIndexChanged(object sender, EventArgs e)
        {
            AV.Entities.Evento? evento = cbxEvento.SelectedItem as AV.Entities.Evento;
            if (evento == null)
            {
                lblDatosEvento.Text = "";
                return;
            }
            lblDatosEvento.Text = "Fecha: " + evento.FechaInicio.ToString("dd/MM/yyyy") + " al " + evento.FechaFin.ToString("dd/MM/yyyy") + "\n" +
                                  "Ubicacion: " + evento.Direccion + "\n" +
                                  "Horario: " + evento.HoraInicio.ToString(@"hh\:mm") + " a " + evento.HoraFin.ToString(@"hh\:mm") + "\n" +
                                  "Asistentes estimados: " + evento.CantidadAsistentes;
        }



        private void MostrarDatos()
        {
            lstEquipos.Items.Clear();
            foreach (AV.Entities.SolicitudEquipo solicitudEquipo in solicitud.Equipos)
                lstEquipos.Items.Add(solicitudEquipo.NombreEquipo + " x" + solicitudEquipo.CantidadRequerida);
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (!ValidarDatos())
                return;
            try
            {
                if (!ValidarDatos())
                    return;
                try
                {
                    solicitud.IdCliente = (Guid)cbxCliente.SelectedValue!;
                    solicitud.IdEvento = (int)cbxEvento.SelectedValue!;

                    if (esNueva)
                        gestorSolicitud.RegistrarSolicitud(solicitud);
                    else
                        gestorSolicitud.ModificarSolicitud(solicitud);

                    MessageBox.Show("La solicitud se guardo correctamente");
                    Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("No se pudo guardar la solicitud " + ex.Message);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo guardar la solicitud " + ex.Message);
            }
        }

        private bool ValidarDatos()
        {
            if (cbxCliente.SelectedValue == null)
            {
                MessageBox.Show("Selecciona un Cliente");
                return false;
            }
            if (cbxEvento.SelectedValue == null)
            {
                MessageBox.Show("Selecciona un Evento");
                return false;
            }
            if (solicitud.Equipos.Count == 0)
            {
                MessageBox.Show("Agrega al menos un equipo");
                return false;
            }

            return true;
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
