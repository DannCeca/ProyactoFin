using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyactoFin.Models
{
    public class Venta
    {
        public int IdVenta { get; set; }
        public int IdCliente { get; set; }
        public int IdEmpleado { get; set; }
        public int IdSucursal { get; set; }
        public DateTime Fecha { get; set; }
        public DateTime? FechaProgramadaEntrega { get; set; }
        public string EstadoVenta { get; set; } = "";
        public decimal MontoTotal { get; set; }
        public string MetodoPago { get; set; } = "";
    }
}
