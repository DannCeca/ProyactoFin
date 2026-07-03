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
    public class EmpleadoRepository
    {
        MysqlConnector db;
        public EmpleadoRepository()
        {
            db = new MysqlConnector();
        }
        public List<Empleado> GetAll()
        {
            List<Empleado> lista = new();
            using (var con = db.GetConnection())
            {
                con.Open();
                string sql =
                "SELECT * FROM Empleado";
                MySqlCommand cmd =
                new MySqlCommand(sql, con);
                var reader =
                cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new Empleado
                    {
                        IdEmpleado =
                    reader.GetInt32("IdEmpleado"),
                        IdSucursal =
                    reader.GetInt32("IdSucursal"),
                        Nombre =
                    reader.GetString("Nombre"),
                        Cargo =
                    reader.GetString("Cargo")
                    });
                }
            }
            return lista;
        }
    }
}
