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
            bool libreError = false;

            if (cliente is not ClienteParticular && cliente is not Empresa && cliente is not Organizacion)
                throw new Exception("Tipo de cliente no encontrado");

            try
            {
                conexiondb.Open();

                string consulta = @"insert into Cliente (IdCli, EmailCli, TelCli) 
                                    values (@IdCli, @EmailCli, @TelCli)";

                SqlCommand comando = new SqlCommand(consulta, conexiondb);

                comando.Parameters.AddWithValue("@IdCli", cliente.Id);
                comando.Parameters.AddWithValue("@EmailCli", cliente.Email);
                comando.Parameters.AddWithValue("@TelCli", cliente.Telefono);
                comando.ExecuteNonQuery();
                libreError = true;
                
                if(cliente is ClienteParticular particular)
                {
                    consulta = @"insert into Cliente_Particular (IdCli_P, CI, NombreCli, ApellidoCli)
                                values (@IdCli, @CI, @Nombre, @Apellido)";

                    comando = new SqlCommand(consulta, conexiondb);
                    comando.Parameters.AddWithValue("@IdCli", particular.Id);
                    comando.Parameters.AddWithValue("@CI", particular.CI);
                    comando.Parameters.AddWithValue("@Nombre", particular.Nombre);
                    comando.Parameters.AddWithValue("@Apellido", particular.Apellido);
                }
                else if(cliente is Empresa empresa)
                {
                    consulta = @"insert into Cliente_Empresa (IdCli_E, RUT, RazonSocial)
                                values (@IdCli, @RUT, @RazonSocial)";

                    comando = new SqlCommand(consulta, conexiondb);
                    comando.Parameters.AddWithValue("@IdCli", empresa.Id);
                    comando.Parameters.AddWithValue("@RUT", empresa.RUT);
                    comando.Parameters.AddWithValue("@RazonSocial", empresa.RazonSocial);
                }
                else if(cliente is Organizacion organizacion)
                {
                    consulta = @"insert into Cliente_Organizacion (IdCli_O, RUT, NombreOrganizacion, Proposito)
                                values (@IdCli, @RUT, @NombreOrganizacion, @Proposito)";

                    comando = new SqlCommand(consulta, conexiondb);
                    comando.Parameters.AddWithValue("@IdCli", organizacion.Id);
                    comando.Parameters.AddWithValue("@RUT", organizacion.RUT);
                    comando.Parameters.AddWithValue("@NombreOrganizacion", organizacion.NombreOrganizacion);
                    comando.Parameters.AddWithValue("@Proposito", organizacion.Proposito);
                }
                comando.ExecuteNonQuery();
            }
            catch(Exception)
            {
                if (libreError)
                {
                    SqlCommand comando = new SqlCommand("delete from Cliente where IdCli = @IdCli", conexiondb);
                    comando.Parameters.AddWithValue("@IdCli", cliente.Id);
                    comando.ExecuteNonQuery();
                }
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
            SqlDataReader? dataReader = null;
            SqlConnection conexiondb = conexion.ObtenerConexion();
            try
            {
                conexiondb.Open();

                string consulta = @"select c.IdCli, c.EmailCli, c.TelCli, cp.IdCli_P, cp.CI, cp.NombreCli, cp.ApellidoCli,
                                    e.IdCli_E, e.RUT, e.RazonSocial, o.IdCli_O, o.RUT, o.NombreOrganizacion, o.Proposito
                                    from Cliente c
                                    left join Cliente_Particular cp on c.IdCli = cp.IdCli_P
                                    left join Cliente_Empresa e on c.IdCli = e.IdCli_E
                                    left join Cliente_Organizacion o on c.IdCli = o.IdCli_O";
                SqlCommand comando = new SqlCommand(consulta, conexiondb);
                dataReader = comando.ExecuteReader();

                while (dataReader.Read())
                {
                    Guid id = dataReader.GetGuid(0);
                    string email = dataReader.GetString(1);
                    string telefono = dataReader.GetString(2);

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
                    else if (tipo == "EMPRESA")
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
                    else if (tipo == "ORGANIZACION")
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
            }
            finally
            {
                if (dataReader != null)
                    dataReader.Close();
                conexiondb.Close();
            }
            return clientes;
        }

        public Cliente? ObtenerPorId(Guid id)
        {
            throw new NotImplementedException();
        }
    }
}
