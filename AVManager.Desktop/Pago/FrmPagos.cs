using AV.Data.Repositorios;
using AV.Entities;
using AV.LogicaNegocio;
using AVManager.Desktop.Pago;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AVManager.Desktop
{
    public partial class FrmPagos : Form
    {
        GestorPagos gestorPagos;
        public FrmPagos()
        {
            InitializeComponent();
            PagoRepositorio repositorio = new PagoRepositorio();
            gestorPagos = new GestorPagos(repositorio);
            dgvPagos.CellContentClick += DgvCellContentGrid;
            MostrarPagos();
        }

        private void MostrarPagos()
        {
            Vista_DataGridView(gestorPagos.LeerPagos());
        }

        private void Vista_DataGridView(List<AV.Entities.Pago> pagos)
        {
            dgvPagos.Columns.Clear();
            dgvPagos.AutoGenerateColumns = false;
            dgvPagos.ReadOnly = true;
            dgvPagos.MultiSelect = false;
            dgvPagos.AllowUserToAddRows = false;
            dgvPagos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            AgregarColumna("Id", "Nro de pago");
            AgregarColumna("IdContratacion", "Contratacion");
            AgregarColumna("Fecha", "Fecha", "dd/MM/yyyy");
            AgregarColumna("Monto", "Monto", "N2");
            AgregarColumna("MedioPago", "Medio de pago");
            AgregarBtnEnGrilla("Pagar");

            dgvPagos.DataSource = pagos;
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

            dgvPagos.Columns.Add(column);
        }

        private void AgregarBtnEnGrilla(string texto)
        {
            DataGridViewButtonColumn columnBtn = new DataGridViewButtonColumn()
            {
                Name = $"btn{texto}",
                Text = texto,
                HeaderText = string.Empty,
                UseColumnTextForButtonValue = true
            };
            dgvPagos.Columns.Add(columnBtn);
        }

        private void DgvCellContentGrid(object? sender, DataGridViewCellEventArgs args)
        {
            if (args.RowIndex < 0)
                return;

            string columna = dgvPagos.Columns[args.ColumnIndex].Name;
            AV.Entities.Pago? pago = dgvPagos.Rows[args.RowIndex].DataBoundItem as AV.Entities.Pago;
            if (pago == null)
                return;

            switch (columna)
            {
                case "btnPagar":
                    FrmAgregarPagos frmAgregarPagos = new FrmAgregarPagos(pago.IdContratacion);
                    frmAgregarPagos.ShowDialog();
                    MostrarPagos();
                    break;
            }
        }

        private void btnAgregarPago_Click(object sender, EventArgs e)
        {
            FrmAgregarPagos frmAgregarPagos = new FrmAgregarPagos();
            frmAgregarPagos.ShowDialog();
            MostrarPagos();
        }
        private void btnConsultarSaldo_Click(object sender, EventArgs e)
        {
            if (dgvPagos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Sin pago Seleccionada");
                return;
            }

            AV.Entities.Pago pago = (AV.Entities.Pago)dgvPagos.CurrentRow.DataBoundItem;
            AV.Entities.SaldoContratacion saldo = gestorPagos.ObtenerSaldo(pago.IdContratacion);
            if(saldo == null)
            {
                MessageBox.Show("No existe contrato");
                return;
            }

            MessageBox.Show($"Importe: {saldo.ImporteTotal.ToString()} \n Cargo: {saldo.Cargos.ToString()} \n Pagos: {saldo.Pagos.ToString()} \n Saldo Pendiente: {saldo.Saldo.ToString()}");
        }
    }
}
