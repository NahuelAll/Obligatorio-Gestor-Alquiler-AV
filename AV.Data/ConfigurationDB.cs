using System;
using System.Collections.Generic;
using System.Text;

namespace AV.Data
{
    public static class ConfigurationDB
    {
        private static string? _cadenaConexion;

        public static string CadenaConexion
        {
            get => _cadenaConexion
                ?? throw new InvalidOperationException("La cadena de conexion no ha sido configurada");
            set => _cadenaConexion = value;
        }
    }
}
