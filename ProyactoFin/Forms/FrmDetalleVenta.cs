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
    public partial class FrmDetalleVenta : Form
    {
        VentaService service = new VentaService();
        public FrmDetalleVenta(int idVenta)
        {
            InitializeComponent();
            dgvDetalle.AutoGenerateColumns = true;
            dgvDetalle.DataSource =
            service.ObtenerDetalleVenta(idVenta);
        }
    }
}
