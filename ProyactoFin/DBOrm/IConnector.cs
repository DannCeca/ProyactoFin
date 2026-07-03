using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyactoFin.DBOrm
{
    public interface IConnector
    {
        MysqlConnector GetConnection();
    }
}
