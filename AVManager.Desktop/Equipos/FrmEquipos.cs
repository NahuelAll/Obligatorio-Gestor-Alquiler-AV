using AVManager.Desktop.Equipos;

namespace AVManager.Desktop
{
    public partial class FrmEquipo : Form
    {
        public FrmEquipo()
        {
            InitializeComponent();
        }

        private void btnAgregarEquipo_Click(object sender, EventArgs e)
        {
            new FrmAgregarEquipo(this).Show();
        }
    }
}
