using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CapaEntidades;
using CapaNegocio;

namespace CapaPresentacion
{
    public partial class FrmMovimientos : Form
    {
        private MovimientosBL movimientosBL = new MovimientosBL();
        private int idMovimientoSeleccionado = 0;
        public FrmMovimientos(int idUsuario)
        {
            InitializeComponent();
            UsuarioSesion.IdUsuario = idUsuario;
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FrmMovimientos_Load(object sender, EventArgs e)
        {
            dgvMovimiento.CellClick += dgvMovimiento_CellClick;

            tbFechaM.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");


            lbProvCli.Visible = false;
            cbProvCli.Visible = false;

            cbTipoM.SelectedIndex = -1;

            dgvMovimiento.DataSource = movimientosBL.ListarMov();
            dgvMovimiento.Columns["id_movimiento"].Visible = false;
            dgvMovimiento.Columns["id_proveedor"].Visible = false;
            dgvMovimiento.Columns["id_cliente"].Visible = false;
            dgvMovimiento.Columns["id_usuario"].Visible = false;

            CargarDetalleMovimientodgv();

            CargarProductos();
        }
        private void btnGuardar_Click(object sender, EventArgs e)
        {
           
        }

        private void CargarDetalleMovimientodgv()
        {
            dgvDetalleMov.Columns.Clear();

            dgvDetalleMov.Columns.Add("id_producto", "ID Producto");
            dgvDetalleMov.Columns.Add("producto", "Producto");
            dgvDetalleMov.Columns.Add("cantidad", "Cantidad");

            // ocultar ID
            dgvDetalleMov.Columns["id_producto"].Visible = false;
        }

        private void CargarProveedor()
        {
            ProveedoresBL provbl = new ProveedoresBL();
            cbProvCli.DataSource = provbl.ListarProv();
            cbProvCli.DisplayMember = "nombre";
            cbProvCli.ValueMember = "id_proveedor";
        }

        private void CargarProductos()
        {
            ProductosBL prodbl = new ProductosBL();
            cbProductoM.DataSource = prodbl.ListarProd();
            cbProductoM.DisplayMember = "nombre";
            cbProductoM.ValueMember = "id_producto";
        }

        private void CargarClientes()
        {
            ClientesBL clibl = new ClientesBL();
            cbProvCli.DataSource = clibl.ListarCli();
            cbProvCli.DisplayMember = "nombre";
            cbProvCli.ValueMember = "id_cliente";
        }

        private void cbTipoM_SelectedIndexChanged(object sender, EventArgs e)
        {
            string tipo = cbTipoM.Text;

            if (tipo == "Entrada")
            {
                lbProvCli.Visible = true;
                lbProvCli.Text = "Proveedor:";
                cbProvCli.Visible = true;
                CargarProveedor();
            }
            else if (tipo == "Salida")
            {
                lbProvCli.Visible = true;
                lbProvCli.Text = "Cliente:";
                cbProvCli.Visible = true;
                CargarClientes();
            }

            cbProvCli.SelectedIndex = -1; // limpiar selección
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            try
            {
                if (cbTipoM.SelectedIndex == -1)
                {
                    MessageBox.Show("Debe seleccionar el tipo de movimiento");
                    return;
                }

                if (cbProvCli.SelectedIndex == -1)
                {
                    MessageBox.Show("Debe seleccionar un valor");
                    return;
                }

                int? idProveedor = null;
                int? idCliente = null;

                if (cbTipoM.Text == "Entrada")
                {
                    idProveedor = Convert.ToInt32(cbProvCli.SelectedValue);
                }
                else if (cbTipoM.Text == "Salida")
                {
                    idCliente = Convert.ToInt32(cbProvCli.SelectedValue);
                }

                DateTime fecha;
                if (!DateTime.TryParse(tbFechaM.Text, out fecha))
                {
                    fecha = DateTime.Now;
                }

                Movimientos mov = new Movimientos()
                {
                    tipo_movimiento = cbTipoM.Text,
                    fecha = fecha,
                    id_usuario = UsuarioSesion.IdUsuario,
                    id_proveedor = idProveedor,
                    id_cliente = idCliente
                };

                movimientosBL.InsertarMov(mov);

                MessageBox.Show("Movimiento guardado correctamente");

                // Recargar grid
                dgvMovimiento.DataSource = movimientosBL.ListarMov();

                // Limpiar campos
                cbTipoM.SelectedIndex = -1;
                cbProvCli.SelectedIndex = -1;
                lbProvCli.Visible = false;
                cbProvCli.Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void dgvMovimiento_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvMovimiento.Rows[e.RowIndex];

            // ID del movimiento
            var idObj = row.Cells["id_movimiento"]?.Value;

            if (idObj != null && idObj != DBNull.Value && int.TryParse(idObj.ToString(), out int id))
            {
                idMovimientoSeleccionado = id;
                tbNumeroM.Text = id.ToString(); // <-- IMPORTANTE
            }
            else
            {
                idMovimientoSeleccionado = 0;
                tbNumeroM.Text = "";
            }

        }

        private void dgvMovimiento_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            cbProductoM.SelectedIndex = -1;
            cbProvCli.SelectedIndex = -1;
            cbTipoM.SelectedIndex = -1;
            tbNumeroM.Text = "";
            nudCantidadM.Value = 0;
        }

        private void dgvMovimiento_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            if (idMovimientoSeleccionado == 0)
            {
                MessageBox.Show("Debe seleccionar un movimiento");
                return;
            }

            if (cbProductoM.SelectedIndex == -1)
            {
                MessageBox.Show("Debe seleccionar un producto");
                return;
            }

            if (nudCantidadM.Value <= 0)
            {
                MessageBox.Show("Cantidad inválida");
                return;
            }

            int idProducto = Convert.ToInt32(cbProductoM.SelectedValue);
            string nombreProducto = cbProductoM.Text;
            int cantidad = Convert.ToInt32(nudCantidadM.Value);

            dgvDetalleMov.Rows.Add(idProducto, nombreProducto, cantidad);

            // limpiar
            cbProductoM.SelectedIndex = -1;
            nudCantidadM.Value = 0;
        }

