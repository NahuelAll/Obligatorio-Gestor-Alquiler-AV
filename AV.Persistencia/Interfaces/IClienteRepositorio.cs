using AV.Entities.Clientes;
using System;
using System.Collections.Generic;
using System.Text;

namespace AV.Persistencia.Interfaces
{
    public interface IClienteRepositorio
    {
        void AgregarCliente(Cliente cliente);
        List<Cliente> ObtenerClientes();
        void ActualizarCliente(Cliente cliente);
        void EliminarCliente(Guid id);
    }
}
