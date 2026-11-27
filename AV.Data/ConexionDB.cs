using Microsoft.Data.SqlClient;

namespace AV.Data
{
    public class ConexionDB
    {
        private readonly string conexionString = @"Data Source=LocalHost\SQLEXPRESS;Integrated Security=True;Persist Security Info=False;Pooling=False;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=True;Application Name=""SQL Server Management Studio"";Command Timeout=0";
        
        public SqlConnection ObtenerConexion()
        {
            return new SqlConnection(conexionString);
        }
    }
}
