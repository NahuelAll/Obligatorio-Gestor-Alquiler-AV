using AV.Entities;
using AV.Persistencia.Interfaces;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace AV.LogicaNegocio
{
    
    public class GestorDeposito
    {
        private readonly IDepositoRepositorio repositorio;
        public GestorDeposito(IDepositoRepositorio repositorio)
        {
            this.repositorio = repositorio;
        }

        public void GuardarDeposito(Deposito deposito)
        {
            ValidarDatos(deposito);
            repositorio.AgregarDeposito(deposito);
        }

        public void ActualizarDeposito(Deposito deposito)
        {
            ValidarDatos(deposito);
            repositorio.ModificarDeposito(deposito);
        }

        public void EliminarDeposito(Deposito deposito)
        {
            repositorio.EliminarDeposito(deposito);
        }

        public List<Deposito> ObtenerDepositos()
        {
            return repositorio.ObtenerDepositos();
        }

        private void ValidarDatos(Deposito deposito)
        {
            if (string.IsNullOrWhiteSpace(deposito.Nombre))
                throw new Exception("El nombre del deposito es obligatorio");
            if (string.IsNullOrWhiteSpace(deposito.Direccion))
                throw new Exception("La direccion del deposito es obligatoria");
            if (string.IsNullOrWhiteSpace(deposito.Telefono))
                throw new Exception("El telefono del deposito es obligatorio");

            deposito.Nombre = deposito.Nombre.Trim();
            deposito.Direccion = deposito.Direccion.Trim();
            deposito.Telefono = deposito.Telefono.Trim();

            if (deposito.Nombre.Length > 80)
                throw new Exception("El nombre no puede tener mas de 80 caracteres");

            if (deposito.Direccion.Length > 150)
                throw new Exception("La direccion no puede tener mas de 150 caracteres");

            if (deposito.Telefono.Length > 20)
                throw new Exception("El telefono no puede tener mas de 20 caracteres");
        }
    }
}
