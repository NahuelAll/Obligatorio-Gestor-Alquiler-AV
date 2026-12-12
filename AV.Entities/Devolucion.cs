using AV.Entities.Enumerators;
using System;
using System.Collections.Generic;
using System.Text;

namespace AV.Entities
{
    public class Devolucion
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; } = DateTime.Today;
        public MetodoDevolucion Metodo { get; set; }
        public string? Observacion { get; set; }
        public int IdContratacion { get; set; }
        public List<DevolucionEquipo> Equipos { get; set; } = new List<DevolucionEquipo>();
    }
}
