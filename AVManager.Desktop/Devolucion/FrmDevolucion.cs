using AV.Data.Repositorios;
using AV.Entities;
using AV.Entities.Enumerators;
using AV.LogicaNegocio;
using AV.Persistencia.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Xml.Linq;

namespace AVManager.Desktop.Devolucion
{
    public partial class FrmDevolucion : Form
    {
        GestorDevolucion gestorDevolucion;
        int idContratacion;
        List<SolicitudEquipo> contratados = new List<SolicitudEquipo>();
        List<DevolucionEquipo> lineas = new List<DevolucionEquipo>();
        public FrmDevolucion(int idContratacion)
        {
            InitializeComponent();
            DevolucionRepositorio repositorio = new DevolucionRepositorio();
            gestorDevolucion = new GestorDevolucion(repositorio);
            this.idContratacion = idContratacion;
            lblContratacion.Text = "Contratacion #" + idContratacion;
            cbxMetodo.DataSource = Enum.GetValues(typeof(MetodoDevolucion));
            cbxEstado.DataSource = Enum.GetValues(typeof(EstadoDevolucion));
            cbxEstado.SelectedIndexChanged += cbxEstado_SelectedIndexChanged;
            ActualizarCargo();
            dtpFecha.MaxDate = DateTime.Today;
            dtpFecha.Value = DateTime.Today;

            try
            {
                contratados = gestorDevolucion.LeerEquiposContratados(idContratacion);
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudieron cargar los equipos: " + ex.Message);
            }

            cbxEquipo.DisplayMember = "NombreEquipo";
            cbxEquipo.ValueMember = "IdEquipo";
            cbxEquipo.DataSource = contratados;
            if (contratados.Count == 0)
            {
                btnAgregarLinea.Enabled = false;
                btnTodoCorrecto.Enabled = false;
                btnGuardar.Enabled = false;
            }

            btnAgregarLinea.Click += btnAgregarLinea_Click;
            btnTodoCorrecto.Click += btnTodoCorrecto_Click;
            btnQuitarLinea.Click += btnQuitarLinea_Click;
            btnGuardar.Click += btnGuardar_Click;
            btnCancelar.Click += btnCancelar_Click;
            cbxEquipo.SelectedIndexChanged += cbxEquipo_SelectedIndexChanged;

            MostrarDatos();
            ActualizarDetalle();
        }

        private void ActualizarCargo()
        {
            bool conIncidencia = cbxEstado.SelectedItem is EstadoDevolucion estado && estado != EstadoDevolucion.Correcto;
            nudCargo.Enabled = conIncidencia;
            if (!conIncidencia)
                nudCargo.Value = 0;
        }

        private void MostrarDatos()
        {
            Vista_DataGridView(lineas);
        }

        private void Vista_DataGridView(List<DevolucionEquipo> equipos)
        {
            dgvLineas.Columns.Clear();
            dgvLineas.AutoGenerateColumns = false;
            dgvLineas.ReadOnly = true;
            dgvLineas.MultiSelect = false;
            dgvLineas.AllowUserToAddRows = false;
            dgvLineas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            AgregarColumna("NombreEquipo", "Equipo");
            AgregarColumna("Estado", "Estado");
            AgregarColumna("Cantidad", "Cantidad");
            AgregarColumna("Observacion", "Detalle");
            AgregarColumna("Cargo", "Cargo adicional");

            dgvLineas.Columns["Cargo"].DefaultCellStyle.Format = "N2";
            dgvLineas.DataSource = null;
            dgvLineas.DataSource = equipos;
        }

        private void AgregarColumna(string propiedad, string textoMuestra)
        {
            DataGridViewTextBoxColumn columna = new DataGridViewTextBoxColumn()
            {
                Name = propiedad,
                DataPropertyName = propiedad,
                HeaderText = textoMuestra,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            };
            dgvLineas.Columns.Add(columna);
        }

        private int CantidadRegistrada(int idEquipo)
        {
            int total = 0;

            foreach (DevolucionEquipo linea in lineas)
            {
                if (linea.IdEquipo == idEquipo)
                    total = total + linea.Cantidad;
            }
            return total;
        }

