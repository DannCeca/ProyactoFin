using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyactoFin.Models
{
    public class DetalleHistorialVenta
    {
        public string Marca { get; set; } = "";
        public string Modelo { get; set; } = "";
        public string VIN { get; set; } = "";
        public decimal Precio { get; set; }
    }
}
