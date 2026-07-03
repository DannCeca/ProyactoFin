using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyactoFin.Reports
{
    public interface IReportGenerator
    {
        void Generate(string path);
    }
}
