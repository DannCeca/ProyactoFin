using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyactoFin.DBOrm
{
    public class MysqlConnector
    {

        private string connectionString =
        "Server=localhost;Database=MotorsDan;Username=root;";


        public MySqlConnection GetConnection()
        {

            return new MySqlConnection(connectionString);

        }


    }
}
