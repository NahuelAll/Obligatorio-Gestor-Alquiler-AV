using AV.Entities;
using AV.Entities.Enumerators;
using AV.Persistencia.Interfaces;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;
using System.Transactions;

namespace AV.Data.Repositorios
{
    public class SolicitudRepositorio : ISolicitudRepositorio
    {
        private ConexionDB conexion = new ConexionDB();
        public void AgregarSolicitud(Solicitud solicitud)
        {
            SqlConnection conexionBD = conexion.ObtenerConexion();
            bool SinFalla = false;
            try
            {
                conexionBD.Open();

                string consulta = @"insert into Solicitud(Estado, IdCli, IdEvento)
                                    output inserted.IdSolicitud
                                    values(@Estado, @IdCli, @IdEvento)";
                SqlCommand comando = new SqlCommand(consulta, conexionBD);
                comando.Parameters.AddWithValue("@Estado", solicitud.Estado.ToString());
                comando.Parameters.AddWithValue("@IdCli", solicitud.IdCliente);
                comando.Parameters.AddWithValue("@IdEvento", solicitud.IdEvento);
                solicitud.Id = (int)comando.ExecuteScalar();
                SinFalla = true;

                foreach (SolicitudEquipo solicitudEquipo in solicitud.Equipos)
                {
                    consulta = @"insert into Solicitud_Equipo(IdSolicitud, IdEquipo, CantidadRequerida)
                                values(@IdSolicitud, @IdEquipo, @CantidadRequerida)";
                    comando = new SqlCommand(consulta, conexionBD);
                    comando.Parameters.AddWithValue("@IdSolicitud", solicitud.Id);
                    comando.Parameters.AddWithValue("@IdEquipo", solicitudEquipo.IdEquipo);
                    comando.Parameters.AddWithValue("@CantidadRequerida", solicitudEquipo.CantidadRequerida);
                    comando.ExecuteNonQuery();
                }
            }
            catch (Exception)
            {
                if (SinFalla)
                {
                    string consulta = @"delete from Solicitud_Equipo
                                        where IdSolicitud = @IdSolicitud;
                                        delete from Solicitud
                                        where IdSolicitud = @IdSolicitud;";
                    SqlCommand comando = new SqlCommand(consulta, conexionBD);
                    comando.Parameters.AddWithValue("@IdSolicitud", solicitud.Id);
                    comando.ExecuteNonQuery();
                }
                throw;
            }
            finally
            {
                if (conexionBD.State == System.Data.ConnectionState.Open)
                    conexionBD.Close();
            }
        }

        public void CambiarEstado(int idSolicitud, EstadoSolicitud estado)
        {
            SqlConnection conexionBD = conexion.ObtenerConexion();
            try
            {
                conexionBD.Open();
                string consulta = @"update Solicitud
                                    set Estado = @Estado
                                    where IdSolicitud = @IdSolicitud";
                SqlCommand comando = new SqlCommand(consulta, conexionBD);
                comando.Parameters.AddWithValue("@Estado", estado.ToString());
                comando.Parameters.AddWithValue("@IdSolicitud", idSolicitud);

                if (comando.ExecuteNonQuery() == 0)
                    throw new Exception("No se encontro la solicitud que quieres cambiar");
            }
            finally
            {
                if (conexionBD.State == System.Data.ConnectionState.Open)
                    conexionBD.Close();
            }
        }

