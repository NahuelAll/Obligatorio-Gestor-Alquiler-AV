using AV.Entities;
using AV.Entities.Enumerators;
using AV.Persistencia.Interfaces;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace AV.Data.Repositorios
{
    public class ContratacionRepositorio : IContratacionRepositorio
    {
        private ConexionDB conexion = new ConexionDB();
        public List<Contratacion> ObtenerContrataciones()
        {
            List<Contratacion> contrataciones = new List<Contratacion>();
            SqlConnection conexionBD = conexion.ObtenerConexion();
            SqlDataReader? dataReader = null;

            try
            {
                conexionBD.Open();
                string consulta = @"select C.IdContrat, C.Fecha, C.FechaDesde, C.FechaHasta, C.Estado, C.ImporteTotal, C.Observacion,
                                    S.IdSolicitud, S.IdCli, S.IdEvento
                                    from Contratacion C
                                    join Solicitud S on S.IdSolicitud = C.IdSolicitud";
                SqlCommand comando = new SqlCommand(consulta, conexionBD);
                dataReader = comando.ExecuteReader();
                while (dataReader.Read())
                {
                    Solicitud solicitud = new Solicitud()
                    {
                        Id = dataReader.GetInt32(7),
                        IdCliente = dataReader.GetGuid(8),
                        IdEvento = dataReader.GetInt32(9),
                        FechaDesde = dataReader.GetDateTime(2),
                        FechaHasta = dataReader.GetDateTime(3)
                    };

                    Contratacion contratacion = new Contratacion()
                    {
                        Id = dataReader.GetInt32(0),
                        Fecha = dataReader.GetDateTime(1),
                        Estado = (EstadoContratacion)dataReader.GetString(4)[0],
                        ImporteTotal = dataReader.GetDecimal(5),
                        Solicitud = solicitud
                    };
                    if (dataReader.IsDBNull(6))
                    {
                        contratacion.Observacion = null;
                    }
                    else
                    {
                        contratacion.Observacion = dataReader.GetString(6);
                    }

                    contrataciones.Add(contratacion);
                }
            }
            finally
            {
                if (dataReader != null)
                    dataReader.Close();

                if (conexionBD.State == System.Data.ConnectionState.Open)
                    conexionBD.Close();
            }
            return contrataciones;
        }
    }
}
