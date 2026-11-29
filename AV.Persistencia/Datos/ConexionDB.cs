using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace AV.Persistencia.Datos
{
    public class ConexionDB
    {
        private readonly string cadenaConexion = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=Obligatorio_Alquiler_AV;Integrated Security=True;Trust Server Certificate=True";
        
        public SqlConnection ObtenerConexion()
        {
            return new SqlConnection(cadenaConexion);
        }



    }
}
