using AV.Entities;
using AV.Entities.Clientes;
using AV.Persistencia.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace AV.Persistencia
{
    public class GestorClientes
    {
        private readonly IClienteRepositorio repositorio;

        public GestorClientes(IClienteRepositorio repositorio)
        {
            this.repositorio = repositorio;
        }

        public void GuardarCliente(Cliente cliente)
        {
            repositorio.AgregarCliente(cliente);
        }

        public void ActualizarCliente(Cliente cliente)
        {
            repositorio.ActualizarCliente(cliente);
        }

        public void EliminarCliente(Guid id)
        {
            repositorio.EliminarCliente(id);
        }

        public List<Cliente> LeerClientes()
        {
            return repositorio.ObtenerClientes();
        }

        public Cliente? ObtenerClienteId(Guid id)
        {
            return repositorio.ObtenerPorId(id);
        }
    }
}
