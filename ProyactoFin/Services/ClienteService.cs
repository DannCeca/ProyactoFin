using ProyactoFin.Models;
using ProyactoFin.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyactoFin.Services
{
    public class ClienteService
    {
        ClienteRepository repo;

        public ClienteService()
        {
            repo = new ClienteRepository();
        }
        public List<Cliente> Listar()
        {
            return repo.GetAll();
        }
        public void Guardar(Cliente cliente)
        {
            repo.Insertar(cliente);
        }
        public void Eliminar(int id)
        {
            repo.Eliminar(id);
        }
    }
}
