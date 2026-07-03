using ProyactoFin.Models;
using ProyactoFin.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyactoFin.Services
{
    public class VehiculoService
    {
        VehiculoRepository repo;
        public VehiculoService()
        {
            repo = new VehiculoRepository();
        }
        public List<Vehiculo> Listar()
        {
            return repo.GetAll();
        }
        public void Guardar(Vehiculo v)
        {
            repo.Insertar(v);
        }
        public void Eliminar(int id)
        {
            repo.Eliminar(id);
        }
        public void CambiarEstado(int idVehiculo, string estado)
        {
            repo.CambiarEstado(idVehiculo, estado);
        }
    }
}
