using ProyactoFin.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ProyactoFin.Forms;
using ProyactoFin.Models;

namespace ProyactoFin.Forms
{
    public partial class FrmCliente : Form
    {
        ClienteService service;
        int idSeleccionado = 0;
        public FrmCliente()
        {
            InitializeComponent();
            service = new ClienteService();
            CargarClientes();
        }
        private void btnMostrar_Click(object sender, EventArgs e)
        {
            dgvClientes.DataSource = service.Listar();
        }
        private void CargarClientes()
        {
            dgvClientes.DataSource =
            service.Listar();


        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            Cliente c = new Cliente();

            c.Nombre = txtNombre.Text;
            c.Apellido = txtApellido.Text;
            c.DocumentoIdentidad = txtDocumento.Text;
            c.Correo = txtCorreo.Text;
            c.Telefono = txtTelefono.Text;
            c.Direccion = txtDireccion.Text;
            service.Guardar(c);
            MessageBox.Show("Cliente guardado");
            CargarClientes();
        }

        private void dgvClientes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                idSeleccionado =
                Convert.ToInt32(
                dgvClientes.Rows[e.RowIndex]
                .Cells["IdCliente"].Value);
                txtNombre.Text =
                dgvClientes.Rows[e.RowIndex]
                .Cells["Nombre"].Value.ToString();

                txtApellido.Text =
                dgvClientes.Rows[e.RowIndex]
                .Cells["Apellido"].Value.ToString();

                txtDocumento.Text =
                dgvClientes.Rows[e.RowIndex]
                .Cells["DocumentoIdentidad"].Value.ToString();

                txtCorreo.Text =
                dgvClientes.Rows[e.RowIndex]
                .Cells["Correo"].Value.ToString();

                txtTelefono.Text =
                dgvClientes.Rows[e.RowIndex]
                .Cells["Telefono"].Value.ToString();

                txtDireccion.Text =
                dgvClientes.Rows[e.RowIndex]
                .Cells["Direccion"].Value.ToString();
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            MessageBox.Show(idSeleccionado.ToString());

            service.Eliminar(idSeleccionado);
            MessageBox.Show("Eliminado");
            CargarClientes();
        }

        private void FrmCliente_Load(object sender, EventArgs e)
        {

        }
    }
}
