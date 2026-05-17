using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CapaEntidades;
using CapaNegocio;

namespace CapaPresentacion
{
    public partial class FrmConsultaMovimientos : Form
    {
        DetalleMovimientosBL detBL = new DetalleMovimientosBL();
        private int idDetalleSeleccionado = 0;
        public FrmConsultaMovimientos()
        {
            InitializeComponent();
        }

        private void FrmConsultaMovimientos_Load(object sender, EventArgs e)
        {
            dgvDetalle.DataSource = detBL.ListarDetMov();
            dgvDetalle.Columns["id_detalle"].Visible = false;
            dgvDetalle.Columns["id_movimiento"].Visible = false;
            dgvDetalle.Columns["id_producto"].Visible = false;
        }

        private void dgvDetalle_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                idDetalleSeleccionado = Convert.ToInt32(
                    dgvDetalle.Rows[e.RowIndex].Cells["id_detalle"].Value
                );
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (idDetalleSeleccionado <= 0)
            {
                MessageBox.Show("Seleccione un registro antes de generar el reporte.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (FrmReportDetVent reporte = new FrmReportDetVent(idDetalleSeleccionado))
            {
                reporte.ShowDialog(this);
            }
        }

        private void tbTipoM_TextChanged(object sender, EventArgs e)
        {
            FiltrarDatos();
        }

        private void tbProducto_TextChanged(object sender, EventArgs e)
        {
            FiltrarDatos();
        }

        private void FiltrarDatos()
        {
            string filtroTipo = tbTipoM.Text.ToLower();
            string filtroProducto = tbProducto.Text.ToLower();

            var lista = detBL.ListarDetMov();

            var filtrado = lista.Where(m =>
                (string.IsNullOrEmpty(filtroTipo) || m.tipo_movimiento.ToLower().Contains(filtroTipo)) &&
                (string.IsNullOrEmpty(filtroProducto) || m.producto.ToLower().Contains(filtroProducto))
            ).ToList();

            dgvDetalle.DataSource = filtrado;
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            dgvDetalle.DataSource = detBL.ListarDetMov();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
