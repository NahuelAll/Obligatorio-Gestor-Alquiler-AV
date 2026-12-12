using AV.Entities.Clientes;
using AV.Entities.Enumerators;
using System;
using System.Collections.Generic;
using System.Text;

namespace AV.Entities
{
    public class Solicitud
    {
        public int Id { get; set; }

        public DateTime Fecha { get; set; } = DateTime.UtcNow;

        public EstadoSolicitud Estado { get; set; }
        public Guid IdCliente { get; set; }
        public int IdEvento { get; set; }
        public List<SolicitudEquipo> Equipos { get; set; } = new List<SolicitudEquipo>();
        public string NombreCliente { get; set; } = "";
        public string NombreEvento { get; set; } = "";
        public string ResumenEquipos { get; set; } = "";
        public DateTime FechaDesde { get; set; }
        public DateTime FechaHasta { get; set; }
    }
}
