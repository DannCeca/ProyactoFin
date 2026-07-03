using MySqlConnector;
using ProyactoFin.DBOrm;
using ProyactoFin.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyactoFin.Repositories
{
    public class ClienteRepository
    {
        private MysqlConnector db;
        public ClienteRepository()
        {
            db = new MysqlConnector();
        }
        public List<Cliente> GetAll()
        {
            List<Cliente> lista = new();
            using (var con = db.GetConnection())
            {
                con.Open();
                string sql = "SELECT * FROM Cliente";
                MySqlCommand cmd =
                new MySqlCommand(sql, con);
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new Cliente
                    {
                        IdCliente = reader.GetInt32("IdCliente"),
                        Nombre = reader.GetString("Nombre"),
                        Apellido = reader.GetString("Apellido"),
                        DocumentoIdentidad =
                        reader.GetString("DocumentoIdentidad"),
                        Correo =
                        reader.GetString("Correo"),
                        Telefono =
                        reader.GetString("Telefono"),
                        Direccion =
                        reader.GetString("Direccion")
                    });
                }
            }
            return lista;
        }
        public void Insertar(Cliente cliente)
        {
            using (var con = db.GetConnection())
            {
                con.Open();
                string sql = @"
                    INSERT INTO Cliente
                    (Nombre,Apellido,DocumentoIdentidad,Correo,Telefono,Direccion)
                    VALUES
                    (@Nombre,@Apellido,@Documento,@Correo,@Telefono,@Direccion)
                    ";
                MySqlCommand cmd =
                new MySqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@Nombre",
                cliente.Nombre);
                cmd.Parameters.AddWithValue("@Apellido",
                cliente.Apellido);
                cmd.Parameters.AddWithValue("@Documento",
                cliente.DocumentoIdentidad);
                cmd.Parameters.AddWithValue("@Correo",
                cliente.Correo);
                cmd.Parameters.AddWithValue("@Telefono",
                cliente.Telefono);
                cmd.Parameters.AddWithValue("@Direccion",
                cliente.Direccion);
                cmd.ExecuteNonQuery();
            }
        }
        public void Eliminar(int id)
        {
            using (var con = db.GetConnection())
            {
                con.Open();
                string sql =
                "DELETE FROM Cliente WHERE IdCliente=@id";
                MySqlCommand cmd =
                new MySqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
