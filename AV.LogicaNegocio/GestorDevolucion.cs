using AV.Entities;
using AV.Entities.Enumerators;
using AV.Persistencia.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace AV.LogicaNegocio
{
    public class GestorDevolucion
    {
        private readonly IDevolucionRepositorio repositorio;
        public GestorDevolucion(IDevolucionRepositorio repositorio)
        {
            this.repositorio = repositorio;
        }

        public List<SolicitudEquipo> LeerEquiposContratados(int idContratacion)
        {
            return repositorio.ObtenerEquiposContratados(idContratacion);
        }

        public void RegistrarDevolucion(Devolucion devolucion)
        {
            if (devolucion.IdContratacion <= 0)
                throw new Exception("Debe seleccionar una contratacion");
            if (!Enum.IsDefined(typeof(MetodoDevolucion), devolucion.Metodo))
                throw new Exception("Debe seleccionar el metodo de devolucion");
            if (devolucion.Equipos.Count == 0)
                throw new Exception("Debe registrar el estado de los equipos devueltos");

            List<string> equiposVistos = new List<string>();
            for (int i = 0; i < devolucion.Equipos.Count; i++)
            {
                DevolucionEquipo devolucionEquipo = devolucion.Equipos[i];
                if (devolucionEquipo.Cantidad <= 0)
                    throw new Exception("La cantidad debe ser mayor a cero");
                if (devolucionEquipo.Cargo < 0)
                    throw new Exception("El cargo no puede ser negativo");
                if (devolucionEquipo.Estado == EstadoDevolucion.Correcto && devolucionEquipo.Cargo > 0)
                    throw new Exception("Un equipo recibido correcto no puede tener cargo adicional");

                string clave = devolucionEquipo.IdEquipo + "-.-" + devolucionEquipo.Estado;
                if (equiposVistos.Contains(clave))
                    throw new Exception("Hay un equipo repetido con el mismo estado: " + devolucionEquipo.NombreEquipo);

                equiposVistos.Add(clave);
            }

            List<SolicitudEquipo> contratados = repositorio.ObtenerEquiposContratados(devolucion.IdContratacion);
            if (contratados.Count == 0)
                throw new Exception("La contratacion no existe o no tiene equipos");

            for (int i = 0; i < contratados.Count; i++)
            {
                SolicitudEquipo contratado = contratados[i];
                int devuelto = 0;
                for (int x = 0; x < devolucion.Equipos.Count; x++)
                {
                    if (devolucion.Equipos[x].IdEquipo == contratado.IdEquipo)
                        devuelto += devolucion.Equipos[x].Cantidad;
                }
                if (devuelto != contratado.CantidadRequerida)
                    throw new Exception("De " + contratado.NombreEquipo + " se contrataron " + contratado.CantidadRequerida + " y se registraron " + devuelto);
            }
            for (int i = 0; i < devolucion.Equipos.Count; i++)
            {
                bool pertenece = false;
                for (int x = 0; x < contratados.Count; x++)
                {
                    if (contratados[x].IdEquipo == devolucion.Equipos[i].IdEquipo)
                    {
                        pertenece = true;
                        break;
                    }
                }
                if (!pertenece)
                    throw new Exception("El equipo " + devolucion.Equipos[i].NombreEquipo +
                        " no pertenece a la contratacion");
            }
            repositorio.AgregarDevolucion(devolucion);
        }
    }
}
