using ProyactoFin.Models;
using ProyactoFin.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyactoFin.Services
{
    public class CuotaService
    {
        private CuotaRepository repo;
        public CuotaService()
        {
            repo = new CuotaRepository();
        }
        public void RegistrarCuota(Cuota cuota)
        {
            repo.Insertar(cuota);
        }
        public List<CuotaVista> ListarPorCredito(int idCredito)
        {
            return repo.ListarPorCredito(idCredito);
        }
        public void MarcarComoPagada(int idCuota)
        {
            repo.MarcarComoPagada(idCuota);
        }
        public bool ExistenPendientes(int idCredito)
        {
            return repo.ExistenPendientes(idCredito);
        }
    }
}
