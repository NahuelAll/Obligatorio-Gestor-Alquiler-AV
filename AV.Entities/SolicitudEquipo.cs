using System;
using System.Collections.Generic;
using System.Text;

namespace AV.Entities
{
    public class SolicitudEquipo
    {
        public int IdEquipo { get; set; }
        public string NombreEquipo { get; set; } = "";
        public int CantidadRequerida { get; set; }
        public decimal PrecioUnitario { get; set; }
    }
}
