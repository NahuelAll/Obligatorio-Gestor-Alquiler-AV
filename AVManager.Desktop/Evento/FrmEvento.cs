using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AVManager.Desktop.Evento
{
    public partial class FrmEvento : Form
    {
        public FrmEvento()
        {
            InitializeComponent();
        }

        private void btnAgregarEvento_Click(object sender, EventArgs e)
        {
            new FrmAgregarEvento().Show();
        }
    }
}
