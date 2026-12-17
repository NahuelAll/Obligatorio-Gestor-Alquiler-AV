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
            ValidarDatos(equipo);
            equipoRepositorio.AgregarEquipo(equipo);
        }
        public void ModificarEquipo(Equipo equipo)
        {
            ValidarDatos(equipo);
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

        private void ValidarDatos(Equipo equipo)
        {
            if (string.IsNullOrWhiteSpace(equipo.NumeroSerie))
                throw new Exception("El Numero de Serie del equipo es obligatorio");
            if (string.IsNullOrWhiteSpace(equipo.Nombre))
                throw new Exception("El nombre del equipo es obligatoria");
            if (string.IsNullOrWhiteSpace(equipo.Modelo))
                throw new Exception("El modelo del equipo es obligatoria");
            if (string.IsNullOrWhiteSpace(equipo.Marca))
                throw new Exception("La marca del equipo es obligatoria");

            if (equipo.Precio < 0)
                throw new Exception("Precio Invalido");

            if (equipo.NumeroSerie.Length > 20)
                throw new Exception("El numero de serie no puede tener mas de 20 caracteres");
            if (equipo.Nombre.Length > 60)
                throw new Exception("El nombre no puede tener mas de 60 caracteres");
            if (equipo.Modelo.Length > 50)
                throw new Exception("El modelo no puede tener mas de 50 caracteres");
            if (equipo.Marca.Length > 50)
                throw new Exception("El marca no puede tener mas de 50 caracteres");
        }
    }
}
