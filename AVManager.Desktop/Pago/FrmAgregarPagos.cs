using AV.Data.Repositorios;
using AV.Entities.Enumerators;
using AV.LogicaNegocio;

namespace AVManager.Desktop.Pago
{
    public partial class FrmAgregarPagos : Form
    {
        private GestorPagos gestorPagos;
        public FrmAgregarPagos()
        {
            InitializeComponent();
            PagoRepositorio repositorio = new PagoRepositorio();
            gestorPagos = new GestorPagos(repositorio);
            cbxMedioPago.DataSource = Enum.GetValues(typeof(MedioPago));
        }

        public FrmAgregarPagos(int idContratacion) : this()
        {
            nudContratacion.Value = idContratacion;
            nudContratacion.Enabled = false;
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            int idContratacion = (int)nudContratacion.Value;
            if (cbxMedioPago.SelectedItem == null)
            {
                MessageBox.Show("Elige un metodo de pago primero");
                return;
            }

            try
            {
                AV.Entities.Pago pago = new AV.Entities.Pago()
                {
                    IdContratacion = idContratacion,
                    Fecha = dtpFecha.Value.Date,
                    Monto = nudMonto.Value,
                    MedioPago = (MedioPago)cbxMedioPago.SelectedItem
                };
                gestorPagos.RegistrarPagos(pago);
                MessageBox.Show("El pago se guardo correctamente");
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo guardar el pago " + ex.Message);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
