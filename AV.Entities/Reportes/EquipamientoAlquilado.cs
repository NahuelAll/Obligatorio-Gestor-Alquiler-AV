using System;
using System.Collections.Generic;
using System.Text;

namespace AV.Entities.Reportes
{
    public class EquipamientoAlquilado
    {
        public string TipoEquipamiento { get; set; } = "";
        public int UnidadesAlquiladas { get; set; }
        public int CantidadContrataciones { get; set; }
    }
}
