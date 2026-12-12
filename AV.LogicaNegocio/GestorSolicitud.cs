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

        public Contratacion AceptarSolicitud(Solicitud solicitud)
        {
            AlertaEstado(solicitud);
            if (solicitud.FechaDesde == default || solicitud.FechaHasta == default)
                throw new Exception("La solicitud no tiene fechas, recarga");

            foreach (SolicitudEquipo solicitudEquipo in solicitud.Equipos)
            {
                if (solicitudEquipo.PrecioUnitario < 0)
                    throw new Exception("El precio de " + solicitudEquipo.NombreEquipo + " no puede ser negativo");

                int disponible = repositorio.ObtenerDisponibilidad(solicitudEquipo.IdEquipo, solicitud.IdEvento);
                if (disponible < solicitudEquipo.CantidadRequerida)
                {
                    if (disponible < 0)
                        disponible = 0;

                    throw new Exception("No hay disponibilidad de " + solicitudEquipo.NombreEquipo + " para esas fechas. Pedido: " + solicitudEquipo.CantidadRequerida +
                                        ", disponible: " + disponible);
                }
            }

            int dias = (solicitud.FechaHasta.Date - solicitud.FechaDesde.Date).Days + 1;
            decimal importeTotal = 0;
            foreach (SolicitudEquipo solicitudEquipo in solicitud.Equipos)
                importeTotal = importeTotal + solicitudEquipo.PrecioUnitario * solicitudEquipo.CantidadRequerida * dias;

            Contratacion contratacion = new Contratacion()
            {
                Fecha = DateTime.Today,
                Estado = EstadoContratacion.Acceptada,
                ImporteTotal = importeTotal,
                Solicitud = solicitud,
                Equipos = solicitud.Equipos
            };
            repositorio.AceptarSolicitud(solicitud, contratacion);
            return contratacion;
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
                throw new Exception("Solo se pueden acceptar, cancelar, rechazar u modificar solicitudes que esten pendientes o modificadas");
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
