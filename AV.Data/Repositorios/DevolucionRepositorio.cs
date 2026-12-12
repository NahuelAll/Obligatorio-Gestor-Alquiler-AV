using AV.Entities;
using AV.Entities.Enumerators;
using AV.Persistencia.Interfaces;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace AV.Data.Repositorios
{
    public class DevolucionRepositorio : IDevolucionRepositorio
    {
        private ConexionDB conexion = new ConexionDB();
        public void AgregarDevolucion(Devolucion devolucion)
        {
            SqlConnection conexionBD = conexion.ObtenerConexion();
            SqlTransaction? transaction = null;
            try
            {
                conexionBD.Open();
                transaction = conexionBD.BeginTransaction();
                string consulta = @"update Contratacion
                                    set Estado = 'F'
                                    where IdContrat = @IdContrat and (Estado = 'A' or Estado = 'M')";
                SqlCommand comando = new SqlCommand(consulta, conexionBD, transaction);
                comando.Parameters.AddWithValue("@IdContrat", devolucion.IdContratacion);
                if (comando.ExecuteNonQuery() == 0)
                    throw new Exception("La contratacion no existe o ya fue finalizada");

                consulta = @"insert into Devolucion(Fecha, MetodoDevolucion, Observacion, IdContrat)
                             output inserted.IdDevolucion
                             values (@Fecha, @Metodo, @Observacion, @IdContrat)";
                comando = new SqlCommand(consulta, conexionBD, transaction);
                comando.Parameters.AddWithValue("@Fecha", devolucion.Fecha.Date);
                comando.Parameters.AddWithValue("@Metodo", ((char)devolucion.Metodo).ToString());
                if (devolucion.Observacion == null)
                {
                    comando.Parameters.AddWithValue("@Observacion", DBNull.Value);
                }
                else
                {
                    comando.Parameters.AddWithValue("@Observacion", devolucion.Observacion);
                }
                comando.Parameters.AddWithValue("@IdContrat", devolucion.IdContratacion);
                devolucion.Id = (int)comando.ExecuteScalar();
                foreach (DevolucionEquipo devolucionEquipo in devolucion.Equipos)
                {
                    string estado = "OK";
                    EstadoEquipo estadoEquipo = EstadoEquipo.Disponible;
                    if (devolucionEquipo.Estado == EstadoDevolucion.Danado)
                    {
                        estado = "DAN";
                        estadoEquipo = EstadoEquipo.EnMantenimiento;
                    }
                    if (devolucionEquipo.Estado == EstadoDevolucion.Faltante)
                    {
                        estado = "FAL";
                        estadoEquipo = EstadoEquipo.FueraDeServicio;
                    }
                    if (devolucionEquipo.Estado == EstadoDevolucion.Mantenimiento)
                    {
                        estado = "MAN";
                        estadoEquipo = EstadoEquipo.EnMantenimiento;
                    }

                    consulta = @"insert into Devolucion_Equipo(IdEquipo, IdDevolucion, Cantidad, Estado, Observacion)
                                output inserted.IdDetalleDevolucion
                                values (@IdEquipo, @IdDevolucion, @Cantidad, @Estado, @Observacion)";
                    comando = new SqlCommand(consulta, conexionBD, transaction);
                    comando.Parameters.AddWithValue("@IdEquipo", devolucionEquipo.IdEquipo);
                    comando.Parameters.AddWithValue("@IdDevolucion", devolucion.Id);
                    comando.Parameters.AddWithValue("@Cantidad", devolucionEquipo.Cantidad);
                    comando.Parameters.AddWithValue("@Estado", estado);
                    if (devolucionEquipo.Observacion == null)
                    {
                        comando.Parameters.AddWithValue("@Observacion", DBNull.Value);
                    }
                    else
                    {
                        comando.Parameters.AddWithValue("@Observacion", devolucionEquipo.Observacion);
                    }
                    int idDetalle = (int)comando.ExecuteScalar();

                    if (devolucionEquipo.Cargo > 0)
                    {
                        consulta = @"insert into Cargo(Monto, Motivo, IdContrat, IdDetalleDevolucion)
                 values (@Monto, @Motivo, @IdContrat, @IdDetalle)";
                        comando = new SqlCommand(consulta, conexionBD, transaction);
                        comando.Parameters.AddWithValue("@Monto", devolucionEquipo.Cargo);
                        comando.Parameters.AddWithValue("@Motivo", MotivoCargo(devolucionEquipo));
                        comando.Parameters.AddWithValue("@IdContrat", devolucion.IdContratacion);
                        comando.Parameters.AddWithValue("@IdDetalle", idDetalle);
                        comando.ExecuteNonQuery();
                    }

                    consulta = @"select Grupo 
                                from Equipo 
                                where IdEquipo = @IdEquipo";
                    comando = new SqlCommand(consulta, conexionBD, transaction);
                    comando.Parameters.AddWithValue("@IdEquipo", devolucionEquipo.IdEquipo);
                    GrupoEquipo grupo = Enum.Parse<GrupoEquipo>((string)comando.ExecuteScalar()!, true);

                    if (grupo == GrupoEquipo.Individual)
                    {
                        consulta = @"update Equipo
                                    set Estado = @Estado
                                    where IdEquipo = @IdEquipo";
                        comando = new SqlCommand(consulta, conexionBD, transaction);
                        comando.Parameters.AddWithValue("@Estado", estadoEquipo);
                        comando.Parameters.AddWithValue("@IdEquipo", devolucionEquipo.IdEquipo);
                        comando.ExecuteNonQuery();
                    }
                    if (devolucionEquipo.Estado == EstadoDevolucion.Faltante)
                    {
                        consulta = @"update Existencia
                                     set CantidadTotal = CantidadTotal - @Cantidad
                                     where IdEquipo = @IdEquipo";
                        comando = new SqlCommand(consulta, conexionBD, transaction);
                        comando.Parameters.AddWithValue("@Cantidad", devolucionEquipo.Cantidad);
                        comando.Parameters.AddWithValue("@IdEquipo", devolucionEquipo.IdEquipo);
                        comando.ExecuteNonQuery();
                    }
                }

                transaction.Commit();
            }
            catch (Exception)
            {
                if (transaction != null)
                    transaction.Rollback();
                throw;
            }
            finally
            {
                if (conexionBD.State == System.Data.ConnectionState.Open)
                    conexionBD.Close();
            }
        }

        public List<SolicitudEquipo> ObtenerEquiposContratados(int idContrat)
        {
            List<SolicitudEquipo> equipos = new List<SolicitudEquipo>();
            SqlConnection conexionBD = conexion.ObtenerConexion();
            SqlDataReader? dataReader = null;
            try
            {
                conexionBD.Open();
                string consulta = @"select ec.IdEquipo, e.NombreEquip + ' ' + e.MarcaEquip + ' ' + e.ModeloEquip + ' (serie ' + e.NumSerie + ')', ec.Cantidad
                                    from Equipo_Contratacion ec
                                    join Equipo e on e.IdEquipo = ec.IdEquipo
                                    where ec.IdContrat = @IdContrat";
                SqlCommand comando = new SqlCommand(consulta, conexionBD);
                comando.Parameters.AddWithValue("@IdContrat", idContrat);
                dataReader = comando.ExecuteReader();
                while (dataReader.Read())
                {
                    SolicitudEquipo equipo = new SolicitudEquipo()
                    {
                        IdEquipo = dataReader.GetInt32(0),
                        NombreEquipo = dataReader.GetString(1),
                        CantidadRequerida = dataReader.GetInt32(2)
                    };
                    equipos.Add(equipo);
                }
            }
            finally
            {
                if (dataReader != null)
                    dataReader.Close();

                if (conexionBD.State == System.Data.ConnectionState.Open)
                    conexionBD.Close();
            }
            return equipos;
        }

        private static string MotivoCargo(DevolucionEquipo linea)
        {
            string motivo;
            if (linea.Observacion != null)
                motivo = linea.Observacion;
            else if (linea.Estado == EstadoDevolucion.Danado)
                motivo = "Equipo dañado";
            else if (linea.Estado == EstadoDevolucion.Faltante)
                motivo = "Equipo faltante";
            else
                motivo = "Necesita mantenimiento";

            if (motivo.Length > 200)
                motivo = motivo.Substring(0, 200);
            return motivo;
        }
    }
}
