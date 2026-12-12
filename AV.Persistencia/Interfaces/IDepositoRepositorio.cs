using AV.Entities;
using AV.Entities.Clientes;
using System;
using System.Collections.Generic;
using System.Text;

namespace AV.Persistencia.Interfaces
{
    public interface IDepositoRepositorio
    {
        void AgregarDeposito(Deposito deposito);

        void ModificarDeposito(Deposito deposito);

        void EliminarDeposito(Deposito deposito);

        List<Deposito> ObtenerDepositos();
    }
}
