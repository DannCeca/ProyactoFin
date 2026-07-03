using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyactoFin.Models
{
    public class Credito
    {
        public int IdCredito { get; set; }
        public int IdVenta { get; set; }
        public decimal MontoFinanciado { get; set; }
        public decimal TasaInteres { get; set; }
        public int PlazoMeses { get; set; }
        public string Estado { get; set; } = "";
    }
}
