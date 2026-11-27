using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace AV.Persistencia.Datos
{
    public class ConexionDB
    {
        private readonly string cadenaConexion =
            @"Server = localhost\SQLEXPRESS;
                        Database = ObligatorioAlquilerAV;
                        trusted_Connection = True;
                        TrustServerCertificate = True;";
        
        public SqlConnection ObtenerConexion()
        {
            return new SqlConnection(cadenaConexion);
        }



    }
}
