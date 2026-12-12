using Microsoft.Data.SqlClient;

namespace AV.Data
{
    public class ConexionDB
    {
        private readonly string conexionString = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=Obligatorio_Alquiler_AV_Definitivo;Integrated Security=True;Trust Server Certificate=True";
        
        public SqlConnection ObtenerConexion()
        {
            return new SqlConnection(conexionString);
        }
    }
}
