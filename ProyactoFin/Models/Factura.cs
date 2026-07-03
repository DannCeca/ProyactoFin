using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyactoFin.Models
{
    public class Factura
    {
        public int IdFactura { get; set; }
        public int IdVenta { get; set; }
        public DateTime FechaEmision { get; set; }
        public string NumeroFactura { get; set; } = "";
        public decimal Impuestos { get; set; }
        public decimal TotalConImpuestos { get; set; }
        public string EstadoFactura { get; set; } = "";

    }
}
