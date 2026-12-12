using AV.Entities;
using AV.Entities.Enumerators;
using AV.Persistencia.Interfaces;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace AV.Data.Repositorios
{
    public class EquipoRepositorio : IEquipoRepositorio
    {
        ConexionDB conexion = new ConexionDB();
        public void AgregarEquipo(Equipo equipo)
        {
            SqlConnection conexiondb = conexion.ObtenerConexion();

            try
            {
                conexiondb.Open();

                string consulta = @"insert into Equipo (NumSerie, NombreEquip,ModeloEquip, MarcaEquip, Anio, Estado,Tipo_Equipo, IdDeposito,Grupo) values (@NumSerie, @NombreEquip, @ModeloEquip, @MarcaEquip, @Anio, @Estado, @Tipo_Equipo, @IdDeposito, @Grupo)";

                SqlCommand comando = new SqlCommand(consulta, conexiondb);

                comando.Parameters.AddWithValue("@NumSerie", equipo.NumeroSerie);
                comando.Parameters.AddWithValue("@NombreEquip", equipo.Nombre);
                comando.Parameters.AddWithValue("@ModeloEquip", equipo.Modelo);
                comando.Parameters.AddWithValue("@MarcaEquip", equipo.Marca);
                comando.Parameters.AddWithValue("@Anio", equipo.Anio);
                comando.Parameters.AddWithValue("@Estado", equipo.Estado);
                comando.Parameters.AddWithValue("@Tipo_Equipo", equipo.Tipo);
                comando.Parameters.AddWithValue("@IdDeposito", equipo.Deposito.Id);
                comando.Parameters.AddWithValue("@Grupo", equipo.Grupo);

                comando.ExecuteNonQuery();

            }
            catch (Exception)
            {
                throw new Exception("No se ha podido agregar el Equipo");
            }
            finally
            {
                conexiondb.Close();
            }

        }

        public void ModificarEquipo(Equipo equipo)
        {
            SqlConnection conexiondb = conexion.ObtenerConexion();

            try
            {
                conexiondb.Open();

                string consulta = @"update Equipo set NumSerie = @NumSerie, NombreEquip = @NombreEquip,ModeloEquip = @ModeloEquip, MarcaEquip = @MarcaEquip, Anio = @Anio, Estado = @Estado, Tipo_Equipo = @Tipo_Equipo, IdDeposito = @IdDeposito,Grupo = @Grupo where IdEquipo = @IdEquipo";

                SqlCommand comando = new SqlCommand(consulta, conexiondb);

                comando.Parameters.AddWithValue("@@NumSerie", equipo.NumeroSerie);
                comando.Parameters.AddWithValue("@NombreEquip", equipo.Nombre);
                comando.Parameters.AddWithValue("@ModeloEquip", equipo.Modelo);
                comando.Parameters.AddWithValue("@MarcaEquip", equipo.Marca);
                comando.Parameters.AddWithValue("@Anio", equipo.Anio);
                comando.Parameters.AddWithValue("@Estado", equipo.Estado);
                comando.Parameters.AddWithValue("@Tipo_Equipo", equipo.Tipo);
                comando.Parameters.AddWithValue("@IdDeposito", equipo.Deposito.Id);
                comando.Parameters.AddWithValue("@Grupo", equipo.Grupo);
                comando.Parameters.AddWithValue("@IdEquipo", equipo.Id);


                comando.ExecuteNonQuery();
            }
            catch (Exception)
            {
                throw new Exception("No se ha podido actualizar la informacion del Equipo");
            }
            finally
            {
                conexiondb.Close();
            }
        }

        public void EliminarEquipo(Equipo equipo)
        {
            SqlConnection conexiondb = conexion.ObtenerConexion();

            try
            {
                conexiondb.Open();

                string consulta = @"delete from Equipo where IdEquipo = @IdEquipo";

                SqlCommand comando = new SqlCommand(consulta, conexiondb);

                comando.Parameters.AddWithValue("@IdDeposito", equipo.Id);

                comando.ExecuteNonQuery();
            }
            catch (Exception)
            {
                throw new Exception("No se pudo Eliminar el Deposito");
            }
            finally
            {
                conexiondb.Close();
            }
        }

        public List<Equipo> ObtenerEquipos()
        {

            List<Equipo> equipos = [];

            SqlConnection conexiondb = conexion.ObtenerConexion();

            try
            {
                conexiondb.Open();

                string consulta = @"select e.NumSerie, e.NombreEquip, e.ModeloEquip, e.MarcaEquip, e.Anio, e.Estado, e.IdDeposito, e.Grupo from Equipo e inner join Deposito d on e.IdDeposito = d.IdDeposito";

                SqlCommand comando = new SqlCommand(consulta, conexiondb);

                SqlDataReader lector = comando.ExecuteReader();

                while (lector.Read())
                {
                    Deposito deposito = new Deposito()
                    {
                        Id = lector.GetInt32(0),
                        Nombre = lector.GetString(1),
                        Direccion = lector.GetString(2),
                        Telefono = lector.GetString(3)
                    };

                    Equipo equipo = new Equipo()
                    {
                        Id = lector.GetInt32(0),
                        NumeroSerie = lector.GetString(1),
                        Nombre = lector.GetString(2),
                        Modelo = lector.GetString(3),
                        Marca = lector.GetString(4),
                        Anio = lector.GetInt32(5),
                        Estado = Enum.Parse<EstadoEquipo>(lector.GetString(6)),
                        Deposito = deposito,
                        Tipo = Enum.Parse<TipoEquipo>(lector.GetString(8)),
                        Grupo = Enum.Parse<GrupoEquipo>(lector.GetString(9))
                    };

                    equipos.Add(equipo);
                }
            }
            catch (Exception)
            {
                conexiondb.Close();
                throw new Exception("No se ha podido retomar los datos de los Equipos");
            }
            finally
            {
                conexiondb.Close();
            }

            return equipos;
        }
    }
}
