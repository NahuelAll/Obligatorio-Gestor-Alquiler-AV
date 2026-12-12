using AV.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace AV.Persistencia.Interfaces
{
    public interface IContratacionRepositorio
    {
        List<Contratacion> ObtenerContrataciones();
    }
}
