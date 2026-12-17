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

                string consulta = @"insert into Equipo (NumSerie, NombreEquip, ModeloEquip, MarcaEquip, Anio, Estado, TipoEquipo, IdDeposito, Grupo, Precio)
                                    output inserted.IdEquipo
                                    values (@NumSerie, @NombreEquip, @ModeloEquip, @MarcaEquip, @Anio, @Estado, @TipoEquipo, @IdDeposito, @Grupo, @Precio)";

                SqlCommand comando = new SqlCommand(consulta, conexiondb);

                comando.Parameters.AddWithValue("@NumSerie", equipo.NumeroSerie);
                comando.Parameters.AddWithValue("@NombreEquip", equipo.Nombre);
                comando.Parameters.AddWithValue("@ModeloEquip", equipo.Modelo);
                comando.Parameters.AddWithValue("@MarcaEquip", equipo.Marca);
                comando.Parameters.AddWithValue("@Anio", equipo.Anio);
                comando.Parameters.AddWithValue("@Estado", equipo.Estado.ToString());
                comando.Parameters.AddWithValue("@TipoEquipo", equipo.Tipo.ToString());
                comando.Parameters.AddWithValue("@IdDeposito", equipo.Deposito.Id);
                comando.Parameters.AddWithValue("@Grupo", equipo.Grupo.ToString());
                comando.Parameters.AddWithValue("@Precio", equipo.Precio);
                int idEquipo = (int)comando.ExecuteScalar();
                
                if (equipo.Grupo == GrupoEquipo.Cantidad)
                {
                    consulta = @"insert into Existencia (CantidadTotal, IdEquipo, IdDeposito)
                                values (@Cantidad, @IdEquipo, @IdDeposito)";
                    comando = new SqlCommand(consulta, conexiondb);
                    comando.Parameters.AddWithValue("@Cantidad", equipo.CantidadTotal);
                    comando.Parameters.AddWithValue("@IdEquipo", idEquipo);
                    comando.Parameters.AddWithValue("@IdDeposito", equipo.Deposito.Id);
                    comando.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("No se ha podido agregar el Equipo", ex);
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

                string consulta = @"update Equipo set NumSerie = @NumSerie, NombreEquip = @NombreEquip,ModeloEquip = @ModeloEquip, 
                                    MarcaEquip = @MarcaEquip, Anio = @Anio, Estado = @Estado, TipoEquipo = @TipoEquipo, IdDeposito = @IdDeposito,
                                    Grupo = @Grupo, Precio = @Precio 
                                    where IdEquipo = @IdEquipo";

                SqlCommand comando = new SqlCommand(consulta, conexiondb);

                comando.Parameters.AddWithValue("@NumSerie", equipo.NumeroSerie);
                comando.Parameters.AddWithValue("@NombreEquip", equipo.Nombre);
                comando.Parameters.AddWithValue("@ModeloEquip", equipo.Modelo);
                comando.Parameters.AddWithValue("@MarcaEquip", equipo.Marca);
                comando.Parameters.AddWithValue("@Anio", equipo.Anio);
                comando.Parameters.AddWithValue("@Estado", equipo.Estado.ToString());
                comando.Parameters.AddWithValue("@TipoEquipo", equipo.Tipo.ToString());
                comando.Parameters.AddWithValue("@IdDeposito", equipo.Deposito.Id);
                comando.Parameters.AddWithValue("@Grupo", equipo.Grupo.ToString());
                comando.Parameters.AddWithValue("@Precio", equipo.Precio);
                comando.Parameters.AddWithValue("@IdEquipo", equipo.Id);


                comando.ExecuteNonQuery();

                if (equipo.Grupo == GrupoEquipo.Cantidad)
                {
                    consulta = @"update Existencia
                                set CantidadTotal = @Cantidad, IdDeposito = @IdDeposito
                                where IdEquipo = @IdEquipo";
                    comando = new SqlCommand(consulta, conexiondb);
                    comando.Parameters.AddWithValue("@Cantidad", equipo.CantidadTotal);
                    comando.Parameters.AddWithValue("@IdDeposito", equipo.Deposito.Id);
                    comando.Parameters.AddWithValue("@IdEquipo", equipo.Id);
                    
                    if (comando.ExecuteNonQuery() == 0)
                    {
                        consulta = @"insert into Existencia (CantidadTotal, IdEquipo, IdDeposito)
                     values (@Cantidad, @IdEquipo, @IdDeposito)";
                        comando = new SqlCommand(consulta, conexiondb);
                        comando.Parameters.AddWithValue("@Cantidad", equipo.CantidadTotal);
                        comando.Parameters.AddWithValue("@IdEquipo", equipo.Id);
                        comando.Parameters.AddWithValue("@IdDeposito", equipo.Deposito.Id);
                        comando.ExecuteNonQuery();
                    }
                }
                
            }
            catch (Exception ex)
            {
                throw new Exception("No se ha podido actualizar la informacion del Equipo", ex);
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

                string consulta = @"delete from Existencia where IdEquipo = @IdEquipo;
                                delete from Equipo where IdEquipo = @IdEquipo;";

                SqlCommand comando = new SqlCommand(consulta, conexiondb);

                comando.Parameters.AddWithValue("@IdEquipo", equipo.Id);

                comando.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("No se pudo Eliminar el Equipo", ex);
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

                string consulta = @"select e.IdEquipo, e.NumSerie, e.NombreEquip, e.ModeloEquip, e.MarcaEquip, e.Anio, e.TipoEquipo, e.Estado, e.IdDeposito, 
                                    e.Grupo, d.IdDeposito, d.NombreDepo, d.Direccion, d.TelDepo, x.CantidadTotal, e.Precio
                                    from Equipo e
                                    inner join Deposito d on e.IdDeposito = d.IdDeposito
                                    left join Existencia x on x.IdEquipo = e.IdEquipo"; 

                SqlCommand comando = new SqlCommand(consulta, conexiondb);

                SqlDataReader lector = comando.ExecuteReader();

                while (lector.Read())
                {
                    Deposito deposito = new Deposito()
                    {
                        Id = lector.GetInt32(10),
                        Nombre = lector.GetString(11),
                        Direccion = lector.GetString(12),
                        Telefono = lector.GetString(13)
                    };

                    Equipo equipo = new Equipo()
                    {
                        Id = lector.GetInt32(0),
                        NumeroSerie = lector.GetString(1),
                        Nombre = lector.GetString(2),
                        Modelo = lector.GetString(3),
                        Marca = lector.GetString(4),
                        Anio = lector.GetInt16(5),
                        Tipo = Enum.Parse<TipoEquipo>(lector.GetString(6)),
                        Estado = Enum.Parse<EstadoEquipo>(lector.GetString(7)),
                        Deposito = deposito,
                        Grupo = Enum.Parse<GrupoEquipo>(lector.GetString(9)),
                        Precio = lector.GetDecimal(15)
                    };

                    if (lector.IsDBNull(14))
                        equipo.CantidadTotal = 1;
                    else
                        equipo.CantidadTotal = lector.GetInt32(14);

                    equipos.Add(equipo);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("No se ha podido retomar los datos de los Equipos", ex);
            }
            finally
            {
                conexiondb.Close();
            }

            return equipos;
        }
    }
}
