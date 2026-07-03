using MySqlConnector;
using ProyactoFin.DBOrm;
using ProyactoFin.Models;
using ProyactoFin.Reports;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyactoFin.Repositories
{
    public class FacturaRepository
    {
        MysqlConnector db;
        public FacturaRepository()
        {
            db = new MysqlConnector();
        }
        public void Insertar(Factura factura)
        {
            using (var con = db.GetConnection())
            {
                con.Open();
                string sql = @"
                INSERT INTO Factura
                (
                IdVenta,
                NumeroFactura,
                Impuestos,
                TotalConImpuestos,
                EstadoFactura
                )
                VALUES
                (
                @Venta,
                @Numero,
                @Impuesto,
                @Total,
                @Estado
                )
                ";
                MySqlCommand cmd =
                new MySqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@Venta",
                factura.IdVenta);
                cmd.Parameters.AddWithValue("@Numero",
                factura.NumeroFactura);
                cmd.Parameters.AddWithValue("@Impuesto",
                factura.Impuestos);
                cmd.Parameters.AddWithValue("@Total",
                factura.TotalConImpuestos);
                cmd.Parameters.AddWithValue("@Estado",
                factura.EstadoFactura);
                cmd.ExecuteNonQuery();
            }
        }
        public FacturaReporte ObtenerReporte(int idVenta)
        {
            FacturaReporte datos = new FacturaReporte();

            using (var con = db.GetConnection())
            {
                con.Open();

                string sql = @"
        SELECT
            f.NumeroFactura,
            f.FechaEmision,
            CONCAT(c.Nombre,' ',c.Apellido) AS Cliente,
            c.DocumentoIdentidad,
            ma.Nombre AS Marca,
            mo.Nombre AS Modelo,
            v.VIN,
            dv.PrecioVenta,
            f.TotalConImpuestos
        FROM Factura f
        INNER JOIN Venta ve
            ON f.IdVenta = ve.IdVenta
        INNER JOIN Cliente c
            ON ve.IdCliente = c.IdCliente
        INNER JOIN DetalleVenta dv
            ON ve.IdVenta = dv.IdVenta
        INNER JOIN Vehiculo v
            ON dv.IdVehiculo = v.IdVehiculo
        INNER JOIN Modelo mo
            ON v.IdModelo = mo.IdModelo
        INNER JOIN Marca ma
            ON mo.IdMarca = ma.IdMarca
        WHERE f.IdVenta = @id
        ";

                MySqlCommand cmd = new MySqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@id", idVenta);

                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    if (string.IsNullOrEmpty(datos.NumeroFactura))
                    {
                        datos.NumeroFactura = reader["NumeroFactura"].ToString();
                        datos.Fecha = Convert.ToDateTime(reader["FechaEmision"]);
                        datos.Cliente = reader["Cliente"].ToString();
                        datos.Documento = reader["DocumentoIdentidad"].ToString();
                        datos.Total = Convert.ToDecimal(reader["TotalConImpuestos"]);
                    }
                    datos.Vehiculos.Add(new DetalleFactura
                    {
                        Marca = reader["Marca"].ToString(),
                        Modelo = reader["Modelo"].ToString(),
                        VIN = reader["VIN"].ToString(),
                        Precio = Convert.ToDecimal(reader["PrecioVenta"])
                    });
                }
            }
            return datos;
        }
        public bool ExisteFactura(int idVenta)
        {
            using (var con = db.GetConnection())
            {
                con.Open();

                string sql = @"
                SELECT COUNT(*)
                FROM Factura
                WHERE IdVenta = @id";

                MySqlCommand cmd = new MySqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@id", idVenta);

                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }   

    }

}
