using AV.Entities.Enumerators;
using System;
using System.Collections.Generic;
using System.Text;

namespace AV.Entities
{
    public class DevolucionEquipo
    {
        public int IdEquipo { get; set; }
        public string NombreEquipo { get; set; } = "";
        public int Cantidad { get; set; }
        public EstadoDevolucion Estado { get; set; }
        public string? Observacion { get; set; }
        public decimal Cargo { get; set; }
    }
}
