using ProyactoFin.DBOrm;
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
    public partial class FrmPrincipal : Form
    {
        public FrmPrincipal()
        {
            InitializeComponent();
        }
        private void AbrirFormulario(Form formulario)
        {
            foreach (Form frm in this.MdiChildren)
            {
                if (frm.GetType() == formulario.GetType())
                {
                    frm.Activate();
                    return;
                }
            }
            formulario.MdiParent = this;
            formulario.Show();
        }
        private void clientesToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmCliente());
        }

        private void vehículosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmVehiculo());
        }

        private void ventasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmVenta());
        }

        private void mantenimientoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmMantenimiento());
        }

        private void reportesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmReporte());
        }

        private void FrmPrincipal_Load(object sender, EventArgs e)
        {

        }

        private void historialDeVentasToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            FrmHistorialVentas frm = new FrmHistorialVentas();
            frm.ShowDialog();
        }

        private void creditosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmCreditos frm = new FrmCreditos();
            frm.ShowDialog();
        }
    }
}
