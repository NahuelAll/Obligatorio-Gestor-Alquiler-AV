using AV.Entities;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace AV.Data.Repositorios
{
    public class EquipoRepositorio
    {
        ConexionDB conexion = new ConexionDB();
        public void AgregarEquipo(Equipo equipo)
        {
            SqlConnection conexiondb = conexion.ObtenerConexion();

            try
            {
                conexiondb.Open();

                string consulta = @"insert into Equipo (NumSerie, NombreEquip,ModeloEquip, MarcaEquip, Anio, Estado, IdDeposito) values (@NumSerie, @NombreEquip, @ModeloEquip, @MarcaEquip, @Anio, @IdEstado, @IdDeposito)";

                SqlCommand comando = new SqlCommand(consulta, conexiondb);

                comando.Parameters.AddWithValue("@NombreDepo", equipo.NumeroSerie);
                comando.Parameters.AddWithValue("@Direccion", equipo.Nombre);
                comando.Parameters.AddWithValue("@TelDepo", equipo.Modelo);

                comando.ExecuteNonQuery();

            }
            catch (Exception)
            {
                conexiondb.Close();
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

                string consulta = @"update Deposito set NombreDepo = @NombreDepo, Direccion = @Direccion, TelDepo = @TelDepo where IdDeposito = @IdDeposito";

                SqlCommand comando = new SqlCommand(consulta, conexiondb);

                comando.Parameters.AddWithValue("@NombreDepo", deposito.Nombre);
                comando.Parameters.AddWithValue("@Direccion", deposito.Direccion);
                comando.Parameters.AddWithValue("@TelDepo", deposito.Telefono);
                comando.Parameters.AddWithValue("@IdDeposito", deposito.Id);

                comando.ExecuteNonQuery();
            }
            catch (Exception)
            {
                conexiondb.Close();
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
            catch (Exception)
            {
                conexiondb.Close();
                throw new Exception("No se pudo Eliminar el Deposito");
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
                        Telefono = lector.GetString(2),
                        Direccion = lector.GetString(3)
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
    }
}
