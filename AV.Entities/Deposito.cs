using System;
using System.Collections.Generic;
using System.Text;

namespace AV.Entities
{
    public class Deposito
    {
        public int Id { get; set; }
        public required string ? Nombre { get; set; }
        public required string ? Direccion { get; set; }
        public required string Telefono { get; set; }

    }
}
