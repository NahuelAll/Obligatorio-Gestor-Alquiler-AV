using AV.Data.Repositorios;
using AV.Entities;
using AV.LogicaNegocio;
using AVManager.Desktop.Contratacion;
using AVManager.Desktop.Pago;
using AVManager.Desktop.Solicitud;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AVManager.Desktop
{
    public partial class FrmSolicitud : Form
    {
        GestorSolicitud gestorSolicitud;
        GestorClientes gestorCliente;
        GestorEvento gestorEvento;
        private FrmMain main;
        public FrmSolicitud(FrmMain FM)
        {
            InitializeComponent();
            SolicitudRepositorio repositorio1 = new SolicitudRepositorio();
            ClienteRepositorio repositorio2 = new ClienteRepositorio();
            EventoRepositorio repositorio3 = new EventoRepositorio();

            main = FM;

            gestorSolicitud = new GestorSolicitud(repositorio1);
            gestorCliente = new GestorClientes(repositorio2);
            gestorEvento = new GestorEvento(repositorio3);
            dgvSolicitud.CellContentClick += DgvCellContentGrid;
            MostrarDatos();
        }

        private void MostrarDatos()
        {
            try
            {
                List<AV.Entities.Solicitud> solicitudes = gestorSolicitud.LeerSolicitudes();
                List<AV.Entities.Clientes.Cliente> clientes = gestorCliente.LeerClientes();
                List<AV.Entities.Evento> eventos = gestorEvento.LeerEventos();

                foreach (AV.Entities.Solicitud solicitud in solicitudes)
                {
                    solicitud.NombreCliente = BuscarNombreCliente(clientes, solicitud.IdCliente);

                    foreach (AV.Entities.Evento evento in eventos)
                    {
                        if (evento.Id == solicitud.IdEvento)
                            solicitud.NombreEvento = evento.Nombre;
                    }
                    string equipos = "";
                    foreach (AV.Entities.SolicitudEquipo solicitudEquipo in solicitud.Equipos)
                    {
                        if (equipos != "")
                            equipos = equipos + ", ";
                        equipos = equipos + solicitudEquipo.NombreEquipo + " x" + solicitudEquipo.CantidadRequerida;
                    }
                    solicitud.ResumenEquipos = equipos;
                }
                Vista_DataGridView(solicitudes);
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo cargar las solicitudes " + ex.Message);
            }
        }

        private void Vista_DataGridView(List<AV.Entities.Solicitud> solicitudes)
        {
            dgvSolicitud.DataSource = null;
            dgvSolicitud.Columns.Clear();
            dgvSolicitud.AutoGenerateColumns = false;
            dgvSolicitud.ReadOnly = true;
            dgvSolicitud.MultiSelect = false;
            dgvSolicitud.AllowUserToAddRows = false;
            dgvSolicitud.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            AgregarColumna("Id", "Nro");
            AgregarColumna("Fecha", "Fecha", "dd/MM/yyyy");
            AgregarColumna("Estado", "Estado");
            AgregarColumna("NombreCliente", "Cliente");
            AgregarColumna("NombreEvento", "Evento");
            AgregarColumna("ResumenEquipos", "Equipos pedidos");
            AgregarBtnEnGrilla("Rechazar");
            AgregarBtnEnGrilla("Cancelar");
            AgregarBtnEnGrilla("Aceptar");

            dgvSolicitud.DataSource = solicitudes;
        }
        private void AgregarColumna(string propiedad, string textoMuestra, string fecha = "")
        {
            DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn()
            {
                Name = propiedad,
                DataPropertyName = propiedad,
                HeaderText = textoMuestra,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            };

            if (fecha != "")
                column.DefaultCellStyle.Format = fecha;

            dgvSolicitud.Columns.Add(column);
        }

        private void AgregarBtnEnGrilla(string texto)
        {
            DataGridViewButtonColumn columnBtn = new DataGridViewButtonColumn()
            {
                Name = $"btn{texto}",
                Text = texto,
                HeaderText = string.Empty,
                UseColumnTextForButtonValue = true
            };
            dgvSolicitud.Columns.Add(columnBtn);
        }

        private void DgvCellContentGrid(object? sender, DataGridViewCellEventArgs args)
        {
            if (args.RowIndex < 0)
                return;

            string columna = dgvSolicitud.Columns[args.ColumnIndex].Name;
            AV.Entities.Solicitud solicitud = dgvSolicitud.Rows[args.RowIndex].DataBoundItem as AV.Entities.Solicitud;
            if (solicitud == null)
                return;

            switch (columna)
            {
                case "btnAceptar":
                    if (solicitud.Estado != AV.Entities.Enumerators.EstadoSolicitud.Pendiente && solicitud.Estado != AV.Entities.Enumerators.EstadoSolicitud.Modificada)
                    {
                        MessageBox.Show("Solo se pueden aceptar solicitudes pendientes o modificadas");
                        return;
                    }
                    FrmAceptarSolicitud frmAceptarSolicitud = new FrmAceptarSolicitud(solicitud);
                    frmAceptarSolicitud.ShowDialog();
                    MostrarDatos();
                    break;

                case "btnRechazar":
                    DialogResult resultado = MessageBox.Show(
                    "Estas seguro que quieres rechazar la solicitud?", "Rechazar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (resultado == DialogResult.No)
                        return;

                    try
                    {
                        gestorSolicitud.RechazarSolicitud(solicitud);
                        MessageBox.Show("Solicitud rechazada");
                        MostrarDatos();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message);
                    }
                    break;

                case "btnCancelar":
                    resultado = MessageBox.Show("Estas seguro que quieres Cancelar la solicitud?", "Cancelar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (resultado == DialogResult.No)
                        return;

                    try
                    {
                        gestorSolicitud.CancelarSolicitud(solicitud);
                        MessageBox.Show("Solicitud cancelada");
                        MostrarDatos();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message);
                    }
                    break;
            }
        }

        private void btnAgregarSolicitud_Click(object sender, EventArgs e)
        {
            FrmAgregarSolicitud frmAgregarSolicitud = new FrmAgregarSolicitud();
            frmAgregarSolicitud.ShowDialog();
            MostrarDatos();
        }

        private void btnModificarSolicitud_Click(object sender, EventArgs e)
        {
            if (dgvSolicitud.SelectedRows.Count == 0)
            {
                MessageBox.Show("No hay una solicitud seleccionada");
                return;
            }
            AV.Entities.Solicitud? solicitud = dgvSolicitud.SelectedRows[0].DataBoundItem as AV.Entities.Solicitud;

            if (solicitud == null)
                return;

            if (solicitud.Estado != AV.Entities.Enumerators.EstadoSolicitud.Pendiente && solicitud.Estado != AV.Entities.Enumerators.EstadoSolicitud.Modificada)
            {
                MessageBox.Show("Solo se pueden modificar solicitudes pendientes o modificadas");
                return;
            }

            FrmAgregarSolicitud frmAgregarSolicitud = new FrmAgregarSolicitud(solicitud);
            frmAgregarSolicitud.ShowDialog();
            MostrarDatos();
        }

        private string BuscarNombreCliente(List<AV.Entities.Clientes.Cliente> clientes, Guid id)
        {
            foreach (AV.Entities.Clientes.Cliente cliente in clientes)
            {
                if (cliente.Id == id)
                {
                    if (cliente is AV.Entities.Clientes.ClienteParticular particular)
                        return particular.Nombre + " " + particular.Apellido;
                    if (cliente is AV.Entities.Clientes.Empresa empresa)
                        return empresa.RazonSocial;
                    if (cliente is AV.Entities.Clientes.Organizacion organizacion)
                        return organizacion.NombreOrganizacion;
                }
            }
            return "";
        }

        private void btnContrataciones_Click(object sender, EventArgs e)
        {
            FrmContratacion formC = new FrmContratacion();
            main.AbrirFormulario(formC);
        }
    }
}
