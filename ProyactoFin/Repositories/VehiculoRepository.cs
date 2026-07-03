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
    public class VehiculoRepository
    {
        MysqlConnector db;
        public VehiculoRepository()
        {
            db = new MysqlConnector();
        }
        public List<Vehiculo> GetAll()
        {
            List<Vehiculo> lista = new();
            using (var con = db.GetConnection())
            {
                con.Open();
                string sql = @"
                SELECT
                    v.IdVehiculo,
                    v.IdModelo,
                    v.IdAlmacen,
                    v.VIN,
                    v.Placa,
                    v.Color,
                    v.Estado,
                    v.PrecioBase,
                    m.Nombre AS ModeloNombre,
                    ma.Nombre AS MarcaNombre
                FROM Vehiculo v
                INNER JOIN Modelo m
                    ON v.IdModelo = m.IdModelo
                INNER JOIN Marca ma
                    ON m.IdMarca = ma.IdMarca
                WHERE v.Estado = 'Disponible';
                ";
                MySqlCommand cmd =
                new MySqlCommand(sql, con);
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new Vehiculo
                    {
                        IdVehiculo =
                    reader.GetInt32("IdVehiculo"),
                        IdModelo =
                    reader.GetInt32("IdModelo"),
                        IdAlmacen =
                    reader.GetInt32("IdAlmacen"),
                        VIN =
                    reader.GetString("VIN"),
                        Placa =
                    reader.GetString("Placa"),
                        Color =
                    reader.GetString("Color"),
                        Estado =
                    reader.GetString("Estado"),
                        PrecioBase =
                    reader.GetDecimal("PrecioBase"),
                        ModeloNombre =
                    reader.GetString("ModeloNombre"),
                        MarcaNombre =
                    reader.GetString("MarcaNombre")
                    });
                }
            }
            return lista;
        }
        public void Insertar(Vehiculo v)
        {
            using (var con = db.GetConnection())
            {
                con.Open();
                string sql = @"
                INSERT INTO Vehiculo
                (IdModelo,IdAlmacen,VIN,Placa,Color,Estado,PrecioBase)
                VALUES
                (@Modelo,@Almacen,@VIN,@Placa,@Color,@Estado,@Precio)
                ";
                MySqlCommand cmd =
                new MySqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@Modelo",
                v.IdModelo);
                cmd.Parameters.AddWithValue("@Almacen",
                v.IdAlmacen);
                cmd.Parameters.AddWithValue("@VIN",
                v.VIN);
                cmd.Parameters.AddWithValue("@Placa",
                v.Placa);
                cmd.Parameters.AddWithValue("@Color",
                v.Color);
                cmd.Parameters.AddWithValue("@Estado",
                v.Estado);
                cmd.Parameters.AddWithValue("@Precio",
                v.PrecioBase);
                cmd.ExecuteNonQuery();
            }
        }
        public void Eliminar(int id)
        {
            using (var con = db.GetConnection())
            {
                con.Open();
                MySqlCommand cmd =
                new MySqlCommand(
                "DELETE FROM Vehiculo WHERE IdVehiculo=@id"
                , con);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }
        public void CambiarEstado(int idVehiculo, string estado)
        {
            using (var con = db.GetConnection())
            {
                con.Open();
                string sql = @"
                UPDATE Vehiculo
                SET Estado=@Estado
                WHERE IdVehiculo=@Id
                ";
                MySqlCommand cmd =
                new MySqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@Estado", estado);
                cmd.Parameters.AddWithValue("@Id", idVehiculo);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
