using AV.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace AV.Persistencia.Interfaces
{
    public interface IPagoRepositorio
    {
        void AgregarPago(Pago pago);
        List<Pago> ObtenerPagos();
        List<Pago> ObtenerPagosContratacion(int idContrat);
        SaldoContratacion ObtenerSaldo(int idContrat);
    }
}
