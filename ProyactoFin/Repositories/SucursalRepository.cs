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
    public class SucursalRepository
    {
        MysqlConnector db;
        public SucursalRepository()
        {
            db = new MysqlConnector();
        }
        public List<Sucursal> GetAll()
        {
            List<Sucursal> lista = new();
            using (var con = db.GetConnection())
            {
                con.Open();
                string sql = "SELECT * FROM Sucursal";
                MySqlCommand cmd =
                new MySqlCommand(sql, con);
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new Sucursal
                    {
                        IdSucursal =
                    reader.GetInt32("IdSucursal"),
                        Nombre =
                    reader.GetString("Nombre")
                    });
                }
            }
            return lista;
        }
    }
}
