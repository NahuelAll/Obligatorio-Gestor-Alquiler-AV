using AV.Entities;
using AV.Persistencia.Interfaces;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace AV.Persistencia
{
    
    public class GestorDeposito
    {
        private readonly IDepositoRepositorio? repositorio;
        public GestorDeposito(IDepositoRepositorio repositorio)
        {
            this.repositorio = repositorio;
        }

        public void GuardarDeposito(Deposito deposito)
        {
            repositorio.AgregarDeposito(deposito);
        }

        public void ActualizarDeposito(Deposito deposito)
        {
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
        
    }
}
