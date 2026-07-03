using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyactoFin.Models
{
    public class CreditoVista
    {
        public int IdCredito { get; set; }
        public int IdVenta { get; set; }
        public string Cliente { get; set; } = "";
        public decimal Monto { get; set; }
        public decimal Tasa { get; set; }
        public int Plazo { get; set; }
        public string Estado { get; set; } = "";
    }
}
