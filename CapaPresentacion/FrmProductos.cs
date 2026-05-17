using CapaEntidades;
using CapaNegocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CapaPresentacion
{
    public partial class FrmProductos : Form
    {
        private ProductosBL productosBL = new ProductosBL();
        private int idProductoSeleccionado = 0;

        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(tbNombreP.Text))
            {
                MessageBox.Show("El Nombre del Producto es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tbNombreP.Focus();
                return false;
            }

            if (nudPrecio.Value <= 0m)
            {
                MessageBox.Show("El Precio del Producto debe ser mayor que 0.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nudPrecio.Focus();
                return false;
            }

            if (nudStock.Value <= 0m)
            {
                MessageBox.Show("El Stock del Producto debe ser mayor que 0.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nudStock.Focus();
                return false;
            }

            return true;
        }
        public FrmProductos(int idUsuario)
        {
            InitializeComponent();
            UsuarioSesion.IdUsuario = idUsuario;
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (ValidarCampos())
            {
                ProductosBL productosBL = new ProductosBL();

                Productos producto = new Productos
                {
                    nombre = tbNombreP.Text,
                    precio = Convert.ToDouble(nudPrecio.Text),
                    stock = Convert.ToInt32(nudStock.Value),
                    id_categoria = Convert.ToInt32(cbCategoria.SelectedValue),
                    id_proveedor = Convert.ToInt32(cbProveedor.SelectedValue),
                    estado = 1
                };

                producto.creado_por = UsuarioSesion.IdUsuario;
                productosBL.InsertarProd(producto);

                dgvProductos.DataSource = productosBL.ListarProd();

                MessageBox.Show("Producto guardado correctamente.", "Éxito",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void Limpiar()
        {
            tbNombreP.Text = "";
            nudPrecio.Text = "0,00";
            nudStock.Text = "0";
            cbCategoria.Text = "";
            cbProveedor.Text = "";
            idProductoSeleccionado = 0;
            btnAgregar.Text = "Agregar";
            tbBuscar.Text = "";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void FrmProductos_Load(object sender, EventArgs e)
        {
             
            try
            {
                dgvProductos.DataSource = productosBL.ListarProd();

                dgvProductos.Columns["id_producto"].Visible = false;
                dgvProductos.Columns["id_proveedor"].Visible = false;
                dgvProductos.Columns["id_categoria"].Visible = false;
                dgvProductos.Columns["creado_por"].Visible = false;
                dgvProductos.Columns["estado"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

            CargarCategorias();
            CargarProveedores();
            CentrarElementos();
        }

        private void CargarCategorias()
        {
            CategoriasBL catbl = new CategoriasBL();
            cbCategoria.DataSource = catbl.ListarCat();
            cbCategoria.DisplayMember = "nombre";
            cbCategoria.ValueMember = "id_categoria";
        }

        private void CargarProveedores()
        {
            ProveedoresBL probl = new ProveedoresBL();
            cbProveedor.DataSource = probl.ListarProv();
            cbProveedor.DisplayMember = "nombre";
            cbProveedor.ValueMember = "id_proveedor";
        }

        private void CentrarElementos()
        {
            groupBox1.Left = (this.ClientSize.Width - groupBox1.Width) / 2;
            groupBox1.Top = (this.ClientSize.Height - groupBox1.Height) / 2;
        }

        private void monthCalendar1_DateChanged(object sender, DateRangeEventArgs e)
        {

        }

        private void btnEliminar_Click_1(object sender, EventArgs e)
        {

            if (dgvProductos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un producto para eliminar.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var respuesta = MessageBox.Show("¿Desea eliminar el producto seleccionado?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (respuesta != DialogResult.Yes) return;

            try
            {
                var fila = dgvProductos.SelectedRows[0];
                var celdaId = fila.Cells["id_producto"]?.Value;

                if (celdaId == null || !int.TryParse(celdaId.ToString(), out int idProducto))
                {
                    MessageBox.Show("No se pudo obtener el Id del producto seleccionado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                Productos producto = new Productos { id_producto = idProducto };
                productosBL.EliminarProd(producto);

                
                dgvProductos.DataSource = productosBL.ListarProd();
                if (dgvProductos.Columns["id_producto"] != null)
                {
                    dgvProductos.Columns["id_producto"].Visible = false;
                    dgvProductos.Columns["id_proveedor"].Visible = false;
                    dgvProductos.Columns["id_categoria"].Visible = false;
                    dgvProductos.Columns["creado_por"].Visible = false;
                    dgvProductos.Columns["estado"].Visible = false;
                }

                MessageBox.Show("Producto eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Limpiar();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al eliminar", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void dgvProductos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvProductos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvProductos.Rows[e.RowIndex];

                var val = fila.Cells["id_producto"]?.Value;
                idProductoSeleccionado = val != null ? Convert.ToInt32(val) : 0;

                tbNombreP.Text = fila.Cells["nombre"]?.Value?.ToString() ?? "";
                nudPrecio.Text = fila.Cells["precio"]?.Value?.ToString() ?? "0,00";
                if (fila.Cells["stock"]?.Value != null) nudStock.Value = Convert.ToDecimal(fila.Cells["stock"].Value);

                if (fila.Cells["id_categoria"]?.Value != null) cbCategoria.SelectedValue = Convert.ToInt32(fila.Cells["id_categoria"].Value);
                if (fila.Cells["id_proveedor"]?.Value != null) cbProveedor.SelectedValue = Convert.ToInt32(fila.Cells["id_proveedor"].Value);

                btnAgregar.Text = "Actualizar";
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos()) return;

            Productos producto = new Productos
            {
                id_producto = idProductoSeleccionado,
                nombre = tbNombreP.Text,
                precio = Convert.ToDouble(nudPrecio.Text),
                stock = Convert.ToInt32(nudStock.Value),
                id_categoria = Convert.ToInt32(cbCategoria.SelectedValue),
                id_proveedor = Convert.ToInt32(cbProveedor.SelectedValue),
                estado = 1,
                creado_por = UsuarioSesion.IdUsuario
            };

            productosBL.InsertarProd(producto);

            dgvProductos.DataSource = productosBL.ListarProd();
            if (idProductoSeleccionado > 0)
                MessageBox.Show("Producto actualizado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show("Producto guardado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

            idProductoSeleccionado = 0;
            btnAgregar.Text = "Agregar";
            Limpiar();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void tbBuscar_TextChanged(object sender, EventArgs e)
        {
            string filtro = tbBuscar.Text.ToLower();

            var filtrado = productosBL.ListarProd()
                .Where(p => p.nombre.ToLower().Contains(filtro))
                .ToList();

            dgvProductos.DataSource = filtrado;
        }
    }
}