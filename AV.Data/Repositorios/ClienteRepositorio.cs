using AV.Entities;
using AV.Entities.Clientes;
using AV.Entities.Enumerators;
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

            SqlTransaction transaccion = conexiondb.BeginTransaction();
            try
            {
                string tipoCliente = "";

                if (cliente is ClienteParticular)
                    tipoCliente = "PARTICULAR";
                else if (cliente is Empresa)
                    tipoCliente = "EMPRESA";
                else if (cliente is Organizacion)
                    tipoCliente = "ORGANIZACION";

                string consulta = @"insert into Cliente
                                (IdCli, EmailCli, TelCli, TipoCliente) values (@IdCli, @EmailCli, @TelCli, @TipoCliente)";

                SqlCommand comando = new SqlCommand(consulta, conexiondb, transaccion);

                comando.Parameters.AddWithValue("@IdCli", cliente.Id);
                comando.Parameters.AddWithValue("@EmailCli", cliente.Email);
                comando.Parameters.AddWithValue("@TelCli", cliente.Telefono);
                comando.Parameters.AddWithValue("@TipoCliente", tipoCliente);

                comando.ExecuteNonQuery();
                
                if(cliente is ClienteParticular particular)
                {
                    consulta = @"insert into ClienteParticular
                                (IdCli, CI, Nombre, Apellido) values (@IdCli, @CI, @Nombre, @Apellido)";

                    comando = new SqlCommand(consulta, conexiondb, transaccion);
                    comando.Parameters.AddWithValue("@IdCli", particular.Id);
                    comando.Parameters.AddWithValue("@CI", particular.CI);
                    comando.Parameters.AddWithValue("@Nombre", particular.Nombre);
                    comando.Parameters.AddWithValue("@Apellido", particular.Apellido);

                    comando.ExecuteNonQuery();
                }
                else if(cliente is Empresa empresa)
                {
                    consulta = @"insert into Empresa
                                (IdCli, RUT, RazonSocial) values (@IdCli, @RUT, @RazonSocial)";

                    comando = new SqlCommand(consulta, conexiondb, transaccion);
                    comando.Parameters.AddWithValue("@IdCli", empresa.Id);
                    comando.Parameters.AddWithValue("@RUT", empresa.RUT);
                    comando.Parameters.AddWithValue("@RazonSocial", empresa.RazonSocial);

                    comando.ExecuteNonQuery();
                }
                else if(cliente is Organizacion organizacion)
                {
                    consulta = @"insert into Organizacion
                                (IdCli, RUT, NombreOrganizacion, Proposito) values (@IdCli, @RUT, @NombreOrganizacion, @Proposito)";

                    comando = new SqlCommand(consulta, conexiondb, transaccion);
                    comando.Parameters.AddWithValue("@IdCli", organizacion.Id);
                    comando.Parameters.AddWithValue("@RUT", organizacion.RUT);
                    comando.Parameters.AddWithValue("@NombreOrganizacion", organizacion.NombreOrganizacion);
                    comando.Parameters.AddWithValue("@RazonSocial", organizacion.Proposito);

                    comando.ExecuteNonQuery();
                }
                transaccion.Commit();
            }
            catch(Exception)
            {
                transaccion.Rollback();
                throw;
            }
            finally
            {
                conexiondb.Close();
            }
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

            string consulta = "select c.Id, c.Email, c.Telefono, c.TipoCliente, cp.CI, cp.Nombre, cp.Apellido, e.RUT, e.RazonSocial, o.RUT, o.NombreOrganizacion, o.Proposito " +
                                "FROM Cliente c " +
                                "left join ClienteParticular cp on c.Id = cp.IdCliente " +
                                "left join Empresa e on c.Id = e.IdCliente " +
                                "left join Organizacion o ON c.Id = o.IdCliente";
            SqlCommand comando = new SqlCommand(consulta, conexiondb);
            SqlDataReader dataReader = comando.ExecuteReader();

            while (dataReader.Read())
            {
                Cliente cliente;
                string tipo = dataReader.GetString(3);
                if (tipo == "PARTICULAR")
                {
                    cliente = new ClienteParticular()
                    {
                        Id = dataReader.GetGuid(0),
                        Email = dataReader.GetString(1),
                        Telefono = dataReader.GetString(2),
                        CI = dataReader.GetString(4),
                        Nombre = dataReader.GetString(5),
                        Apellido = dataReader.GetString(6),
                    };
                    clientes.Add(cliente);
                }
                else if(tipo == "EMPRESA")
                {
                    cliente = new Empresa()
                    {
                        Id = dataReader.GetGuid(0),
                        Email = dataReader.GetString(1),
                        Telefono = dataReader.GetString(2),
                        RUT = dataReader.GetString(7),
                        RazonSocial = dataReader.GetString(8)
                    };
                }
                else if(tipo =="ORGANIZACION")
                {
                    cliente = new Organizacion()
                    {
                        Id = dataReader.GetGuid(0),
                        Email = dataReader.GetString(1),
                        Telefono = dataReader.GetString(2),
                        RUT = dataReader.GetString(9),
                        NombreOrganizacion = dataReader.GetString(10),
                        Proposito = dataReader.GetString(11)
                    };
                }
                else
                {
                    throw new Exception("No encontramos el tipo de cliente");
                }
                clientes.Add(cliente);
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
