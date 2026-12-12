using AV.Entities;
using AV.Entities.Enumerators;
using AV.Persistencia.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace AV.Data.Repositorios
{
    public class PagoRepositorio : IPagoRepositorio
    {
        private ConexionDB conexion = new ConexionDB();

        public void AgregarPago(Pago pago)
        {
            SqlConnection conexionBD = conexion.ObtenerConexion();
            try
            {
                conexionBD.Open();
                string consulta = @"insert into Pago(Fecha, Monto, MedioPago, IdContrat)
                                    output inserted.IdPago
                                    values (@Fecha, @Monto, @MedioPago, @IdContrat)";

                SqlCommand comando = new SqlCommand(consulta, conexionBD);
                comando.Parameters.AddWithValue("@Fecha", pago.Fecha.Date);
                comando.Parameters.AddWithValue("@Monto", pago.Monto);
                comando.Parameters.AddWithValue("@MedioPago", AbreviarMetodoPago(pago.MedioPago));
                comando.Parameters.AddWithValue("@IdContrat", pago.IdContratacion);
                pago.Id = (int)comando.ExecuteScalar();

            }
            finally
            {
                if (conexionBD.State == System.Data.ConnectionState.Open)
                    conexionBD.Close();
            }
        }

        public List<Pago> ObtenerPagos()
        {
            List<Pago> pagos = new List<Pago>();
            SqlConnection conexionBD = conexion.ObtenerConexion();
            SqlDataReader? dataReader = null;
            try
            {
                conexionBD.Open();
                string consulta = @"select IdPago, Fecha, Monto, MedioPago, IdContrat 
                                    from Pago";
                SqlCommand comando = new SqlCommand(consulta, conexionBD);
                dataReader = comando.ExecuteReader();
                while(dataReader.Read())
                {
                    Pago pago = new Pago()
                    {
                        Id = dataReader.GetInt32(0),
                        Fecha = dataReader.GetDateTime(1),
                        Monto = dataReader.GetDecimal(2),
                        MedioPago = (MedioPago)dataReader.GetString(3)[0],
                        IdContratacion = dataReader.GetInt32(4)
                    };
                    pagos.Add(pago);
                }
                return pagos;
            }
            finally
            {
                if (dataReader != null)
                    dataReader.Close();

                if (conexionBD.State == System.Data.ConnectionState.Open)
                    conexionBD.Close();
            }
        }


        public List<Pago> ObtenerPagosContratacion(int idContrat)
        {
            List<Pago> pagos = new List<Pago>();
            SqlConnection conexionBD = conexion.ObtenerConexion();
            SqlDataReader? dataReader = null;
            try
            {
                conexionBD.Open();
                string consulta = @"select IdPago, Fecha, Monto, MedioPago, IdContrat 
                                    from Pago
                                    where IdContrat = @IdContrat";
                SqlCommand comando = new SqlCommand(consulta, conexionBD);
                comando.Parameters.AddWithValue("@IdContrat", idContrat);
                dataReader = comando.ExecuteReader();
                while (dataReader.Read())
                {
                    Pago pago = new Pago()
                    {
                        Id = dataReader.GetInt32(0),
                        Fecha = dataReader.GetDateTime(1),
                        Monto = dataReader.GetDecimal(2),
                        MedioPago = (MedioPago)dataReader.GetString(3)[0],
                        IdContratacion = dataReader.GetInt32(4)
                    };
                    pagos.Add(pago);
                }
            }
            finally
            {
                if (dataReader != null)
                    dataReader.Close();

                if (conexionBD.State == System.Data.ConnectionState.Open)
                    conexionBD.Close();
            }
            return pagos;
        }

        public SaldoContratacion ObtenerSaldo(int idContrat)
        {
            SaldoContratacion? saldo = null;
            SqlConnection conexionBD = conexion.ObtenerConexion();
            SqlDataReader? dataReader = null;
            try
            {
                conexionBD.Open();
                string consulta = @"select c.IdPago"
            }
            catch (Exception)
            {

                throw;
            }
        }

        private static char AbreviarMetodoPago(MedioPago medio)
        {
            switch (medio)
            {
                case MedioPago.Efectivo:
                    return 'E';

                case MedioPago.DebitoCredito:
                    return 'T';

                default:
                    throw new Exception("Metodo de pago invalido");
            }
        }

        private static MedioPago MetodoPagoCompleto(char abreviado)
        {
            switch (abreviado)
            {
                case 'E':
                    return MedioPago.Efectivo;

                case 'T':
                    return MedioPago.DebitoCredito;

                default:
                    throw new Exception("Abreviacion desconocida: " + abreviado);
            }
        }
    }
}
