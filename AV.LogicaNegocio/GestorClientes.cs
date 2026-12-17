using AV.Entities;
using AV.Entities.Clientes;
using AV.Persistencia.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace AV.LogicaNegocio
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
            ValidarDatos(cliente);
            repositorio.AgregarCliente(cliente);
        }

        public void ActualizarCliente(Cliente cliente)
        {
            ValidarDatos(cliente);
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

        private void ValidarDatos(Cliente cliente)
        {
            if (string.IsNullOrWhiteSpace(cliente.Email))
                throw new Exception("El email del cliente es obligatorio");
            if (string.IsNullOrWhiteSpace(cliente.Telefono))
                throw new Exception("El telefono del cliente obligatoria");

            if (cliente is ClienteParticular particular)
            {
                if (string.IsNullOrWhiteSpace(particular.CI))
                    throw new Exception("La cedula del cliente es obligatorio");
                if (string.IsNullOrWhiteSpace(particular.Nombre))
                    throw new Exception("El nombre del cliente es obligatorio");
                if (string.IsNullOrWhiteSpace(particular.Apellido))
                    throw new Exception("El apellido del cliente es obligatorio");

                if (particular.Nombre.Length > 50)
                    throw new Exception("El nombre no puede tener mas de 50 caracteres");
                if (particular.Apellido.Length > 50)
                    throw new Exception("El apellido no puede tener mas de 50 caracteres");
            }
            else if(cliente is Empresa empresa)
            {
                if (string.IsNullOrWhiteSpace(empresa.RUT))
                    throw new Exception("el RUT de la empresa es obligatorio");
                if (string.IsNullOrWhiteSpace(empresa.RazonSocial))
                    throw new Exception("La razon social es obligatorio");

                if (empresa.RUT.Length > 12)
                    throw new Exception("El RUT no debe ser mayor que 12 caracteres");
                if (empresa.RazonSocial.Length > 60)
                    throw new Exception("La razon social tiene un maximo de 60 caracteres");
            }
            else if (cliente is Organizacion organizacion)
            {
                if (string.IsNullOrWhiteSpace(organizacion.RUT))
                    throw new Exception("el RUT de la empresa es obligatorio");
                if (string.IsNullOrWhiteSpace(organizacion.NombreOrganizacion))
                    throw new Exception("el nombre es obligatorio");

                if (organizacion.RUT.Length > 12)
                    throw new Exception("El RUT no debe ser mayor que 12 caracteres");
                if (organizacion.NombreOrganizacion.Length > 60)
                    throw new Exception("El nombre no debe ser mayor a 60 caracteres");
                if (organizacion.Proposito.Length > 200)
                    throw new Exception("Proposito demasiado largo, el limite son 200 caracteres");
            }
        }
    }
}
