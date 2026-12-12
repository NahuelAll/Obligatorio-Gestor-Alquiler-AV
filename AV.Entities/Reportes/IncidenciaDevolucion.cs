using System;
using System.Collections.Generic;
using System.Text;

namespace AV.Entities.Reportes
{
    public class IncidenciaDevolucion
    {
        public string Equipamiento { get; set; } = "";
        public int CantidadDevoluciones { get; set; }
        public string TipoIncidencia { get; set; } = "";
        public decimal CargosAdicionales { get; set; }
    }
}
