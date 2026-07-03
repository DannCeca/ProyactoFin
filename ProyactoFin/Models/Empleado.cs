using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyactoFin.Models
{
    public class Empleado
    {
        public int IdEmpleado { get; set; }
        public int IdSucursal { get; set; }
        public string Nombre { get; set; } = "";
        public string Cargo { get; set; } = "";
        public override string ToString()
        {
            return Nombre;
        }
    }
}
