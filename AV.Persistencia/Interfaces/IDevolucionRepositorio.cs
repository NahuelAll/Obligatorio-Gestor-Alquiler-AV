using AV.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace AV.Persistencia.Interfaces
{
    public interface IDevolucionRepositorio
    {
        void AgregarDevolucion(Devolucion devolucion);
        List<SolicitudEquipo> ObtenerEquiposContratados(int idContrat);
    }
}
