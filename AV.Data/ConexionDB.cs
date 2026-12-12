using Microsoft.Data.SqlClient;

namespace AV.Data
{
    public class ConexionDB
    {
        private readonly string conexionString = ConfigurationDB.CadenaConexion;
        
        public SqlConnection ObtenerConexion()
        {
            return new SqlConnection(conexionString);
        }
    }
}
