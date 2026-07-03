using iText.Signatures.Validation.Lotl;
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
    public partial class FrmCreditos : Form
    {
        CreditoService service = new CreditoService();
        CuotaService cuotaService = new CuotaService();
        public FrmCreditos()
        {
            InitializeComponent();
            CargarCreditos();
        }
        private void CargarCreditos()
        {
            dgvCreditos.DataSource = null;
            dgvCreditos.DataSource = service.ListarCreditos();

            CargarCuotas();
        }
        private void CargarCuotas()
        {
            if (dgvCreditos.CurrentRow == null)
                return;
            int idCredito = Convert.ToInt32(
                dgvCreditos.CurrentRow.Cells["IdCredito"].Value);
            dgvCuotas.DataSource = null;
            dgvCuotas.DataSource =
                service.ListarCuotas(idCredito);
        }

        private void dgvCreditos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                CargarCuotas();
        }

        private void btnPagarCuota_Click(object sender, EventArgs e)
        {
            if (dgvCuotas.CurrentRow == null)
            {
                MessageBox.Show("Seleccione una cuota.");
                return;
            }

            int idCuota = Convert.ToInt32(
                dgvCuotas.CurrentRow.Cells["IdCuota"].Value);

            int idCredito = Convert.ToInt32(
                dgvCreditos.CurrentRow.Cells["IdCredito"].Value);

            // Marcar la cuota
            cuotaService.MarcarComoPagada(idCuota);

            // Si ya no quedan cuotas pendientes
            if (!cuotaService.ExistenPendientes(idCredito))
            {
                service.MarcarComoPagado(idCredito);
                MessageBox.Show(
                    "Todas las cuotas fueron pagadas.\nEl crédito ahora está PAGADO.");
            }
            CargarCreditos();
            MessageBox.Show("Cuota pagada correctamente.");
        }
    }

}
