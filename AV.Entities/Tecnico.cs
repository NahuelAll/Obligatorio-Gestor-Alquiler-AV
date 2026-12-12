using AV.Entities.Enumerators;
using System;
using System.Collections.Generic;
using System.Text;

namespace AV.Entities
{
    public class Tecnico
    {
        public int Id { get; set; }
        public string? NombreTecnico { get; set; }
        public string? ApellidoTecnico { get; set; }
        public required string EmailTecnico { get; set; }
    }
}