        public void ModificarSolicitud(Solicitud solicitud)
        {
            SqlConnection conexionBD = conexion.ObtenerConexion();
            SqlTransaction? transaction = null;
            try
            {
                conexionBD.Open();
                transaction = conexionBD.BeginTransaction();

                string consulta = @"update Solicitud
                                    set Estado = @Estado, IdCli = @IdCli, IdEvento = @IdEvento
                                    where IdSolicitud = @IdSolicitud";

                SqlCommand comando = new SqlCommand(consulta, conexionBD, transaction);
                comando.Parameters.AddWithValue("@Estado", EstadoSolicitud.Modificada.ToString());
                comando.Parameters.AddWithValue("@IdCli", solicitud.IdCliente);
                comando.Parameters.AddWithValue("@IdEvento", solicitud.IdEvento);
                comando.Parameters.AddWithValue("@IdSolicitud", solicitud.Id);
                if (comando.ExecuteNonQuery() == 0)
                    throw new Exception("No se encontro la solicitud que quieres modificar");


                consulta = @"delete from Solicitud_Equipo
                             where IdSolicitud = @IdSolicitud";
                comando = new SqlCommand(consulta, conexionBD, transaction);
                comando.Parameters.AddWithValue("@IdSolicitud", solicitud.Id);
                comando.ExecuteNonQuery();

                foreach (SolicitudEquipo solicitudEquipo in solicitud.Equipos)
                {
                    consulta = @"insert into Solicitud_Equipo(IdSolicitud, IdEquipo, CantidadRequerida)
                                 values (@IdSolicitud, @IdEquipo, @CantidadRequerida)";

                    comando = new SqlCommand(consulta, conexionBD, transaction);
                    comando.Parameters.AddWithValue("@IdSolicitud", solicitud.Id);
                    comando.Parameters.AddWithValue("@IdEquipo", solicitudEquipo.IdEquipo);
                    comando.Parameters.AddWithValue("@CantidadRequerida", solicitudEquipo.CantidadRequerida);
                    comando.ExecuteNonQuery();
                }

                transaction.Commit();
                solicitud.Estado = EstadoSolicitud.Modificada;
            }
            catch(Exception)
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

        public void AceptarSolicitud(Solicitud solicitud, Contratacion contratacion)
        {
            SqlConnection conexionBD = conexion.ObtenerConexion();
            SqlTransaction? transaction = null;
            try
            {
                conexionBD.Open();
                transaction = conexionBD.BeginTransaction();

                string consulta = @"update Solicitud
                                    set Estado = @Estado
                                    where IdSolicitud = @IdSolicitud and (Estado = 'Pendiente' or Estado = 'Modificada')";

                SqlCommand comando = new SqlCommand(consulta, conexionBD, transaction);
                comando.Parameters.AddWithValue("@Estado", EstadoSolicitud.Aceptada.ToString());
                comando.Parameters.AddWithValue("@IdSolicitud", solicitud.Id);
                if (comando.ExecuteNonQuery() == 0)
                    throw new Exception("La solicitud ya no esta pendiente o modificada");

                consulta = @"insert into Contratacion(FechaDesde, FechaHasta, Estado, ImporteTotal, Observacion, IdSolicitud)
                             output inserted.IdContrat
                             values(@FechaDesde, @FechaHasta, @Estado, @ImporteTotal, @Observacion, @IdSolicitud)";

                comando = new SqlCommand(consulta, conexionBD, transaction);
                comando.Parameters.AddWithValue("@FechaDesde", solicitud.FechaDesde.Date);
                comando.Parameters.AddWithValue("@FechaHasta", solicitud.FechaHasta.Date);
                comando.Parameters.AddWithValue("@Estado", ((char)contratacion.Estado).ToString());
                comando.Parameters.AddWithValue("@ImporteTotal", contratacion.ImporteTotal);
                comando.Parameters.AddWithValue("@Observacion", (object?)contratacion.Observacion ?? DBNull.Value);
                comando.Parameters.AddWithValue("@IdSolicitud", solicitud.Id);
                contratacion.Id = (int)comando.ExecuteScalar();

                int dias = (solicitud.FechaHasta.Date - solicitud.FechaDesde.Date).Days + 1;
                foreach (SolicitudEquipo equipo in contratacion.Equipos)
                {
                    consulta = @"insert into Equipo_Contratacion(IdContrat, IdEquipo, Cantidad, DiasContratados, PrecioUnitario)
                                 values(@IdContrat, @IdEquipo, @Cantidad, @Dias, @Precio)";
                    comando = new SqlCommand(consulta, conexionBD, transaction);
                    comando.Parameters.AddWithValue("@IdContrat", contratacion.Id);
                    comando.Parameters.AddWithValue("@IdEquipo", equipo.IdEquipo);
                    comando.Parameters.AddWithValue("@Cantidad", equipo.CantidadRequerida);
                    comando.Parameters.AddWithValue("@Dias", dias);
                    comando.Parameters.AddWithValue("@Precio", equipo.PrecioUnitario);
                    comando.ExecuteNonQuery();
                }

                transaction.Commit();
                solicitud.Estado = EstadoSolicitud.Aceptada;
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

        public int ObtenerDisponibilidad(int idEquipo, int idEvento)
        {
            SqlConnection conexionBD = conexion.ObtenerConexion();
            SqlDataReader? dataReader = null;
            try
            {
                conexionBD.Open();
                string consulta = @"select FechaInicio, FechaFin
                                    from Evento
                                    where IdEvento = @IdEvento";
                SqlCommand comando = new SqlCommand(consulta, conexionBD);
                comando.Parameters.AddWithValue("@IdEvento", idEvento);
                dataReader = comando.ExecuteReader();
                if (!dataReader.Read())
                    throw new Exception("No se encontro el evento");

                DateTime fechaInicio = dataReader.GetDateTime(0);
                DateTime fechaFin = dataReader.GetDateTime(1);
                dataReader.Close();

                consulta = @"select Grupo, Estado
                            from Equipo
                            where IdEquipo = @IdEquipo";
                comando = new SqlCommand(consulta, conexionBD);
                comando.Parameters.AddWithValue("@IdEquipo", idEquipo);
                dataReader = comando.ExecuteReader();
                if (!dataReader.Read())
                    throw new Exception("No se encontro el equipo");

                GrupoEquipo grupo = Enum.Parse<GrupoEquipo>(dataReader.GetString(0));
                EstadoEquipo estado = Enum.Parse<EstadoEquipo>(dataReader.GetString(1), true);
                dataReader.Close();

                int total = 0;
                if (grupo == GrupoEquipo.Cantidad)
                {
                    consulta = @"select CantidadTotal
                                from Existencia
                                where IdEquipo = @IdEquipo";

                    comando = new SqlCommand(consulta, conexionBD);
                    comando.Parameters.AddWithValue("@IdEquipo", idEquipo);
                    dataReader = comando.ExecuteReader();
                    
                    while (dataReader.Read())
                        total += dataReader.GetInt32(0);

                    dataReader.Close();
                }
                else if (grupo == GrupoEquipo.Individual)
                {
                    if (estado != EstadoEquipo.FueraDeServicio &&
                        estado != EstadoEquipo.EnMantenimiento)
                    {
                        total = 1;
                    }
                }
                
                int comprometido = 0;
                consulta = @"select ec.Cantidad
                            from Equipo_Contratacion ec
                            join Contratacion c on c.IdContrat = ec.IdContrat
                            where ec.IdEquipo = @IdEquipo and (c.Estado = 'A' or c.Estado = 'M') and c.FechaDesde <= @FechaFin and c.FechaHasta >= @FechaInicio";
                comando = new SqlCommand(consulta, conexionBD);
                comando.Parameters.AddWithValue("@IdEquipo", idEquipo);
                comando.Parameters.AddWithValue("@FechaInicio", fechaInicio.Date);
                comando.Parameters.AddWithValue("@FechaFin", fechaFin.Date);
                dataReader = comando.ExecuteReader();
                while (dataReader.Read())
                    comprometido = comprometido + dataReader.GetInt32(0);
                dataReader.Close();

                return total - comprometido;
            }
            finally
            {
                if (dataReader != null)
                    dataReader.Close();

                if (conexionBD.State == System.Data.ConnectionState.Open)
                    conexionBD.Close();
            }
        }

        public List<Solicitud> ObtenerSolicitudes()
        {
            List<Solicitud> solicitudes = new List<Solicitud>();
            SqlConnection conexionBD = conexion.ObtenerConexion();
            SqlDataReader? dataReader = null;
            try
            {
                conexionBD.Open();
                string consulta = @"select S.IdSolicitud, S.Fecha, S.Estado, S.IdCli, S.IdEvento, E.FechaInicio, E.FechaFin
                                    from Solicitud S
                                    join Evento E on E.IdEvento = S.IdEvento
                                    order by S.IdSolicitud desc";
                SqlCommand comando = new SqlCommand(consulta, conexionBD);
                dataReader = comando.ExecuteReader();

                while (dataReader.Read())
                {
                    Solicitud solicitud= new Solicitud()
                    {
                        Id = dataReader.GetInt32(0),
                        Fecha = dataReader.GetDateTime(1),
                        Estado = Enum.Parse<EstadoSolicitud>(dataReader.GetString(2)),
                        IdCliente = dataReader.GetGuid(3),
                        IdEvento = dataReader.GetInt32(4),
                        FechaDesde = dataReader.GetDateTime(5),
                        FechaHasta = dataReader.GetDateTime(6)
                    };
                    solicitudes.Add(solicitud);
                }
            }
            finally
            {
                if (dataReader != null)
                    dataReader.Close();

                if (conexionBD.State == System.Data.ConnectionState.Open)
                    conexionBD.Close();
            }
            foreach (Solicitud solicitud in solicitudes)
            {
                solicitud.Equipos = ObtenerEquiposSolicitados(solicitud.Id);
            }
            return solicitudes;
        }

        private List<SolicitudEquipo> ObtenerEquiposSolicitados(int idSolicitud)
        {
            List<SolicitudEquipo> equipos = new List<SolicitudEquipo>();
            SqlConnection conexionBD = conexion.ObtenerConexion();
            SqlDataReader? dataReader = null;
            try
            {
                conexionBD.Open();
                string consulta = @"select S.IdEquipo, E.NombreEquip, S.CantidadRequerida, E.Precio
                                    from Solicitud_Equipo S
                                    join Equipo E on E.IdEquipo = S.IdEquipo
                                    where S.IdSolicitud = @IdSolicitud";
                SqlCommand comando = new SqlCommand(consulta, conexionBD);
                comando.Parameters.AddWithValue("@IdSolicitud", idSolicitud);
                dataReader = comando.ExecuteReader();
                while (dataReader.Read())
                {
                    SolicitudEquipo solicitudEquipo = new SolicitudEquipo()
                    {
                        IdEquipo = dataReader.GetInt32(0),
                        NombreEquipo = dataReader.GetString(1),
                        CantidadRequerida = dataReader.GetInt32(2),
                        PrecioUnitario = dataReader.GetDecimal(3)
                    };
                    equipos.Add(solicitudEquipo);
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
    }
}
