using System;
using System.Collections.Generic;
using System.Text;

namespace AV.Entities.Clientes
{
    public abstract class Cliente
    {
        public Guid Id { get; set; }
        public required string Email { get; set; }
        public required string Telefono { get; set; }

        public abstract string Tipo { get; }
    }
}
