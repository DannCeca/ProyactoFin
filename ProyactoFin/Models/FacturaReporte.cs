using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyactoFin.Models
{
    public class FacturaReporte
    {
        public string NumeroFactura { get; set; } = "";
        public DateTime Fecha { get; set; }
        public string Cliente { get; set; } = "";
        public string Documento { get; set; } = "";
        public List<DetalleFactura> Vehiculos { get; set; } = new();
        public decimal Total { get; set; }
    }

}
