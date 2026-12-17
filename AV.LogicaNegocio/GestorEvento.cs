using AV.Entities;
using AV.Persistencia.Interfaces;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace AV.LogicaNegocio
{
    public class GestorEvento
    {
        private readonly IEventoRepositorio repositorio;

        public GestorEvento(IEventoRepositorio repositorio)
        {
            this.repositorio = repositorio;
        }

        public void GuardarEvento(Evento evento)
        {
            ValidarDatos(evento);
            repositorio.AgregarEvento(evento);
        }

        public void ActualizarEvento(Evento evento)
        {
            ValidarDatos(evento);
            repositorio.ModificarEvento(evento);
        }

        public void EliminarEvento(int id)
        {
            repositorio.EliminarEvento(id);
        }

        public List<Evento> LeerEventos()
        {
            return repositorio.ObtenerEventos();
        }

        private void ValidarDatos(Evento evento)
        {
            if (string.IsNullOrWhiteSpace(evento.Nombre))
                throw new Exception("El nombre del evento es obligatorio");
            if (string.IsNullOrWhiteSpace(evento.Direccion))
                throw new Exception("La direccion del evento es obligatoria");
            if (evento.CantidadAsistentes < 0)
                throw new Exception("el evento debe tener 0 o mas asistentes");
            if (evento.FechaFin < evento.FechaInicio)
                throw new Exception("La fecha de cierre no puede ser menor a la fecha de inicio");

            if (evento.Nombre.Length > 80)
                throw new Exception("El nombre no puede tener mas de 80 caracteres");

            if (evento.Direccion.Length > 150)
                throw new Exception("La direccion no puede tener mas de 150 caracteres");
        }
    }
}
