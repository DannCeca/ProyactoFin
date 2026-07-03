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

namespace ProyactoFin.Forms
{
    public partial class FrmHistorialVentas : Form
    {
        VentaService service = new VentaService();
        public FrmHistorialVentas()
        {
            InitializeComponent();

            dgvVentas.AutoGenerateColumns = true;

            dgvVentas.DataSource =
                service.ListarVentas();
        }

        private void dgvVentas_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            int idVenta =
            Convert.ToInt32(
            dgvVentas.CurrentRow.Cells["IdVenta"].Value);
            FrmDetalleVenta frm =
            new FrmDetalleVenta(idVenta);
            frm.ShowDialog();
        }
    }
}
