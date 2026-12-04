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
            SqlConnection conexiondb = conexion.ObtenerConexion();
            if (cliente is not ClienteParticular && cliente is not Empresa && cliente is not Organizacion)
                throw new Exception("Tipo de cliente no encontrado");

            try
            {
                conexiondb.Open();
                string consulta = @"update Cliente
                                    set EmailCli = @EmailCli, TelCli = @TelCli
                                    where IdCli = @IdCli;";
                SqlCommand comando = new SqlCommand(consulta, conexiondb);
                comando.Parameters.AddWithValue("@IdCli", cliente.Id);
                comando.Parameters.AddWithValue("@EmailCli", cliente.Email);
                comando.Parameters.AddWithValue("@TelCli", cliente.Telefono);
                int cambios = comando.ExecuteNonQuery();
                if (cambios == 0)
                    throw new Exception("No se encontro al cliente");

                if (cliente is ClienteParticular particular)
                {
                    consulta = @"update Cliente_Particular
                                set CI = @CI, NombreCli = @Nombre, ApellidoCli = @Apellido
                                where IdCli_P = @IdCli;";
                    comando = new SqlCommand(consulta, conexiondb);
                    comando.Parameters.AddWithValue("@IdCli", cliente.Id);
                    comando.Parameters.AddWithValue("@CI", particular.CI);
                    comando.Parameters.AddWithValue("@Nombre", particular.Nombre);
                    comando.Parameters.AddWithValue("@Apellido", particular.Apellido);
                }
                else if (cliente is Empresa empresa)
                {
                    consulta = @"update Cliente_Empresa
                                set RUT = @RUT, RazonSocial = @RazonSocial
                                where IdCli_E = @IdCli;";
                    comando = new SqlCommand(consulta, conexiondb);
                    comando.Parameters.AddWithValue("@IdCli", cliente.Id);
                    comando.Parameters.AddWithValue("@RUT", empresa.RUT);
                    comando.Parameters.AddWithValue("@RazonSocial", empresa.RazonSocial);
                }
                else if(cliente is Organizacion organizacion)
                {
                    consulta = @"update Cliente_Organizacion
                                set RUT = @RUT, NombreOrganizacion = @NombreOrganizacion, Proposito = @Proposito
                                where IdCli_O = @IdCli;";
                    comando = new SqlCommand(consulta, conexiondb);
                    comando.Parameters.AddWithValue("@IdCli", cliente.Id);
                    comando.Parameters.AddWithValue("@RUT", organizacion.RUT);
                    comando.Parameters.AddWithValue("@NombreOrganizacion", organizacion.NombreOrganizacion);
                    comando.Parameters.AddWithValue("@Proposito", organizacion.Proposito);
                }
                comando.ExecuteNonQuery();
            }
            finally
            {
                if (conexiondb.State == System.Data.ConnectionState.Open)
                    conexiondb.Close();
            }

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

                if (cliente is ClienteParticular particular)
                {
                    consulta = @"insert into Cliente_Particular (IdCli_P, CI, NombreCli, ApellidoCli)
                                values (@IdCli, @CI, @Nombre, @Apellido)";

                    comando = new SqlCommand(consulta, conexiondb);
                    comando.Parameters.AddWithValue("@IdCli", particular.Id);
                    comando.Parameters.AddWithValue("@CI", particular.CI);
                    comando.Parameters.AddWithValue("@Nombre", particular.Nombre);
                    comando.Parameters.AddWithValue("@Apellido", particular.Apellido);
                }
                else if (cliente is Empresa empresa)
                {
                    consulta = @"insert into Cliente_Empresa (IdCli_E, RUT, RazonSocial)
                                values (@IdCli, @RUT, @RazonSocial)";

                    comando = new SqlCommand(consulta, conexiondb);
                    comando.Parameters.AddWithValue("@IdCli", empresa.Id);
                    comando.Parameters.AddWithValue("@RUT", empresa.RUT);
                    comando.Parameters.AddWithValue("@RazonSocial", empresa.RazonSocial);
                }
                else if (cliente is Organizacion organizacion)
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
            catch (Exception)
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
                if (conexiondb.State == System.Data.ConnectionState.Open)
                    conexiondb.Close();
            }
        }

        public void EliminarCliente(Guid id)
        {
            SqlConnection conexiondb = conexion.ObtenerConexion();

            try
            {
                conexiondb.Open();
                string consulta = @"
                                    if exists (select 1 from Solicitud where IdCli = @IdCli)
                                    throw 51404, 'El cliente tiene solicitudes registradas.', 1;

                                    if exists (select 1 from Valoracion where IdCli = @IdCli)
                                    throw 51404, 'El cliente tiene valoraciones registradas.', 1;

                                    delete from Cliente_Particular
                                    where IdCli_P = @IdCli;
                                    
                                    delete from Cliente_Empresa
                                    where IdCli_E = @IdCli;

                                    delete from Cliente_Organizacion
                                    where IdCli_O = @IdCli;
                                    
                                    delete from Cliente
                                    where IdCli = @IdCli;";

                SqlCommand comando = new SqlCommand(consulta, conexiondb);

                comando.Parameters.AddWithValue("@IdCli", id);
                comando.ExecuteNonQuery();
            }
            finally
            {
                if (conexiondb.State == System.Data.ConnectionState.Open)
                    conexiondb.Close();
            }
        }

        public List<Cliente> ObtenerClientes()
        {
            List<Cliente> clientes = new List<Cliente>();
            SqlDataReader? dataReader = null;
            SqlConnection conexiondb = conexion.ObtenerConexion();
            try
            {
                conexiondb.Open();

                string consulta = @"select c.IdCli, c.EmailCli, c.TelCli, cp.CI, cp.NombreCli, cp.ApellidoCli,
                                    e.RUT, e.RazonSocial, o.RUT, o.NombreOrganizacion, o.Proposito
                                    from Cliente c
                                    left join Cliente_Particular cp on c.IdCli = cp.IdCli_P
                                    left join Cliente_Empresa e on c.IdCli = e.IdCli_E
                                    left join Cliente_Organizacion o on c.IdCli = o.IdCli_O";
                SqlCommand comando = new SqlCommand(consulta, conexiondb);
                dataReader = comando.ExecuteReader();

                while (dataReader.Read())
                {
                    Cliente cliente;
                    if (!dataReader.IsDBNull(3))
                    {
                        cliente = new ClienteParticular()
                        {
                            Id = dataReader.GetGuid(0),
                            Email = dataReader.GetString(1),
                            Telefono = dataReader.GetString(2),
                            CI = dataReader.GetString(3),
                            Nombre = dataReader.GetString(4),
                            Apellido = dataReader.GetString(5),
                        };
                    }
                    else if (!dataReader.IsDBNull(6))
                    {
                        cliente = new Empresa()
                        {
                            Id = dataReader.GetGuid(0),
                            Email = dataReader.GetString(1),
                            Telefono = dataReader.GetString(2),
                            RUT = dataReader.GetString(6),
                            RazonSocial = dataReader.GetString(7)
                        };
                    }
                    else if (!dataReader.IsDBNull(8))
                    {
                        cliente = new Organizacion()
                        {
                            Id = dataReader.GetGuid(0),
                            Email = dataReader.GetString(1),
                            Telefono = dataReader.GetString(2),
                            RUT = dataReader.GetString(8),
                            NombreOrganizacion = dataReader.GetString(9),
                            Proposito = dataReader.GetString(10)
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

                if (conexiondb.State == System.Data.ConnectionState.Open)
                    conexiondb.Close();
            }
            return clientes;
        }

        public Cliente? ObtenerPorId(Guid id)
        {
            throw new NotImplementedException();
            //List<Cliente> clientes = new List<Cliente>();
            //SqlDataReader? dataReader = null;
            //SqlConnection conexiondb = conexion.ObtenerConexion();

            //try
            //{
            //    conexiondb.Open();

            //    string consulta = @"select c.IdCli, c.EmailCli, c.TelCli, cp.IdCli_P, cp.CI, cp.NombreCli, cp.ApellidoCli,
            //                        e.IdCli_E, e.RUT, e.RazonSocial, o.IdCli_O, o.RUT, o.NombreOrganizacion, o.Proposito
            //                        from Cliente c
            //                        left join Cliente_Particular cp on c.IdCli = cp.IdCli_P
            //                        left join Cliente_Empresa e on c.IdCli = e.IdCli_E
            //                        left join Cliente_Organizacion o on c.IdCli = o.IdCli_O";
            //    SqlCommand comando = new SqlCommand(consulta, conexiondb);
            //    dataReader = comando.ExecuteReader();

            //    while (dataReader.Read())
            //    {
            //        id = dataReader.GetGuid(0);

            //        Cliente cliente;
            //    }
            //    ;
            //}
            //catch (Exception)
            //{
            //    throw;
            //}
            //finally
            //{
            //    if (dataReader != null)
            //        dataReader.Close();

            //    if (conexiondb.State == System.Data.ConnectionState.Open)
            //        conexiondb.Close();
        }
    }
}
