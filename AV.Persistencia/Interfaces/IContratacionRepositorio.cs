using AV.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace AV.Persistencia.Interfaces
{
    public interface IContratacionRepositorio
    {
        void AgregarContratacion(Contratacion contratacion);

        void ModificarContratacion(Contratacion contratacion);

        List<Contratacion> ObtenerContrataciones();

        Contratacion ObtenerContratacionPorId(int id);
    }
}
