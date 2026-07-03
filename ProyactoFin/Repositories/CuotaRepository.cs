using MySqlConnector;
using ProyactoFin.DBOrm;
using ProyactoFin.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyactoFin.Repositories
{
    public class CuotaRepository
    {
        MysqlConnector db;
        public CuotaRepository()
        {
            db = new MysqlConnector();
        }
        public void Insertar(Cuota cuota)
        {
            using (var con = db.GetConnection())
            {
                con.Open();
                string sql = @"
                INSERT INTO Cuota
                (
                    IdCredito,
                    NumeroCuota,
                    Monto,
                    FechaVencimiento,
                    Estado
                )
                VALUES
                (
                    @Credito,
                    @Numero,
                    @Monto,
                    @Fecha,
                    @Estado
                );";
                MySqlCommand cmd = new MySqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@Credito", cuota.IdCredito);
                cmd.Parameters.AddWithValue("@Numero", cuota.NumeroCuota);
                cmd.Parameters.AddWithValue("@Monto", cuota.Monto);
                cmd.Parameters.AddWithValue("@Fecha", cuota.FechaVencimiento);
                cmd.Parameters.AddWithValue("@Estado", cuota.Estado);
                cmd.ExecuteNonQuery();
            }
        }
        public List<CuotaVista> ListarPorCredito(int idCredito)
        {
            List<CuotaVista> lista = new List<CuotaVista>();
            using (var con = db.GetConnection())
            {
                con.Open();
                string sql = @"
                SELECT
                    IdCuota,
                    NumeroCuota,
                    Monto,
                    FechaVencimiento,
                    Estado
                FROM Cuota
                WHERE IdCredito=@id
                ORDER BY NumeroCuota";

                MySqlCommand cmd = new MySqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@id", idCredito);
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new CuotaVista
                    {
                        IdCuota = Convert.ToInt32(reader["IdCuota"]),
                        Numero = Convert.ToInt32(reader["NumeroCuota"]),
                        Monto = Convert.ToDecimal(reader["Monto"]),
                        Fecha = Convert.ToDateTime(reader["FechaVencimiento"]),
                        Estado = reader["Estado"].ToString()
                    });
                }
            }
            return lista;
        }
        public void MarcarComoPagada(int idCuota)
        {
            using (var con = db.GetConnection())
            {
                con.Open();
                string sql = @"
                UPDATE Cuota
                SET Estado = 'Pagado'
                WHERE IdCuota = @id";
                MySqlCommand cmd = new MySqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@id", idCuota);
                cmd.ExecuteNonQuery();
            }
        }
        public bool ExistenPendientes(int idCredito)
        {
            using (var con = db.GetConnection())
            {
                con.Open();
                string sql = @"
                SELECT COUNT(*)
                FROM Cuota
                WHERE IdCredito=@id
                AND Estado='Pendiente'";
                MySqlCommand cmd = new MySqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@id", idCredito);
                int cantidad = Convert.ToInt32(cmd.ExecuteScalar());
                return cantidad > 0;
            }
        }
    }
}
