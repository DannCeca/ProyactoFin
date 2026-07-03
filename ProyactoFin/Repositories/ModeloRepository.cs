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
    public class ModeloRepository
    {
        MysqlConnector db;
        public ModeloRepository()
        {
            db = new MysqlConnector();
        }
        public List<Modelo> GetAll()
        {

            List<Modelo> lista = new();
            using (var con = db.GetConnection())
            {
                con.Open();
                string sql = "SELECT * FROM Modelo";
                MySqlCommand cmd =
                new MySqlCommand(sql, con);
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new Modelo
                    {
                        IdModelo =
                    reader.GetInt32("IdModelo"),
                        IdMarca =
                    reader.GetInt32("IdMarca"),
                        Nombre =
                    reader.GetString("Nombre")
                    });
                }
            }
            return lista;
        }
    }
}
