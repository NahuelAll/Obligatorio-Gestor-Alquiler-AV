using AV.Data.Repositorios;
using AV.LogicaNegocio;

namespace AVManager.Desktop.Evento
{
    public partial class FrmEvento : Form
    {
        GestorEvento gestorEvento;
        public FrmEvento()
        {
            InitializeComponent();
            EventoRepositorio repositorio = new EventoRepositorio();
            gestorEvento = new GestorEvento(repositorio);
            MostrarDatos();
        }

        private void MostrarDatos()
        {
            Vista_DataGridView(gestorEvento.LeerEventos());
        }

        private void btnAgregarEvento_Click(object sender, EventArgs e)
        {
            FrmAgregarEvento frmAgregarEvento = new FrmAgregarEvento();
            frmAgregarEvento.ShowDialog();
            MostrarDatos();
        }

        private void Vista_DataGridView(List<AV.Entities.Evento> eventos)
        {
            dgvEventos.DataSource = null;
            dgvEventos.Columns.Clear();
            dgvEventos.AutoGenerateColumns = false;
            dgvEventos.ReadOnly = true;
            dgvEventos.MultiSelect = false;
            dgvEventos.AllowUserToAddRows = false;
            dgvEventos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            AgregarColumna("Nombre", "Nombre");
            AgregarColumna("TipoEvento", "Tipo de evento");
            AgregarColumna("FechaInicio", "Fecha de comienzo", "dd/MM/yyyy");
            AgregarColumna("FechaFin", "Fecha de Fin", "dd/MM/yyyy");
            AgregarColumna("Direccion", "Direccion");
            AgregarColumna("HoraInicio", "Hora de inicio", @"hh\:mm");
            AgregarColumna("HoraFin", "Hora de fin", @"hh\:mm");
            AgregarColumna("CantidadAsistentes", "Cantidad de Asistentes");

            dgvEventos.DataSource = eventos;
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

            dgvEventos.Columns.Add(column);
        }

        private void btnModificarEvento_Click(object sender, EventArgs e)
        {
            if (dgvEventos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Sin evento seleccionado");
                return;
            }

            AV.Entities.Evento? evento = dgvEventos.SelectedRows[0].DataBoundItem as AV.Entities.Evento;
            if (evento == null)
                return;
            FrmAgregarEvento frmAgregarEvento = new FrmAgregarEvento(evento);
            frmAgregarEvento.ShowDialog();
            MostrarDatos();
        }

        private void btnEliminarEvento_Click(object sender, EventArgs e)
        {
            if (dgvEventos.SelectedRows.Count == 0)
            {
                MessageBox.Show("No hay un evento seleccionado");
                return;
            }

            DialogResult resultado = MessageBox.Show("Estas seguro que quire eliminar el evento?", "Eliminar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (resultado == DialogResult.No)
                return;

            try
            {
                var evento = dgvEventos.SelectedRows[0].DataBoundItem as AV.Entities.Evento;
                if (evento == null)
                    return;

                gestorEvento.EliminarEvento(evento.Id);
                MessageBox.Show("Evento eliminado");
                MostrarDatos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}
