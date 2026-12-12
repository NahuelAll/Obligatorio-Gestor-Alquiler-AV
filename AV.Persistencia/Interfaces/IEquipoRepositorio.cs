using AV.Persistencia.Interfaces;
using AV.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace AV.Persistencia.Interfaces
{
    public interface IEquipoRepositorio
    {
        void AgregarEquipo(Equipo equipo);
        void ModificarEquipo(Equipo equipo);
        void EliminarEquipo(Equipo equipo);
        List<Equipo> ObtenerEquipos();
    }
}
