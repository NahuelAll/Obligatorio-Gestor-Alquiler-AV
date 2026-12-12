using AV.Entities;
using AV.Persistencia.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace AV.LogicaNegocio
{
    public class GestorEquipo
    {
        private readonly IEquipoRepositorio equipoRepositorio;
        public GestorEquipo(IEquipoRepositorio ER)
        {
            this.equipoRepositorio = ER;
        }
        public void AgregarEquipo(Equipo equipo)
        {
            equipoRepositorio.AgregarEquipo(equipo);
        }
        public void ModificarEquipo(Equipo equipo)
        {
            equipoRepositorio.ModificarEquipo(equipo);
        }
        public void EliminarEquipo(Equipo equipo)
        {
            equipoRepositorio.EliminarEquipo(equipo);
        }
        public List<Equipo> ObtenerEquipos()
        {
            return equipoRepositorio.ObtenerEquipos();
        }
    }
}
