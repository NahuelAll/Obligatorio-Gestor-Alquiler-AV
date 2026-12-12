using System;
using System.Collections.Generic;
using System.Text;

namespace AVManager.Desktop.Contratacion
{
    public class ContratacionVista
    {
        public int Id { get; set; }
        public string NombreCliente { get; set; } = "";
        public string NombreEvento { get; set; } = "";
        public DateTime FechaDesde { get; set; }
        public DateTime FechaHasta { get; set; }
        public string Estado { get; set; } = "";
        public decimal ImporteTotal { get; set; }
        public decimal SaldoPendiente { get; set; }
    }
}
