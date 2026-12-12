using System;
using System.Collections.Generic;
using System.Text;

namespace AV.Entities
{
    public class SaldoContratacion
    {
        public int IdContratacion { get; set; }
        public required string Cliente { get; set; }
        public decimal ImporteTotal { get; set; }
        public decimal Cargos { get; set; }
        public decimal Pagos { get; set; }
        public decimal Saldo { get; set; }
    }
}
