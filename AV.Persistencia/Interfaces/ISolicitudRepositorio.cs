using AV.Entities;
using AV.Entities.Enumerators;
using System;
using System.Collections.Generic;
using System.Text;

namespace AV.Persistencia.Interfaces
{
    public interface ISolicitudRepositorio
    {
        void AgregarSolicitud(Solicitud solicitud);
        void ModificarSolicitud(Solicitud solicitud);
        void CambiarEstado(int idSolicitud, EstadoSolicitud estado);
        List<Solicitud> ObtenerSolicitudes();
        int ObtenerDisponibilidad(int idEquipo, int idEvento);
        void AceptarSolicitud(Solicitud solicitud, Contratacion contratacion);
    }
}
