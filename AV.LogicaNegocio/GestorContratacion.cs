using AV.Entities;
using AV.Persistencia.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace AV.LogicaNegocio
{
    public class GestorContratacion
    {
        private readonly IContratacionRepositorio repositorio;

        public GestorContratacion(IContratacionRepositorio repositorio)
        {
            this.repositorio = repositorio;
        }

        public List<Contratacion> LeerContrataciones()
        {
            return repositorio.ObtenerContrataciones();
        }
    }
}
