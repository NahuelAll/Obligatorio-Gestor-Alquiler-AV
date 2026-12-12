using AV.Entities;
using AV.Entities.Enumerators;
using AV.Persistencia.Interfaces;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace AV.Data.Repositorios
{
    public class EventoRepositorio : IEventoRepositorio
    {
        private ConexionDB conexion = new ConexionDB();

        public void AgregarEvento(Evento evento)
        {
            SqlConnection conexionBD = conexion.ObtenerConexion();
            try
            {
                conexionBD.Open();
                string consulta = @"insert into Evento(NombEvento, TipoEvento, FechaInicio, FechaFin, Direccion, HoraInicio, HoraFin, CantidadAsistencias)
                                    output inserted.IdEvento 
                                    values (@Nombre, @TipoEvento, @FechaInicio, @FechaFin, @Direccion, @HoraInicio, @HoraFin, @CantidadAsistentes)";

                SqlCommand comando = new SqlCommand(consulta, conexionBD);
                comando.Parameters.AddWithValue("@Nombre", evento.Nombre);
                comando.Parameters.AddWithValue("@TipoEvento", AbreviarTipoEvento(evento.TipoEvento));
                comando.Parameters.AddWithValue("@FechaInicio", evento.FechaInicio);
                comando.Parameters.AddWithValue("@FechaFin", evento.FechaFin);
                comando.Parameters.AddWithValue("@Direccion", evento.Direccion);
                comando.Parameters.AddWithValue("@HoraInicio", evento.HoraInicio);
                comando.Parameters.AddWithValue("@HoraFin", evento.HoraFin);
                comando.Parameters.AddWithValue("@CantidadAsistentes", evento.CantidadAsistentes);
                evento.Id = (int)comando.ExecuteScalar();
            }
            finally
            {
                if (conexionBD.State == System.Data.ConnectionState.Open)
                    conexionBD.Close();
            }
        }

        public void EliminarEvento(int id)
        {
            SqlConnection conexionBD = conexion.ObtenerConexion();
            try
            {
                conexionBD.Open();
                string consulta = @"if exists (select 1 from Solicitud where IdEvento = @Id)
                                    throw 71404, 'El evento tiene solicitudes registradas.', 1;

                                    delete from Tecnico_Evento
                                    where IdEvento = @Id;

                                    delete from Evento
                                    where IdEvento = @Id;";

                SqlCommand comando = new SqlCommand(consulta, conexionBD);
                comando.Parameters.AddWithValue("@Id", id);
                if (comando.ExecuteNonQuery() == 0)
                    throw new Exception("No se encontro el evento que quieres eliminar");
            }
            finally
            {
                if (conexionBD.State == System.Data.ConnectionState.Open)
                    conexionBD.Close();
            }
        }

        public void ModificarEvento(Evento evento)
        {
            SqlConnection conexionBD = conexion.ObtenerConexion();
            try
            {
                conexionBD.Open();
                string consulta = @"update Evento
                                set NombEvento = @Nombre, TipoEvento = @TipoEvento, FechaInicio = @FechaInicio, FechaFin = @FechaFin, Direccion = @Direccion, HoraInicio = @HoraInicio,
                                    HoraFin = @HoraFin, CantidadAsistencias = @CantidadAsistentes
                                where IdEvento = @Id";

                SqlCommand comando = new SqlCommand(consulta, conexionBD);
                comando.Parameters.AddWithValue("@Id", evento.Id);
                comando.Parameters.AddWithValue("@Nombre", evento.Nombre);
                comando.Parameters.AddWithValue("@TipoEvento", AbreviarTipoEvento(evento.TipoEvento));
                comando.Parameters.AddWithValue("@FechaInicio", evento.FechaInicio);
                comando.Parameters.AddWithValue("@FechaFin", evento.FechaFin);
                comando.Parameters.AddWithValue("@Direccion", evento.Direccion);
                comando.Parameters.AddWithValue("@HoraInicio", evento.HoraInicio);
                comando.Parameters.AddWithValue("@HoraFin", evento.HoraFin);
                comando.Parameters.AddWithValue("@CantidadAsistentes", evento.CantidadAsistentes);
                if (comando.ExecuteNonQuery() == 0)
                    throw new Exception("No se encontro el evento que quieres modificar");
            }
            finally
            {
                if (conexionBD.State == System.Data.ConnectionState.Open)
                    conexionBD.Close();
            }
        }
        public List<Evento> ObtenerEventos()
        {
            List<Evento> eventos = new List<Evento>();
            SqlConnection conexionBD = conexion.ObtenerConexion();
            SqlDataReader? dataReader = null;
            try
            {
                conexionBD.Open();
                string consulta = @"select IdEvento, NombEvento, TipoEvento, FechaInicio, FechaFin, Direccion, HoraInicio, HoraFin, CantidadAsistencias 
                                    from Evento";
                SqlCommand comando = new SqlCommand(consulta, conexionBD);
                dataReader = comando.ExecuteReader();
                
                while (dataReader.Read())
                {
                    Evento evento = new Evento()
                    {
                        Id = dataReader.GetInt32(0),
                        Nombre = dataReader.GetString(1),
                        TipoEvento = TipoEventoCompleto(dataReader.GetString(2)),
                        FechaInicio = dataReader.GetDateTime(3),
                        FechaFin = dataReader.GetDateTime(4),
                        Direccion = dataReader.GetString(5),
                        HoraInicio = dataReader.GetTimeSpan(6),
                        HoraFin = dataReader.GetTimeSpan(7),
                        CantidadAsistentes = dataReader.GetInt32(8)
                    };
                    eventos.Add(evento);
                }
            }
            finally
            {
                if (dataReader != null)
                    dataReader.Close();

                if (conexionBD.State == System.Data.ConnectionState.Open)
                    conexionBD.Close();
            }
            return eventos;
        }

        private static string AbreviarTipoEvento(TipoEvento tipo)
        {
            switch (tipo)
            {
                case TipoEvento.Casamiento:
                    return "CAS";

                case TipoEvento.Congresos:
                    return "CON";

                case TipoEvento.Fiesta:
                    return "FIE";

                case TipoEvento.Espectaculo:
                    return "ESP";

                case TipoEvento.PresentacionEmpresarial:
                    return "PRE";

                case TipoEvento.ActividadInstitucional:
                    return "ACT";

                default:
                    throw new Exception("Tipo de evento no valido");
            }
        }

        private static TipoEvento TipoEventoCompleto(string abreviado)
        {
            switch (abreviado)
            {
                case "CAS":
                    return TipoEvento.Casamiento;

                case "CON":
                    return TipoEvento.Congresos;

                case "FIE":
                    return TipoEvento.Fiesta;

                case "ESP":
                    return TipoEvento.Espectaculo;

                case "PRE":
                    return TipoEvento.PresentacionEmpresarial;

                case "ACT":
                    return TipoEvento.ActividadInstitucional;

                default:
                    throw new Exception("Codigo de tipo de evento desconocido: " + abreviado);
            }
        }
    }
}
