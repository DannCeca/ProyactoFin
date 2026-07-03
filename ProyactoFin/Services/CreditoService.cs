using ProyactoFin.Models;
using ProyactoFin.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyactoFin.Services
{
    public class CreditoService
    {
        private CreditoRepository repo;
        public CreditoService()
        {
            repo = new CreditoRepository();
        }
        public int RegistrarCredito(Credito credito)
        {
            return repo.Insertar(credito);
        }
        public List<CreditoVista> ListarCreditos()
        {
            return repo.ListarCreditos();
        }
        public List<CuotaVista> ListarCuotas(int idCredito)
        {
            return repo.ListarCuotas(idCredito);
        }
        public void PagarCuota(int idCuota)
        {
            repo.PagarCuota(idCuota);
        }
        public void MarcarComoPagado(int idCredito)
        {
            repo.MarcarComoPagado(idCredito);
        }
    }
}
