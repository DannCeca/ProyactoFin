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
    public class CreditoRepository
    {
        MysqlConnector db;
        public CreditoRepository()
        {
            db = new MysqlConnector();
        }
        public int Insertar(Credito credito)
        {
            int idCredito = 0;

            using (var con = db.GetConnection())
            {
                con.Open();
                string sql = @"
                INSERT INTO Credito
                (
                    IdVenta,
                    MontoFinanciado,
                    TasaInteres,
                    PlazoMeses,
                    Estado
                )
                VALUES
                (
                    @Venta,
                    @Monto,
                    @Interes,
                    @Plazo,
                    @Estado
                );

                SELECT LAST_INSERT_ID();
                ";
                MySqlCommand cmd = new MySqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@Venta", credito.IdVenta);
                cmd.Parameters.AddWithValue("@Monto", credito.MontoFinanciado);
                cmd.Parameters.AddWithValue("@Interes", credito.TasaInteres);
                cmd.Parameters.AddWithValue("@Plazo", credito.PlazoMeses);
                cmd.Parameters.AddWithValue("@Estado", credito.Estado);
                idCredito = Convert.ToInt32(cmd.ExecuteScalar());
            }
            return idCredito;
        }
        public List<CreditoVista> ListarCreditos()
        {
            List<CreditoVista> lista = new();
            using (var con = db.GetConnection())
            {
                con.Open();
                string sql = @"
                SELECT
                    cr.IdCredito,
                    cr.IdVenta,
                    CONCAT(c.Nombre,' ',c.Apellido) AS Cliente,
                    cr.MontoFinanciado,
                    cr.TasaInteres,
                    cr.PlazoMeses,
                    cr.Estado
                FROM Credito cr
                INNER JOIN Venta v
                    ON cr.IdVenta = v.IdVenta
                INNER JOIN Cliente c
                    ON v.IdCliente = c.IdCliente
                ORDER BY cr.IdCredito DESC;
                ";
                MySqlCommand cmd = new MySqlCommand(sql, con);
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new CreditoVista()
                    {
                        IdCredito = reader.GetInt32("IdCredito"),
                        IdVenta = reader.GetInt32("IdVenta"),
                        Cliente = reader.GetString("Cliente"),
                        Monto = reader.GetDecimal("MontoFinanciado"),
                        Tasa = reader.GetDecimal("TasaInteres"),
                        Plazo = reader.GetInt32("PlazoMeses"),
                        Estado = reader.GetString("Estado")
                    });
                }
            }
            return lista;
        }
        public List<CuotaVista> ListarCuotas(int idCredito)
        {
            List<CuotaVista> lista = new();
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
                ORDER BY NumeroCuota;
                ";
                MySqlCommand cmd = new MySqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@id", idCredito);
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new CuotaVista()
                    {
                        IdCuota = reader.GetInt32("IdCuota"),
                        Numero = reader.GetInt32("NumeroCuota"),
                        Monto = reader.GetDecimal("Monto"),
                        Fecha = reader.GetDateTime("FechaVencimiento"),
                        Estado = reader.GetString("Estado")
                    });
                }
            }
            return lista;
        }
        public void PagarCuota(int idCuota)
        {
            using (var con = db.GetConnection())
            {
                con.Open();
                string sql = @"
                UPDATE Cuota
                SET Estado='Pagado'
                WHERE IdCuota=@id;
                ";
                MySqlCommand cmd = new MySqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@id", idCuota);

                cmd.ExecuteNonQuery();
            }
        }
        public void MarcarComoPagado(int idCredito)
        {
            using (var con = db.GetConnection())
            {
                con.Open();
                string sql = @"
                UPDATE Credito
                SET Estado='Pagado'
                WHERE IdCredito=@id";
                MySqlCommand cmd = new MySqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@id", idCredito);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
