using ProyactoFin.Models;
using ProyactoFin.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyactoFin.Services
{
    public class FacturaService
    {
        FacturaRepository repo;
        public FacturaService()
        {
            repo = new FacturaRepository();
        }
        public void CrearFactura(Factura factura)
        {
            repo.Insertar(factura);
        }
        public FacturaReporte ObtenerReporte(int idVenta)
        {
            return repo.ObtenerReporte(idVenta);
        }
        public bool ExisteFactura(int idVenta)
        {
            return repo.ExisteFactura(idVenta);
        }
    }

}
