using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace AVManager.Desktop
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAcceptar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(tbxEmail.Text))
            {
                MessageBox.Show($"El campo {lblEmail.Text} es obligatorio.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                tbxEmail.Focus();
                return;
            }

            if (string.IsNullOrEmpty(tbxPassword.Text))
            {
                MessageBox.Show($"El campo {lblPassword.Text} es obligatorio.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                tbxPassword.Focus();
                return;
            }

            if(tbxEmail.Text == "admin" && tbxPassword.Text == "1234")
            {
                new FrmMain().Show();
                this.Hide();
            }

        }

        private void llblRegister_Link_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FrmRegistro frmRegistro = new();
            var result = frmRegistro.ShowDialog();
        }
    }
}
