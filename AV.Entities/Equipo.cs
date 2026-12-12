using AV.Entities.Enumerators;
using System;
using System.Collections.Generic;
using System.Text;

namespace AV.Entities
{
    public class Equipo
    {
        public int Id { get; set; }
        public string? NumeroSerie { get; set; }
        public required string Nombre { get; set; }
        public required string Modelo { get; set; }
        public required string Marca { get; set; }
        public int Anio { get; set; }
        public required EstadoEquipo Estado{ get; set; }
        public required TipoEquipo Tipo { get; set; }
        public required Deposito Deposito { get; set; }
        public required GrupoEquipo Grupo { get; set; }
        public int CantidadTotal { get; set; } = 1;
        public decimal Precio { get; set; }

        public string NombreDeposito
        {
            get { return Deposito?.Nombre; }
        }

    }
}
