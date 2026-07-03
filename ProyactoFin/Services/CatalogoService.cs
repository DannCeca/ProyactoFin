using ProyactoFin.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProyactoFin.Repositories;

namespace ProyactoFin.Services
{
    public class CatalogoService
    {
        ModeloRepository modeloRepo;
        AlmacenRepository almacenRepo;
        ClienteRepository clienteRepo;
        VehiculoRepository vehiculoRepo;
        SucursalRepository sucursalRepo;
        EmpleadoRepository empleadoRepo;
        public CatalogoService()
        {
            modeloRepo = new ModeloRepository();
            almacenRepo = new AlmacenRepository();
            clienteRepo = new ClienteRepository();
            vehiculoRepo = new VehiculoRepository();
            sucursalRepo = new SucursalRepository();
            empleadoRepo = new EmpleadoRepository();
        }
        public List<Modelo> ListarModelos()
        {
            return modeloRepo.GetAll();
        }
        public List<Almacen> ListarAlmacenes()
        {
            return almacenRepo.GetAll();
        }

        public List<Cliente> ListarClientes()
        {
            return clienteRepo.GetAll();

        }
        public List<Vehiculo> ListarVehiculos()
        {
            return vehiculoRepo.GetAll();
        }
        public List<Sucursal> ListarSucursales()
        {
            return sucursalRepo.GetAll();
        }
        public List<Empleado> ListarEmpleados()
        {
            return empleadoRepo.GetAll();
        }
    }
}
