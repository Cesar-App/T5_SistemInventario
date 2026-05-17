using CapaEntidades;
using CapaNegocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace CapaPresentacion
{
    public partial class FrmCategorias : Form
    {
        private CategoriasBL categoriasBL = new CategoriasBL();
        private int idCategoriaSeleccionado = 0;
        public FrmCategorias(int idUsuario)
        {
            InitializeComponent();
            UsuarioSesion.IdUsuario = idUsuario;
        }

        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(tbNombreC.Text))
            {
                MessageBox.Show("El Nombre de la Categoria es obligatoria.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tbNombreC.Focus();
                return false;
            }

            return true;
        }

        private void FrmCategorias_Load(object sender, EventArgs e)
        {
            dgvCategorias.DataSource = categoriasBL.ListarCat();

            CentrarElementos();
        }

        private void CentrarElementos()
        {
            gbDatos.Left = (this.ClientSize.Width - gbDatos.Width) / 2;
            gbDatos.Top = (this.ClientSize.Height - gbDatos.Height) / 2;
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Limpiar()
        {
            tbNombreC.Text = "";
            tbBuscar.Text = "";
            idCategoriaSeleccionado = 0;
            btnAgregar.Text = "Agregar";
            tbBuscar.Text = "";
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos()) return;

            Categorias categoria = new Categorias
            {
                id_categoria = idCategoriaSeleccionado,
                nombre = tbNombreC.Text,
            };

            categoriasBL.InsertarCat(categoria);

            dgvCategorias.DataSource = categoriasBL.ListarCat();
            if (idCategoriaSeleccionado > 0)
                MessageBox.Show("Categoria actualizada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show("Categoria guardada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

            idCategoriaSeleccionado = 0;
            btnAgregar.Text = "Agregar";
            Limpiar();
        }

        private void dgvCategorias_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvCategorias.Rows[e.RowIndex];

                var val = fila.Cells["id_categoria"]?.Value;
                idCategoriaSeleccionado = val != null ? Convert.ToInt32(val) : 0;

                tbNombreC.Text = fila.Cells["nombre"]?.Value?.ToString() ?? "";

                btnAgregar.Text = "Actualizar";
            }
        }

        private void tbBuscar_TextChanged(object sender, EventArgs e)
        {
            string filtro = tbBuscar.Text.ToLower();

            var filtrado = categoriasBL.ListarCat()
                .Where(p => p.nombre.ToLower().Contains(filtro))
                .ToList();

            dgvCategorias.DataSource = filtrado;
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }
    }
}
