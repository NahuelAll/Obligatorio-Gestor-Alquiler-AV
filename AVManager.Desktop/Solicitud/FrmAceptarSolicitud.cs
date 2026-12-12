using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using AV.Data.Repositorios;
using AV.LogicaNegocio;

namespace AVManager.Desktop.Solicitud
{
    public partial class FrmAceptarSolicitud : Form
    {
        private GestorSolicitud gestorSolicitud;
        private AV.Entities.Solicitud solicitud;

        public FrmAceptarSolicitud(AV.Entities.Solicitud solicitud)
        {
            InitializeComponent();
            SolicitudRepositorio repositorio = new SolicitudRepositorio();
            gestorSolicitud = new GestorSolicitud(repositorio);
            this.solicitud = solicitud;
            MostrarDatos();
        }

        private void MostrarDatos()
        {
            int dias = (solicitud.FechaHasta.Date - solicitud.FechaDesde.Date).Days + 1;
            lblInfo.Text = "Solicitud " + solicitud.Id + " - " + solicitud.NombreCliente + "\n" +
                           "Del " + solicitud.FechaDesde.ToString("dd/MM/yyyy") + " al " + solicitud.FechaHasta.ToString("dd/MM/yyyy") + " (" + dias + " dias)\n" +
                           "Indica el precio por unidad y por dia de cada equipo";

            dgvPrecios.Columns.Clear();
            dgvPrecios.AutoGenerateColumns = false;
            dgvPrecios.AllowUserToAddRows = false;
            dgvPrecios.RowHeadersVisible = false;

            AgregarColumna("Equipo", "Equipo", true);
            AgregarColumna("Cantidad", "Cantidad", true);
            AgregarColumna("Precio", "Precio unitario", false);

            foreach (AV.Entities.SolicitudEquipo equipo in solicitud.Equipos)
                dgvPrecios.Rows.Add(equipo.NombreEquipo, equipo.CantidadRequerida, equipo.PrecioUnitario.ToString("0.00"));
        }

        private void AgregarColumna(string nombre, string textoMuestra, bool soloLectura)
        {
            DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn()
            {
                Name = nombre,
                HeaderText = textoMuestra,
                ReadOnly = soloLectura,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            };
            dgvPrecios.Columns.Add(column);
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            dgvPrecios.EndEdit();
            try
            {
                for (int i = 0; i < solicitud.Equipos.Count; i++)
                {
                    string texto = Convert.ToString(dgvPrecios.Rows[i].Cells["Precio"].Value) ?? "";
                    if (!decimal.TryParse(texto, out decimal precio))
                    {
                        MessageBox.Show("El precio de " + solicitud.Equipos[i].NombreEquipo + " no es valido");
                        return;
                    }
                    solicitud.Equipos[i].PrecioUnitario = precio;
                }

                AV.Entities.Contratacion contratacion = gestorSolicitud.AceptarSolicitud(solicitud);
                MessageBox.Show("Solicitud aceptada. Contratacion Nro " + contratacion.Id + " por un importe de " + contratacion.ImporteTotal.ToString("N2"));
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo aceptar la solicitud " + ex.Message);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}