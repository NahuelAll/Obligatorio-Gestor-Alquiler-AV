using System;
using System.Collections.Generic;
using System.Text;

namespace AV.Entities
{
    public class SolicitudEquipo
    {
        public int Id { get; set; }

        public Equipo Equipo { get; set; }

        public int CantidadRequerida { get; set; }
    }
}
