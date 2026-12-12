using AV.Entities;
using AV.Entities.Enumerators;
using AV.Persistencia.Interfaces;

namespace AV.LogicaNegocio
{
    public class GestorSolicitud
    {
        private readonly ISolicitudRepositorio repositorio;

        public GestorSolicitud(ISolicitudRepositorio repositorio)
        {
            this.repositorio = repositorio;
        }

        public void RegistrarSolicitud(Solicitud solicitud)
        {
            ValidaDatos(solicitud);
            solicitud.Estado = EstadoSolicitud.Pendiente;
            repositorio.AgregarSolicitud(solicitud);
        }

        public void ModificarSolicitud(Solicitud solicitud)
        {
            AlertaEstado(solicitud);
            ValidaDatos(solicitud);
            repositorio.ModificarSolicitud(solicitud);
        }

        public void RechazarSolicitud(Solicitud solicitud)
        {
            AlertaEstado(solicitud);
            repositorio.CambiarEstado(solicitud.Id, EstadoSolicitud.Rechazada);
        }

        public void CancelarSolicitud(Solicitud solicitud)
        {
            AlertaEstado(solicitud);
            repositorio.CambiarEstado(solicitud.Id, EstadoSolicitud.Cancelada);
        }

        public List<Solicitud> LeerSolicitudes()
        {
            return repositorio.ObtenerSolicitudes();
        }

        public void AlertaEstado(Solicitud solicitud)
        {
            if (solicitud.Estado != EstadoSolicitud.Pendiente && solicitud.Estado != EstadoSolicitud.Modificada)
                throw new Exception("Solo se pueden cancelar, rechazar u modificar solicitudes que esten pendientes o modificadas");
        }

        private void ValidaDatos(Solicitud solicitud)
        {
            if (solicitud.IdCliente == Guid.Empty)
                throw new Exception("Selecciona un Cliente");
            if (solicitud.IdEvento <= 0)
                throw new Exception("Selecciona un Evento");
            if (solicitud.Equipos.Count == 0)
                throw new Exception("Debe de solicitar minimo 1 equipo");

            List<int> equiposVistos = new List<int>();
            for (int i = 0; i < solicitud.Equipos.Count; i++)
            {
                SolicitudEquipo solicitudEquipo = solicitud.Equipos[i];
                if (solicitudEquipo.CantidadRequerida <= 0)
                    throw new Exception("Debe asignar una cantidad mayor a 0");
                if (equiposVistos.Contains(solicitudEquipo.IdEquipo))
                    throw new Exception("Hay un equipo repetido en la solicitud");
                equiposVistos.Add(solicitudEquipo.IdEquipo);
            }
        }
    }
}
