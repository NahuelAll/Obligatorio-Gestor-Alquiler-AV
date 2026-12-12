using System;
using System.Collections.Generic;
using System.Text;

namespace AV.Entities.Reportes
{
    public class DisponibilidadEquipamiento
    {
        public string Deposito { get; set; } = "";
        public string TipoEquipamiento { get; set; } = "";
        public int CantidadTotal { get; set; }
        public int CantidadComprometida { get; set; }
        public int CantidadDisponible
        {
            get { return CantidadTotal - CantidadComprometida; }
        }
    }
}
