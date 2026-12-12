using System;
using System.Collections.Generic;
using System.Text;

namespace AV.Entities.Reportes
{
    public class CuentasPorCobrar
    {
        public int IdContratacion { get; set; }
        public string Cliente { get; set; } = "";
        public decimal ImporteTotal { get; set; }
        public decimal Cargos { get; set; }
        public decimal Pagos { get; set; }
        public decimal SaldoPendiente
        {
            get { return ImporteTotal + Cargos - Pagos; }
        }
    }
}
