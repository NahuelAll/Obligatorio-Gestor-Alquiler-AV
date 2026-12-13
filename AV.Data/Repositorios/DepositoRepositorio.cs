using AV.Entities;
using AV.Persistencia.Interfaces;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace AV.Data.Repositorios
{
    public class DepositoRepositorio : IDepositoRepositorio
    {
        ConexionDB conexion = new ConexionDB();
        public void AgregarDeposito(Deposito deposito)
        {
            SqlConnection conexiondb = conexion.ObtenerConexion();

            try
            {
                conexiondb.Open();

                string consulta = @"insert into Deposito (NombreDepo, Direccion,TelDepo) values (@NombreDepo, @Direccion, @TelDepo)";

                SqlCommand comando = new SqlCommand(consulta, conexiondb);

                comando.Parameters.AddWithValue("@NombreDepo", deposito.Nombre);
                comando.Parameters.AddWithValue("@Direccion", deposito.Direccion);
                comando.Parameters.AddWithValue("@TelDepo", deposito.Telefono);

                comando.ExecuteNonQuery();

    }
            catch (Exception)
            {
                throw new Exception("No se ha podido agregar el deposito");
            }
            finally
            {
                conexiondb.Close();
            }
            
        }

        public void ModificarDeposito(Deposito deposito)
        {
            SqlConnection conexiondb = conexion.ObtenerConexion();

            try
            {
                conexiondb.Open();

                string consulta = @"update Deposito set NombreDepo = @NombreDepo, Direccion = @Direccion, TelDepo = @TelDepo where IdDeposito = @IdDeposito;";

                SqlCommand comando = new SqlCommand(consulta, conexiondb);

                comando.Parameters.AddWithValue("@NombreDepo", deposito.Nombre);
                comando.Parameters.AddWithValue("@Direccion", deposito.Direccion);
                comando.Parameters.AddWithValue("@TelDepo", deposito.Telefono);
                comando.Parameters.AddWithValue("@IdDeposito", deposito.Id);

                int filasAfectadas = comando.ExecuteNonQuery();

                if (filasAfectadas == 0)
                    throw new Exception("no se ha modificado ninguna fila");
            }
            catch (Exception)
            {
                
                throw new Exception("No se ha podido actualizar la informacion del deposito");
            }
            finally
            {
                conexiondb.Close();
            }
        }

        public void EliminarDeposito(Deposito deposito)
        {
            SqlConnection conexiondb = conexion.ObtenerConexion();

            try
            {
                conexiondb.Open();

                string consulta = @"delete from deposito where IdDeposito = @IdDeposito";

                SqlCommand comando = new SqlCommand(consulta, conexiondb);

                comando.Parameters.AddWithValue("@IdDeposito", deposito.Id);

                comando.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                conexiondb.Close();
                throw new Exception("No se pudo Eliminar el Deposito", ex);
            }
            finally
            {
                conexiondb.Close();
            }
        }

        public List<Deposito> ObtenerDepositos()
        {

            List<Deposito> depositos = [];
            
            SqlConnection conexiondb = conexion.ObtenerConexion();

            try
            {
                conexiondb.Open();

                string consulta = @"select * from Deposito";

                SqlCommand comando = new SqlCommand(consulta, conexiondb);

                SqlDataReader lector = comando.ExecuteReader();

                while (lector.Read())
                {
                    Deposito deposito = new Deposito()
                    {
                        Id = lector.GetInt32(0),
                        Nombre = lector.GetString(1),
                        Direccion = lector.GetString(2),
                        Telefono = lector.GetString(3),
                        
                    };

                    depositos.Add(deposito);
                }
            }
            catch (Exception)
            {
                conexiondb.Close();
                throw new Exception("No se ha podido retomar los datos de los depositos");
            }
            finally
            {
                conexiondb.Close();
            }

            return depositos; 
        }

        //public Deposito ObtenerDepositoPorId(int id)
        //{

        //    int ID = id;

        //    SqlConnection conexiondb = conexion.ObtenerConexion();

        //    try
        //    {
        //        conexiondb.Open();

        //        string consulta = @"select * from Deposito";

        //        SqlCommand comando = new SqlCommand(consulta, conexiondb);

        //        SqlDataReader lector = comando.ExecuteReader();

        //        while (lector.Read())
        //        {
        //            Deposito deposito = new Deposito()
        //            {
        //                Id = lector.GetInt32(0),
        //                Nombre = lector.GetString(1),
        //                Telefono = lector.GetString(2),
        //                Direccion = lector.GetString(3)
        //            };

        //            depositos.Add(deposito);
        //        }
        //    }
        //    catch (Exception)
        //    {
        //        conexiondb.Close();
        //        throw new Exception("No se ha podido retomar los datos de los depositos");
        //    }
        //    finally
        //    {
        //        conexiondb.Close();
        //    }

        //    return depositos;
        //}
    }
}
