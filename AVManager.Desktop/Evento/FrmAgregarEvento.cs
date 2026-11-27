using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AVManager.Desktop
{
    public partial class FrmAgregarEvento : Form
    {
        public FrmAgregarEvento()
        {
            InitializeComponent();
        }
        private int digitosColocados = 0;

        private void dtpHoraInicio_ValueChanged(object sender, EventArgs e)
        {

        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
