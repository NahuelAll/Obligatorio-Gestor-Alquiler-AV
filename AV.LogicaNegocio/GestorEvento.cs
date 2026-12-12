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
            if (evento.FechaFin < evento.FechaInicio)
                throw new Exception("La fecha de cierre no puede ser menor a la fecha de inicio");

            if (evento.CantidadAsistentes < 0)
                throw new Exception("La cantidad solicitada debe ser mayor o igual a cero");

            repositorio.AgregarEvento(evento);
        }

        public void ActualizarEvento(Evento evento)
        {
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
    }
}
