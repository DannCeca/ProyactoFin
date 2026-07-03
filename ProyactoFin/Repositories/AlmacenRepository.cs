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
    public class AlmacenRepository
    {
        MysqlConnector db;
        public AlmacenRepository()
        {
            db = new MysqlConnector();
        }
        public List<Almacen> GetAll()
        {
            List<Almacen> lista = new();
            using (var con = db.GetConnection())
            {
                con.Open();
                string sql = "SELECT * FROM Almacen";
                MySqlCommand cmd =
                new MySqlCommand(sql, con);
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new Almacen
                    {
                        IdAlmacen =
                    reader.GetInt32("IdAlmacen"),
                        Nombre =
                    reader.GetString("Nombre")
                    });
                }
            }
            return lista;
        }
    }
}
