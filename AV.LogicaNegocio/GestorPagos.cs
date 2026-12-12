using AV.Entities;
using AV.Persistencia.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace AV.LogicaNegocio
{
    public class GestorPagos
    {
        private readonly IPagoRepositorio repositorio;
        public GestorPagos(IPagoRepositorio repositorio)
        {
            this.repositorio = repositorio;
        }

        public void RegistrarPagos(Pago pago)
        {
            SaldoContratacion saldo = repositorio.ObtenerSaldo(pago.IdContratacion);
            if (saldo == null)
                throw new Exception("No existe un Contrato asociado");
            if (pago.Monto <= 0)
                throw new Exception("El saldo a abonar no puede ser negativos");
            if (pago.Monto > saldo.Saldo)
                throw new Exception("El monto supera el saldo que esta pendiente");

            repositorio.AgregarPago(pago);
        }

        public List<Pago> LeerPagos()
        {
            return this.repositorio.ObtenerPagos();
        }

        public SaldoContratacion ObtenerSaldo(int idContratacion)
        {
            return this.repositorio.ObtenerSaldo(idContratacion);
        }
    }
}
