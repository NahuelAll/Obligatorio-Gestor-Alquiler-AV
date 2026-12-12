using System;
using System.Collections.Generic;
using System.Text;

namespace AV.Entities.Reportes
{
    public class ContratacionesPorCliente
    {
        public string Cliente { get; set; } = "";
        public int CantidadContrataciones { get; set; }
        public decimal ImporteTotal { get; set; }
        public string Periodo { get; set; } = "";
    }
}
