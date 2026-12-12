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
        SaldoContratacion? ObtenerSaldo(int idContrat);
    }
}