        private void ActualizarDetalle()
        {
            SolicitudEquipo? contratado = cbxEquipo.SelectedItem as SolicitudEquipo;
            if (contratado == null)
            {
                lblDetalleEquipo.Text = "";
                return;
            }

            int registrado = CantidadRegistrada(contratado.IdEquipo);
            int falta = contratado.CantidadRequerida - registrado;
            lblDetalleEquipo.Text = "Contratado: " + contratado.CantidadRequerida +
                " | Registrado: " + registrado +
                " | Falta: " + falta;

            if (falta > 0)
            {
                nudCantidad.Maximum = falta;
                nudCantidad.Value = falta;
            }
        }

        private void cbxEquipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            ActualizarDetalle();
        }

        private void btnAgregarLinea_Click(object sender, EventArgs e)
        {
            SolicitudEquipo? contratado = cbxEquipo.SelectedItem as SolicitudEquipo;

            if (contratado == null)
            {
                MessageBox.Show("Seleccione un equipo");
                return;
            }
            if (cbxEstado.SelectedItem == null)
            {
                MessageBox.Show("Seleccione el estado en que se recibio");
                return;
            }
            EstadoDevolucion estado = (EstadoDevolucion)cbxEstado.SelectedItem;
            int cantidad = (int)nudCantidad.Value;
            foreach (DevolucionEquipo linea in lineas)
            {
                if (linea.IdEquipo == contratado.IdEquipo && linea.Estado == estado)
                {
                    MessageBox.Show("Ese equipo ya tiene una linea con ese estado");
                    return;
                }
            }

            if (CantidadRegistrada(contratado.IdEquipo) + cantidad > contratado.CantidadRequerida)
            {
                MessageBox.Show("La cantidad supera lo contratado");
                return;
            }
            string detalle = tbxDetalle.Text.Trim();
            string? observacion = null;
            if (detalle != "")
                observacion = detalle;
            DevolucionEquipo nueva = new DevolucionEquipo()
            {
                IdEquipo = contratado.IdEquipo,
                NombreEquipo = contratado.NombreEquipo,
                Cantidad = cantidad,
                Estado = estado,
                Observacion = observacion,
                Cargo = nudCargo.Value
            };
            lineas.Add(nueva);
            nudCargo.Value = 0;
            tbxDetalle.Text = string.Empty;
            MostrarDatos();
            ActualizarDetalle();
        }

        private void btnTodoCorrecto_Click(object sender, EventArgs e)
        {
            lineas.Clear();
            foreach (SolicitudEquipo contratado in contratados)
            {
                DevolucionEquipo linea = new DevolucionEquipo()
                {
                    IdEquipo = contratado.IdEquipo,
                    NombreEquipo = contratado.NombreEquipo,
                    Cantidad = contratado.CantidadRequerida,
                    Estado = EstadoDevolucion.Correcto
                };
                lineas.Add(linea);
            }
            MostrarDatos();
            ActualizarDetalle();
        }

        private void btnQuitarLinea_Click(object sender, EventArgs e)
        {
            if (dgvLineas.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione la linea que quiere quitar");
                return;
            }
            DevolucionEquipo? linea = dgvLineas.SelectedRows[0].DataBoundItem as DevolucionEquipo;
            if (linea == null)
                return;
            lineas.Remove(linea);
            MostrarDatos();
            ActualizarDetalle();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (cbxMetodo.SelectedItem == null)
            {
                MessageBox.Show("Seleccione el metodo de devolucion");
                return;
            }

            MetodoDevolucion metodo = (MetodoDevolucion)cbxMetodo.SelectedItem;
            string observacion = tbxObservacion.Text.Trim();

            AV.Entities.Devolucion devolucion = new AV.Entities.Devolucion()
            {
                IdContratacion = idContratacion,
                Fecha = dtpFecha.Value.Date,
                Metodo = metodo,
                Equipos = lineas
            };

            if (observacion != "")
                devolucion.Observacion = observacion;

            try
            {
                gestorDevolucion.RegistrarDevolucion(devolucion);

                MessageBox.Show("La devolucion se registro correctamente");
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo registrar la devolucion: " + ex.Message);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void cbxEstado_SelectedIndexChanged(object sender, EventArgs e)
        {
            ActualizarCargo();
        }
    }
}