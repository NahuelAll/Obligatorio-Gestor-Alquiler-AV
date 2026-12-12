using AV.Entities.Enumerators;
using System;
using System.Collections.Generic;
using System.Text;

namespace AV.Entities
{
    public class Contratacion
    {
        public int Id { get; set; }

        public DateTime Fecha { get; set; }

        public EstadoContratacion Estado { get; set; }

        public decimal ImporteTotal { get; set; }

        public string? Observacion { get; set; }

        public Solicitud Solicitud { get; set; }

        public List<SolicitudEquipo> Equipos { get; set; } = [];
    }
}
