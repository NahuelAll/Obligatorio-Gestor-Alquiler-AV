using AV.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace AV.Persistencia.Interfaces
{
    public interface IEventoRepositorio
    {
        void AgregarEvento(Evento evento);
        void EliminarEvento(int id);
        void ModificarEvento(Evento evento);
        List<Evento> ObtenerEventos();
    }
}
