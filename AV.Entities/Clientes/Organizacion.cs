using System;
using System.Collections.Generic;
using System.Text;

namespace AV.Entities.Clientes
{
    public class Organizacion : Cliente
    {
        public required string RUT { get; set; }
        public required string NombreOrganizacion { get; set; }
        public required string Proposito { get; set; }

        public override string Tipo => "Organización";
    }
}
