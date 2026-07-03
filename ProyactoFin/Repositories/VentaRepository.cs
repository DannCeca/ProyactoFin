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
    public class VentaRepository
    {
        MysqlConnector db;
        public VentaRepository()
        {
            db = new MysqlConnector();
        }
        public int Insertar(Venta venta)
        {
            int idVenta = 0;
            using (var con = db.GetConnection())
            {
                con.Open();
                string sql = @"
                INSERT INTO Venta
                (IdCliente,
                IdEmpleado,
                IdSucursal,
                EstadoVenta,
                MontoTotal,
                MetodoPago)
                VALUES
                (@Cliente,
                @Empleado,
                @Sucursal,
                @Estado,
                @Monto,
                @Pago);
                SELECT LAST_INSERT_ID();
                ";
                MySqlCommand cmd =
                new MySqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@Cliente",
                venta.IdCliente);
                cmd.Parameters.AddWithValue("@Empleado",
                venta.IdEmpleado);
                cmd.Parameters.AddWithValue("@Sucursal",
                venta.IdSucursal);
                cmd.Parameters.AddWithValue("@Estado",
                venta.EstadoVenta);
                cmd.Parameters.AddWithValue("@Monto",
                venta.MontoTotal);
                cmd.Parameters.AddWithValue("@Pago",
                venta.MetodoPago);
                idVenta =
                Convert.ToInt32(cmd.ExecuteScalar());
            }
            return idVenta;
        }
        public void InsertarDetalle(DetalleVenta detalle)
        {
            using (var con = db.GetConnection())
            {
                con.Open();
                string sql = @"
                INSERT INTO DetalleVenta
                (IdVenta,IdVehiculo,PrecioVenta,Descuento)
                VALUES
                (@Venta,@Vehiculo,@Precio,@Descuento)
                ";
                MySqlCommand cmd =
                new MySqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@Venta",
                detalle.IdVenta);
                cmd.Parameters.AddWithValue("@Vehiculo",
                detalle.IdVehiculo);
                cmd.Parameters.AddWithValue("@Precio",
                detalle.PrecioVenta);
                cmd.Parameters.AddWithValue("@Descuento",
                detalle.Descuento);
                cmd.ExecuteNonQuery();
            }
        }
        public List<HistorialVenta> ListarVentas()
        {
            List<HistorialVenta> lista = new();
            using (var con = db.GetConnection())
            {
                con.Open();
                string sql = @"
                SELECT
                    v.IdVenta,
                    v.Fecha,
                    CONCAT(c.Nombre,' ',c.Apellido) Cliente,
                    e.Nombre Empleado,
                    v.MetodoPago,
                    v.MontoTotal,
                    v.EstadoVenta
                FROM Venta v
                INNER JOIN Cliente c
                    ON v.IdCliente=c.IdCliente
                INNER JOIN Empleado e
                    ON v.IdEmpleado=e.IdEmpleado
                ORDER BY v.IdVenta DESC
                ";

                MySqlCommand cmd =
                    new MySqlCommand(sql, con);
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new HistorialVenta
                    {
                        IdVenta = reader.GetInt32("IdVenta"),
                        Fecha = reader.GetDateTime("Fecha"),
                        Cliente = reader.GetString("Cliente"),
                        Empleado = reader.GetString("Empleado"),
                        MetodoPago = reader.GetString("MetodoPago"),
                        Total = reader.GetDecimal("MontoTotal"),
                        Estado = reader.GetString("EstadoVenta")
                    });
                }
            }
            return lista;
        }
        public List<DetalleHistorialVenta> ObtenerDetalleVenta(int idVenta)
        {
            List<DetalleHistorialVenta> lista = new();
            using (var con = db.GetConnection())
            {
                con.Open();
                string sql = @"
                SELECT
                    ma.Nombre AS Marca,
                    mo.Nombre AS Modelo,
                    v.VIN,
                    dv.PrecioVenta
                FROM DetalleVenta dv
                INNER JOIN Vehiculo v
                    ON dv.IdVehiculo = v.IdVehiculo
                INNER JOIN Modelo mo
                    ON v.IdModelo = mo.IdModelo
                INNER JOIN Marca ma
                    ON mo.IdMarca = ma.IdMarca
                WHERE dv.IdVenta = @id
                ";

                MySqlCommand cmd =
                    new MySqlCommand(sql, con);

                cmd.Parameters.AddWithValue("@id", idVenta);
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new DetalleHistorialVenta
                    {
                        Marca = reader["Marca"].ToString(),
                        Modelo = reader["Modelo"].ToString(),
                        VIN = reader["VIN"].ToString(),
                        Precio = Convert.ToDecimal(reader["PrecioVenta"])
                    });
                }
            }
            return lista;
        }
    }
}
