using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyactoFin.Models
{
    public class DetalleVenta
    {
        public int IdDetalleVenta { get; set; }
        public int IdVenta { get; set; }
        public int IdVehiculo { get; set; }
        public decimal PrecioVenta { get; set; }
        public decimal Descuento { get; set; }
    }

}
