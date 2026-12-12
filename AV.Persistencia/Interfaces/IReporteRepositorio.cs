using AV.Entities.Reportes;
using System;
using System.Collections.Generic;
using System.Text;

namespace AV.Persistencia.Interfaces
{
    public interface IReporteRepositorio
    {
        List<EquipamientoAlquilado> ObtenerEquipamientoMasAlquilado(DateTime? desde, DateTime? hasta);
        List<DisponibilidadEquipamiento> ObtenerDisponibilidad(DateTime desde, DateTime hasta);
        List<ContratacionesPorCliente> ObtenerContratacionesPorCliente(DateTime? desde, DateTime? hasta);
        List<CuentasPorCobrar> ObtenerCuentasPorCobrar();
        List<IncidenciaDevolucion> ObtenerIncidenciasDevoluciones(DateTime? desde, DateTime? hasta);
    }
}
