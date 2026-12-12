using AV.Data.Repositorios;
using AV.Entities.Enumerators;
using AV.LogicaNegocio;
using AVManager.Desktop.Devolucion;
using AVManager.Desktop.Pago;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AVManager.Desktop.Contratacion
{
    public partial class FrmContratacion : Form
    {
        GestorContratacion gestorContratacion;
        GestorPagos gestorPagos;
        GestorClientes gestorCliente;
        GestorEvento gestorEvento;
        public FrmContratacion()
        {
            InitializeComponent();
            ContratacionRepositorio repositorio1 = new ContratacionRepositorio();
            PagoRepositorio repositorio2 = new PagoRepositorio();
            ClienteRepositorio repositorio3 = new ClienteRepositorio();
            EventoRepositorio repositorio4 = new EventoRepositorio();
            gestorContratacion = new GestorContratacion(repositorio1);
            gestorPagos = new GestorPagos(repositorio2);
            gestorCliente = new GestorClientes(repositorio3);
            gestorEvento = new GestorEvento(repositorio4);
            dgvContratos.CellContentClick += DgvCellContentGrid;
            MostrarDatos();
        }

        private void MostrarDatos()
        {
            try
            {
                List<AV.Entities.Contratacion> contrataciones = gestorContratacion.LeerContrataciones();
                List<AV.Entities.Clientes.Cliente> clientes = gestorCliente.LeerClientes();
                List<AV.Entities.Evento> eventos = gestorEvento.LeerEventos();
                List<ContratacionVista> vistas = new List<ContratacionVista>();

                foreach (AV.Entities.Contratacion contratacion in contrataciones)
                {
                    ContratacionVista vista = new ContratacionVista()
                    {
                        Id = contratacion.Id,
                        NombreCliente = BuscarNombreCliente(clientes, contratacion.Solicitud.IdCliente),
                        FechaDesde = contratacion.Solicitud.FechaDesde,
                        FechaHasta = contratacion.Solicitud.FechaHasta,
                        Estado = contratacion.Estado.ToString(),
                        ImporteTotal = contratacion.ImporteTotal
                    };

                    foreach (AV.Entities.Evento evento in eventos)
                    {
                        if (evento.Id == contratacion.Solicitud.IdEvento)
                            vista.NombreEvento = evento.Nombre;
                    }

                    AV.Entities.SaldoContratacion? saldo = gestorPagos.ObtenerSaldo(contratacion.Id);
                    if (saldo != null)
                        vista.SaldoPendiente = saldo.Saldo;

                    vistas.Add(vista);
                }
                Vista_DataGridView(vistas);
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudieron cargar las contrataciones " + ex.Message);
            }
        }
        private void Vista_DataGridView(List<ContratacionVista> contrataciones)
        {
            dgvContratos.DataSource = null;
            dgvContratos.Columns.Clear();
            dgvContratos.AutoGenerateColumns = false;
            dgvContratos.ReadOnly = true;
            dgvContratos.MultiSelect = false;
            dgvContratos.AllowUserToAddRows = false;
            dgvContratos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            AgregarColumna("Id", "Nro");
            AgregarColumna("NombreCliente", "Cliente");
            AgregarColumna("NombreEvento", "Evento");
            AgregarColumna("FechaDesde", "Desde", "dd/MM/yyyy");
            AgregarColumna("FechaHasta", "Hasta", "dd/MM/yyyy");
            AgregarColumna("Estado", "Estado");
            AgregarColumna("ImporteTotal", "Importe", "N2");
            AgregarColumna("SaldoPendiente", "Saldo pendiente", "N2");
            AgregarBtnEnGrilla("Pagar");
            AgregarBtnEnGrilla("Devolver");

            dgvContratos.DataSource = contrataciones;
        }

        private void AgregarColumna(string propiedad, string textoMuestra, string formato = "")
        {
            DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn()
            {
                Name = propiedad,
                DataPropertyName = propiedad,
                HeaderText = textoMuestra,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            };

            if (formato != "")
                column.DefaultCellStyle.Format = formato;

            dgvContratos.Columns.Add(column);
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
            dgvContratos.Columns.Add(columnBtn);
        }

        private void DgvCellContentGrid(object? sender, DataGridViewCellEventArgs args)
        {
            if (args.RowIndex < 0)
                return;

            string columna = dgvContratos.Columns[args.ColumnIndex].Name;
            ContratacionVista? contratacion = dgvContratos.Rows[args.RowIndex].DataBoundItem as ContratacionVista;
            if (contratacion == null)
                return;

            switch (columna)
            {
                case "btnPagar":
                    FrmAgregarPagos frmAgregarPagos = new FrmAgregarPagos(contratacion.Id);
                    frmAgregarPagos.ShowDialog();
                    MostrarDatos();
                    break;

                case "btnDevolver":
                    if (contratacion.Estado != "Aceptada" && contratacion.Estado != "Modificada")
                    {
                        MessageBox.Show("Solo se puede registrar la devolucion de contrataciones aceptadas o modificadas");
                        return;
                    }
                    FrmDevolucion frmDevolucion = new FrmDevolucion(contratacion.Id);
                    frmDevolucion.ShowDialog();
                    MostrarDatos();
                    break;
            }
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
    }
}