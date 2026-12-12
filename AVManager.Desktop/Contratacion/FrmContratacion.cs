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
        private FrmMain main;
        public FrmContratacion(FrmMain FM)
        {
            InitializeComponent();
            main = FM;
        }

        private void btnModificarContratacion_Click(object sender, EventArgs e)
        {
            
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            main.AbrirFormulario(new FrmSolicitud(main));
        }
    }
}
