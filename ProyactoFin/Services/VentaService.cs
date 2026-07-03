using ProyactoFin.Models;
using ProyactoFin.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyactoFin.Services
{
    public class VentaService
    {
        VentaRepository repo;
        VehiculoRepository vehiculoRepo;
        public VentaService()
        {
            repo = new VentaRepository();
            vehiculoRepo = new VehiculoRepository();
        }
        public int RegistrarVenta(
            Venta venta,
            List<Vehiculo> carrito
        )
        {
            // Guarda la venta y obtiene el Id generado
            int idVenta = repo.Insertar(venta);

            // Guarda un detalle por cada vehículo
            foreach (Vehiculo vehiculo in carrito)
            {
                DetalleVenta detalle = new DetalleVenta();

                detalle.IdVenta = idVenta;
                detalle.IdVehiculo = vehiculo.IdVehiculo;
                detalle.PrecioVenta = vehiculo.PrecioBase;
                detalle.Descuento = 0;

                repo.InsertarDetalle(detalle);

                // Cambia el estado del vehículo
                vehiculoRepo.CambiarEstado(
                    vehiculo.IdVehiculo,
                    "Vendido"
                );
            }
            return idVenta;
        }
        public List<HistorialVenta> ListarVentas()
        {
            return repo.ListarVentas();
        }
        public List<DetalleHistorialVenta> ObtenerDetalleVenta(int idVenta)
        {
            return repo.ObtenerDetalleVenta(idVenta);
        }
    }
}
