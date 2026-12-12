using AV.Entities;
using AV.Entities.Enumerators;
using AV.Persistencia.Interfaces;
using Microsoft.Data.SqlClient;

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
                        MedioPago = MetodoPagoCompleto(dataReader.GetString(3)[0]),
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

        public SaldoContratacion? ObtenerSaldo(int idContratacion)
        {
            SqlConnection conexionBD = conexion.ObtenerConexion();
            SqlDataReader? dataReader = null;
            try
            {
                conexionBD.Open();
                string consulta = @"select ImporteTotal 
                                    from Contratacion
                                    where IdContrat = @IdContrat";
                SqlCommand comando = new SqlCommand(consulta, conexionBD);
                comando.Parameters.AddWithValue("@IdContrat", idContratacion);
                dataReader = comando.ExecuteReader();
                if (!dataReader.Read())
                    return null;
                decimal importe = dataReader.GetDecimal(0);
                dataReader.Close();

                decimal cargos = 0;
                consulta = @"select Monto
                            from Cargo
                            where IdContrat = @IdContrat";
                comando = new SqlCommand(consulta, conexionBD);
                comando.Parameters.AddWithValue("@IdContrat", idContratacion);
                dataReader = comando.ExecuteReader();
                while (dataReader.Read())
                {
                    cargos = cargos + dataReader.GetDecimal(0);
                }
                dataReader.Close();

                decimal pagos = 0;
                consulta = @"select Monto
                            from Pago
                            where IdContrat = @IdContrat";
                comando = new SqlCommand(consulta, conexionBD);
                comando.Parameters.AddWithValue("@IdContrat", idContratacion);
                dataReader = comando.ExecuteReader();
                while (dataReader.Read())
                {
                    pagos = pagos + dataReader.GetDecimal(0);
                }
                dataReader.Close();

                SaldoContratacion saldo = new SaldoContratacion()
                {
                    IdContratacion = idContratacion,
                    ImporteTotal = importe,
                    Cargos = cargos,
                    Pagos = pagos
                };
                saldo.calcularSaldo();
                return saldo;

            }
            finally
            {
                if (dataReader != null)
                    dataReader.Close();

                if (conexionBD.State == System.Data.ConnectionState.Open)
                    conexionBD.Close();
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
