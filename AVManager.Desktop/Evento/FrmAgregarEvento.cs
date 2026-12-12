using AV.Data.Repositorios;
using AV.Entities.Enumerators;
using AV.LogicaNegocio;

namespace AVManager.Desktop
{
    public partial class FrmAgregarEvento : Form
    {
        private GestorEvento gestorEvento;
        private int? idExistente = null;
        public FrmAgregarEvento()
        {
            InitializeComponent();
            EventoRepositorio repositorio = new EventoRepositorio();
            gestorEvento = new GestorEvento(repositorio);
            cbxTipo.DataSource = Enum.GetValues(typeof(AV.Entities.Enumerators.TipoEvento));
        }

        public FrmAgregarEvento(AV.Entities.Evento evento) : this()
        {
            lblAgregarEvento.Text = "Modificar Evento";

            idExistente = evento.Id;
            tbxNombre.Text = evento.Nombre;
            cbxTipo.SelectedItem = evento.TipoEvento;
            dtpFechaInicio.Value = evento.FechaInicio;
            dtpFechaFin.Value = evento.FechaFin;
            tbxDireccion.Text = evento.Direccion;
            dtpHoraInicio.Value = DateTime.Today + evento.HoraInicio;
            dtpHoraFin.Value = DateTime.Today + evento.HoraFin;
            nudAsistentes.Value = evento.CantidadAsistentes;

            Text = "Modificar Evento";
            btnAgregar.Text = "Guardar";
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (!ValidarDatos())
                return;
            try
            {
                AV.Entities.Evento evento = new AV.Entities.Evento()
                {
                    Id = idExistente ?? 0,
                    Nombre = tbxNombre.Text.Trim(),
                    TipoEvento = (TipoEvento)cbxTipo.SelectedItem!,
                    FechaInicio = dtpFechaInicio.Value.Date,
                    FechaFin = dtpFechaFin.Value.Date,
                    Direccion = tbxDireccion.Text.Trim(),
                    HoraInicio = dtpHoraInicio.Value.TimeOfDay,
                    HoraFin = dtpHoraFin.Value.TimeOfDay,
                    CantidadAsistentes = (int)nudAsistentes.Value
                };
                if (idExistente == null)
                    gestorEvento.GuardarEvento(evento);
                else
                    gestorEvento.ActualizarEvento(evento);

                MessageBox.Show("El evento se guardo correctamente");
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo agregar el evento " + ex.Message);
            }
        }

        private bool ValidarDatos()
        {
            if (tbxNombre.Text.Trim() == "")
            {
                MessageBox.Show("Ingrese el Nombre");
                return false;
            }
            if (tbxDireccion.Text.Trim() == "")
            {
                MessageBox.Show("Ingrese la Direccion");
                return false;
            }
            if (dtpFechaFin.Value.Date < dtpFechaInicio.Value.Date)
            {
                MessageBox.Show("La fecha final no puede ser menor que la inicial");
                return false;
            }
            if (dtpFechaFin.Value.Date == dtpFechaInicio.Value.Date && dtpHoraFin.Value.TimeOfDay <= dtpHoraInicio.Value.TimeOfDay)
            {
                MessageBox.Show("La hora final no puede ser menor a la hora inicial");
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
