using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyactoFin.Models
{
    public class Vehiculo
    {
        public int IdVehiculo { get; set; }
        public int IdModelo { get; set; }
        public int IdAlmacen { get; set; }
        public string Modelo { get; set; } = "";
        public string VIN { get; set; } = "";
        public string Placa { get; set; } = "";
        public string Color { get; set; } = "";
        public string Estado { get; set; } = "";
        public string ModeloNombre { get; set; } = "";
        public string MarcaNombre { get; set; } = "";
        public decimal PrecioBase { get; set; }

        public string Descripcion
        {
            get
            {
                return MarcaNombre + " - " + ModeloNombre + " (" + VIN + ")";
            }
        }
    }


}
