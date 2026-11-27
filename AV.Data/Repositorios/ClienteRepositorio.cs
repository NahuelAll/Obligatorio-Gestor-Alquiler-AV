using AV.Entities;
using AV.Entities.Clientes;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace AV.Data.Repositorios
{
    public class ClienteRepositorio
    {
        private ConexionDB conexion = new ConexionDB();
        public void InsertarClienteDB(Cliente cliente)
        {
            SqlConnection conexiondb = conexion.ObtenerConexion();

            conexiondb.Open();

            string consulta = @"insert into Cliente
                                (IdCli,EmailCli,TelCli) values (@IdCli,@EmailCli,TelCli)";

            SqlCommand comando = new SqlCommand(consulta, conexiondb);

            comando.Parameters.AddWithValue("@idcli",cliente.Id);
            comando.Parameters.AddWithValue("@EmailCli",cliente.Email);
            comando.Parameters.AddWithValue("@TelCli",cliente.Telefono);

            comando.ExecuteNonQuery();
        }
    }
}