        private void btnStoreDM_Click(object sender, EventArgs e)
        {
            if (idMovimientoSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un movimiento");
                return;
            }

            if (dgvDetalleMov.Rows.Count == 0)
            {
                MessageBox.Show("No hay datos para guardar");
                return;
            }

            try
            {
                DetalleMovimientosBL detBL = new DetalleMovimientosBL();

                foreach (DataGridViewRow row in dgvDetalleMov.Rows)
                {
                    if (row.IsNewRow) continue;

                    DetalleMovimientos det = new DetalleMovimientos()
                    {
                        id_movimiento = idMovimientoSeleccionado,
                        id_producto = Convert.ToInt32(row.Cells["id_producto"].Value),
                        cantidad = Convert.ToInt32(row.Cells["cantidad"].Value)
                    };

                    detBL.InsertarDetMov(det);
                }

                MessageBox.Show("Detalle guardado correctamente");

                dgvDetalleMov.Rows.Clear(); // limpiar después de guardar
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnCancelarDM_Click(object sender, EventArgs e)
        {
            if (dgvDetalleMov.CurrentRow != null && !dgvDetalleMov.CurrentRow.IsNewRow)
            {
                var confirm = MessageBox.Show(
                    "¿Desea eliminar este registro?",
                    "Confirmar",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (confirm == DialogResult.Yes)
                {
                    dgvDetalleMov.Rows.Remove(dgvDetalleMov.CurrentRow);
                }
            }
            else
            {
                MessageBox.Show("Seleccione una fila para eliminar");
            }
        }
    }
}
