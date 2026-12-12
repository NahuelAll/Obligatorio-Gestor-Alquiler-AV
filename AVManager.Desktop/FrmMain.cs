using AVManager.Desktop.Contratacion;
using AVManager.Desktop.Depositos;
using AVManager.Desktop.Equipos;
using AVManager.Desktop.Evento;

namespace AVManager.Desktop
{
    public partial class FrmMain : Form
    {
        public FrmMain()
        {
            InitializeComponent();
            AbrirFormulario(new FrmClientes());
        }

        internal void AbrirFormulario(Form formulario)
        {
            panelForms.Controls.Clear();

            formulario.TopLevel = false;
            formulario.FormBorderStyle = FormBorderStyle.None;
            formulario.Dock = DockStyle.Fill;

            panelForms.Controls.Add(formulario);
            formulario.Show();
        }

        private void btnContratacion_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmContratacion());
        }

        private void btnClientes_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmClientes());

        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnSolicitud_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmSolicitud(this));
        }

        private void btnEquipo_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmEquipo());
        }

        private void btnPagos_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmPagos());
        }

        private void btnEvento_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmEvento());
        }

        private void btnDeposito_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmDepositos());
        }

        private void btnReporte_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new frmReporte());
        }
    }
}
