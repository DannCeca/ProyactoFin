using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyactoFin.Models
{
    public class Modelo
    {
        public int IdModelo { get; set; }
        public int IdMarca { get; set; }
        public string Nombre { get; set; } = "";
        public override string ToString()
        {
            return Nombre;
        }

    }
}
