using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ProyactoFin.Models;
using ProyactoFin.Services;

namespace ProyactoFin.Forms
{
    public partial class FrmVehiculo : Form
    {
        CatalogoService catalogo;
        VehiculoService service;
        int idSeleccionado = 0;
        public FrmVehiculo()
        {

            InitializeComponent();
            service = new VehiculoService();
            catalogo = new CatalogoService();
            CargarVehiculos();
            CargarCombos();
            cmbEstado.Items.Add("Disponible");
            cmbEstado.Items.Add("Vendido");
            cmbEstado.Items.Add("Taller");
        }
        private void CargarVehiculos()
        {
            dgvVehiculos.DataSource =
            service.Listar();
        }
        private void FrmVehiculo_Load(object sender, EventArgs e)
        {

        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            Vehiculo v = new Vehiculo();
            v.IdModelo =
            Convert.ToInt32(cmbModelo.SelectedValue);
            v.IdAlmacen =
            Convert.ToInt32(cmbAlmacen.SelectedValue);
            v.VIN =
            txtVIN.Text;
            v.Placa =
            txtPlaca.Text;
            v.Color =
            txtColor.Text;
            v.Estado =
            cmbEstado.Text;
            v.PrecioBase =
            Convert.ToDecimal(txtPrecio.Text);
            service.Guardar(v);
            MessageBox.Show("Vehículo registrado");
            CargarVehiculos();
        }
        private void CargarCombos()
        {
            cmbModelo.DataSource =
            catalogo.ListarModelos();
            cmbModelo.DisplayMember = "Nombre";
            cmbModelo.ValueMember = "IdModelo";
            cmbAlmacen.DataSource =
            catalogo.ListarAlmacenes();
            cmbAlmacen.DisplayMember = "Nombre";
            cmbAlmacen.ValueMember = "IdAlmacen";
        }
    }
}
