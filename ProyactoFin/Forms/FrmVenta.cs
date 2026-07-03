using System;
using System.Windows.Forms;
using ProyactoFin.Services;
using ProyactoFin.Models;
using ProyactoFin.Reports;


namespace ProyactoFin.Forms
{
    public partial class FrmVenta : Form
    {
        VentaService service;
        CatalogoService catalogo;
        // Guarda la venta realizada
        private int ventaActual = 0;
        private List<Vehiculo> carrito = new List<Vehiculo>();
        private decimal totalVenta = 0;
        public FrmVenta()
        {
            InitializeComponent();
            grpCredito.Visible = false;
            service = new VentaService();
            catalogo = new CatalogoService();
            CargarCombos();
            cmbPago.Items.Add("Contado");
            cmbPago.Items.Add("Credito");
        }
        private void CargarCombos()
        {
            // CLIENTE
            cmbCliente.DataSource =
            catalogo.ListarClientes();
            cmbCliente.DisplayMember =
            "Nombre";
            cmbCliente.ValueMember =
            "IdCliente";
            // VEHICULO
            cmbVehiculo.DataSource =
            catalogo.ListarVehiculos();
            cmbVehiculo.DisplayMember =
            "Descripcion";
            cmbVehiculo.ValueMember =
            "IdVehiculo";
            // SUCURSAL
            cmbSucursal.DataSource =
            catalogo.ListarSucursales();
            cmbSucursal.DisplayMember =
            "Nombre";
            cmbSucursal.ValueMember =
            "IdSucursal";
            // EMPLEADO
            cmbEmpleado.DataSource =
            catalogo.ListarEmpleados();
            cmbEmpleado.DisplayMember =
            "Nombre";
            cmbEmpleado.ValueMember =
            "IdEmpleado";
        }
        private void btnVender_Click(object sender, EventArgs e)
        {
            if (carrito.Count == 0)
            {
                MessageBox.Show("Debe agregar al menos un vehículo.");
                return;
            }
            Venta venta = new Venta();
            venta.IdCliente = Convert.ToInt32(cmbCliente.SelectedValue);
            venta.IdEmpleado = Convert.ToInt32(cmbEmpleado.SelectedValue);
            venta.IdSucursal = Convert.ToInt32(cmbSucursal.SelectedValue);
            venta.EstadoVenta = "Confirmada";
            venta.MontoTotal = totalVenta; // Ya no usamos txtPrecio
            venta.MetodoPago = cmbPago.Text;
            ventaActual =
                service.RegistrarVenta(
                    venta,
                    carrito
                    );
            if (cmbPago.Text == "Credito")
            {
                Credito credito = new Credito();
                credito.IdVenta = ventaActual;
                credito.MontoFinanciado = totalVenta;
                credito.TasaInteres = Convert.ToDecimal(txtTasa.Text);
                credito.PlazoMeses = (int)nudPlazo.Value;
                credito.Estado = "Activo";
                CreditoService creditoService = new CreditoService();
                int idCredito =
                    creditoService.RegistrarCredito(credito);
                CuotaService cuotaService = new CuotaService();
                decimal interes =
                    credito.MontoFinanciado *
                    (credito.TasaInteres / 100);
                decimal total =
                    credito.MontoFinanciado + interes;
                decimal montoCuota =
                    total / credito.PlazoMeses;
                for (int i = 1; i <= credito.PlazoMeses; i++)
                {
                    Cuota cuota = new Cuota();
                    cuota.IdCredito = idCredito;
                    cuota.NumeroCuota = i;
                    cuota.Monto = Math.Round(montoCuota, 2);
                    cuota.FechaVencimiento = DateTime.Today.AddMonths(i);
                    cuota.Estado = "Pendiente";
                    cuotaService.RegistrarCuota(cuota);
                }
            }

            MessageBox.Show("Venta registrada correctamente.\nID: " + ventaActual);
            // Limpiar carrito
            carrito.Clear();

            // Limpiar la tabla
            dgvDetalle.Rows.Clear();

            // Reiniciar total
            totalVenta = 0;
            lblTotal.Text = "Total: Bs. 0.00";

            // Recargar los ComboBox
            CargarCombos();

        }
        private void btnFactura_Click(object sender, EventArgs e)
        {
            if (ventaActual == 0)
            {
                MessageBox.Show(
                "Primero registre una venta");
                return;
            }
            Factura factura =
            new Factura();
            // YA NO ES 1 FIJ
            factura.IdVenta =
            ventaActual;
            factura.NumeroFactura =
            "FAC-"
            + ventaActual;
            factura.Impuestos = 0;
            factura.TotalConImpuestos =
            totalVenta;
            factura.EstadoFactura =
            "Emitida";
            FacturaService facturaService =
            new FacturaService();

            // Guarda la factura
            if (facturaService.ExisteFactura(ventaActual))
            {
                MessageBox.Show(
                    "Esta venta ya tiene una factura.",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }
            facturaService.CrearFactura(factura);

            // Obtiene la información para el PDF
            FacturaReporte reporte =
            facturaService.ObtenerReporte(ventaActual);

            // Genera el PDF
            PdfReportGenerator pdf =
            new PdfReportGenerator();

            pdf.Generate(
                Environment.GetFolderPath(Environment.SpecialFolder.Desktop)
                + @"\Factura.pdf",
                reporte
            );
            MessageBox.Show("Factura creada correctamente");
        }

        private void dgvDetalle_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnAgregarVehiculo_Click(object sender, EventArgs e)
        {
            Vehiculo vehiculo = (Vehiculo)cmbVehiculo.SelectedItem;

            // Verificar si ya está agregado
            if (carrito.Any(v => v.IdVehiculo == vehiculo.IdVehiculo))
            {
                MessageBox.Show(
                    "Este vehículo ya fue agregado.",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            carrito.Add(vehiculo);

            dgvDetalle.Rows.Add(
                vehiculo.ModeloNombre,
                vehiculo.VIN,
                vehiculo.PrecioBase
            );

            totalVenta += vehiculo.PrecioBase;

            lblTotal.Text =
                "Total: Bs. " +
                totalVenta.ToString("N2");
        }

        private void cmbPago_SelectedIndexChanged(object sender, EventArgs e)
        {
            grpCredito.Visible = (cmbPago.Text == "Credito");
        }
    }
}