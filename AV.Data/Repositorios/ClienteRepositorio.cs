using AV.Entities;
using AV.Entities.Clientes;
using AV.Persistencia.Interfaces;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace AV.Data.Repositorios
{
    public class ClienteRepositorio : IClienteRepositorio
    {
        private ConexionDB conexion = new ConexionDB();

        public void ActualizarCliente(Cliente cliente)
        {
            throw new NotImplementedException();
        }

        public void AgregarCliente(Cliente cliente)
        {
            SqlConnection conexiondb = conexion.ObtenerConexion();

            conexiondb.Open();

            string consulta = @"insert into Cliente
                                (IdCli,EmailCli,TelCli) values (@IdCli,@EmailCli,TelCli)";

            SqlCommand comando = new SqlCommand(consulta, conexiondb);

            comando.Parameters.AddWithValue("@idcli", cliente.Id);
            comando.Parameters.AddWithValue("@EmailCli", cliente.Email);
            comando.Parameters.AddWithValue("@TelCli", cliente.Telefono);

            comando.ExecuteNonQuery();
        }

        public void EliminarCliente(Guid id)
        {
            throw new NotImplementedException();
        }

        public List<Cliente> ObtenerClientes()
        {
            List<Cliente> clientes = new List<Cliente>();

            SqlConnection conexiondb = conexion.ObtenerConexion();
            conexiondb.Open();

            string consulta = "SELECT c.Id, c.Email, c.Telefono, c.TipoCliente, cp.CI, cp.Nombre, cp.Apellido, e.RUT, e.RazonSocial" +
                "FROM Cliente c LEFT JOIN ClienteParticular cp ON c.Id = cp.IdCliente LEFT JOIN Empresa e ON c.Id = e.IdCliente";
            SqlCommand comando = new SqlCommand(consulta, conexiondb);
            SqlDataReader dataReader = comando.ExecuteReader();

            while (dataReader.Read())
            {
                Cliente cliente;

                if(dataReader.GetString(3) == "PARTICULAR")
                {
                    cliente = new ClienteParticular()
                    {
                        Id = dataReader.GetGuid(0),
                        Email = dataReader.GetString(1),
                        Telefono = dataReader.GetString(2),
                        CI = dataReader.GetString(4),
                        Nombre = dataReader.GetString(5),
                        Apellido = dataReader.GetString(5),
                    };
                    clientes.Add(cliente);
                }
                else
                {
                    cliente = new Empresa()
                    {
                        Id = dataReader.GetGuid(0),
                        Email = dataReader.GetString(1),
                        Telefono = dataReader.GetString(2),
                        RUT = dataReader.GetInt32(7),
                        RazonSocial = dataReader.GetString(8)
                    };
                }
            }
            dataReader.Close();
            conexiondb.Close();

            return clientes;
        }

        public Cliente? ObtenerPorId(Guid id)
        {
            throw new NotImplementedException();
        }
    }
}
