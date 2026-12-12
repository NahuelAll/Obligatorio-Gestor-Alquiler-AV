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
                                    where IdSolicitud = @Idsolicitud";
                SqlCommand comando = new SqlCommand(consulta, conexionBD);
                comando.Parameters.AddWithValue("@Estado", estado.ToString());
                comando.Parameters.AddWithValue("@IdSolicitud", idSolicitud);

                var resultado = comando.ExecuteNonQuery();
                if (resultado == 0)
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
            SqlTransaction transaction = null;
            try
            {
                conexionBD.Open();
                transaction = conexionBD.BeginTransaction();

                string consulta = @"update Solicitud
                                    set Estado = @Estado, IdCli = @IdCli, IdEvento = @IdEvento
                                    where IdSolicitud = @Idsolicitud";
                SqlCommand comando = new SqlCommand(consulta, conexionBD, transaction);
                comando.Parameters.AddWithValue("@Estado", EstadoSolicitud.Modificada.ToString());
                comando.Parameters.AddWithValue("@IdCli", solicitud.IdCliente);
                comando.Parameters.AddWithValue("@IdEvento", solicitud.IdEvento);
                comando.Parameters.AddWithValue("@IdSolicitud", solicitud.Id);
                if (comando.ExecuteNonQuery() == 0)
                    throw new Exception("No se encontro la solicitud que quieres eliminar");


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
                string grupo = dataReader.GetString(0);
                string estado = dataReader.GetString(1);
                dataReader.Close();

                int total = 0;
                if (grupo == GrupoEquipo.Cantidad.ToString())
                {
                    consulta = @"select CantidadTotal
                                from Existencia
                                where IdEquipo = @IdEquipo";
                    comando = new SqlCommand(consulta, conexionBD);
                    comando.Parameters.AddWithValue("@IdEquipo", idEquipo);
                    dataReader = comando.ExecuteReader();
                    if (dataReader.Read())
                        total = dataReader.GetInt32(0);
                    dataReader.Close();
                }
                else if (estado != EstadoEquipo.FueraDeServicio.ToString() && estado != EstadoEquipo.EnMantenimiento.ToString())
                {
                    total = 1;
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
                string consulta = @"select S.IdEquipo, E.NombreEquip, S.CantidadRequerida
                                    from Solicitud_Equipo S
                                    join Equipo E on E.IdEquipo = S.IdEquipo
                                    where S.IdSolicitud = @IdSolicitud";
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
                        IdEvento = dataReader.GetInt32(4)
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
                string consulta = @"select S.IdEquipo, E.NombreEquip, S.CantidadRequerida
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
