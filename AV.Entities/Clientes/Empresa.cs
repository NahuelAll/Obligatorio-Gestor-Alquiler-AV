using System;
using System.Collections.Generic;
using System.Text;

namespace AV.Entities.Clientes
{
    public class Empresa : Cliente
    {
        public required string RUT { get; set; }
        public required string RazonSocial { get; set; }

        public override string Tipo => "Empresa";
    }
}
