using System;
using System.Collections.Generic;
using System.Windows.Forms;
using CapaNegocio;
using CapaEntidades;

namespace CapaPresentacion
{
    public partial class FrmProveedores : Form
    {
        ProveedoresBL proveedoresBL = new ProveedoresBL();
        private int idSeleccionado = 0;
        private BindingSource proveedoresSource = new BindingSource();

        public FrmProveedores()
        {
            InitializeComponent();

            // Configuración de DataGridView y binding
            dgvProveedores.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProveedores.MultiSelect = false;
            dgvProveedores.AutoGenerateColumns = true;
            dgvProveedores.DataSource = proveedoresSource;
        }

        private void CargarGrid()
        {
            try
            {
                var lista = proveedoresBL.ListarProv();
                proveedoresSource.DataSource = lista;
                dgvProveedores.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar proveedores: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimpiarCampos()
        {
            idSeleccionado = 0;
            tbNombreProv.Clear();
            tbDireccionProv.Clear();
            tbTelefonoProv.Clear();
            tbCorreoProv.Clear();
            tbBuscarProv.Clear();
            dgvProveedores.ClearSelection();
        }

        private bool EsEmailGmailValido(string correo)
        {
            if (string.IsNullOrWhiteSpace(correo)) return false;
            return correo.Trim().EndsWith("@gmail.com", StringComparison.OrdinalIgnoreCase);
        }

        private void FrmProveedores_Load_1(object sender, EventArgs e)
        {
            CargarGrid();

            dgvProveedores.Columns["id_proveedor"].Visible = false;
            dgvProveedores.Columns["estado"].Visible = false;
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                string nombre = tbNombreProv.Text.Trim();
                string direccion = tbDireccionProv.Text.Trim();
                string telefono = tbTelefonoProv.Text.Trim();
                string email = tbCorreoProv.Text.Trim();

                if (string.IsNullOrEmpty(nombre))
                {
                    MessageBox.Show("El nombre del proveedor es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrEmpty(direccion))
                {
                    MessageBox.Show("La dirección del proveedor es obligatoria.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrEmpty(telefono))
                {
                    MessageBox.Show("El teléfono del proveedor es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!EsEmailGmailValido(email))
                {
                    MessageBox.Show("El email debe terminar en @gmail.com.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Proveedores proveedor = new Proveedores
                {
                    id_proveedor = 0,
                    nombre = nombre,
                    telefono = telefono,
                    email = email,
                    direccion = direccion,
                    estado = 1
                };

                proveedoresBL.InsertarProv(proveedor);
                MessageBox.Show("Proveedor agregado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarGrid();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al agregar proveedor: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            try
            {
                if (idSeleccionado == 0)
                {
                    MessageBox.Show("Seleccione un proveedor de la lista para actualizar.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                string nombre = tbNombreProv.Text.Trim();
                string direccion = tbDireccionProv.Text.Trim();
                string telefono = tbTelefonoProv.Text.Trim();
                string email = tbCorreoProv.Text.Trim();

                if (string.IsNullOrEmpty(nombre))
                {
                    MessageBox.Show("El nombre del proveedor es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrEmpty(direccion))
                {
                    MessageBox.Show("La dirección del proveedor es obligatoria.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrEmpty(telefono))
                {
                    MessageBox.Show("El teléfono del proveedor es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!EsEmailGmailValido(email))
                {
                    MessageBox.Show("El email debe terminar en @gmail.com.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Proveedores proveedor = new Proveedores
                {
                    id_proveedor = idSeleccionado,
                    nombre = nombre,
                    telefono = telefono,
                    email = email,
                    direccion = direccion,
                    estado = 1
                };

                proveedoresBL.InsertarProv(proveedor); // BL determina insertar/actualizar por id
                MessageBox.Show("Proveedor actualizado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarGrid();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar proveedor: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (proveedoresSource.Current == null)
                {
                    MessageBox.Show("Seleccione un proveedor de la lista para eliminar.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var confirm = MessageBox.Show("¿Está seguro que desea eliminar el proveedor seleccionado?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (confirm != DialogResult.Yes) return;

                Proveedores proveedorSeleccionado = proveedoresSource.Current as Proveedores;
                if (proveedorSeleccionado == null)
                {
                    MessageBox.Show("No se pudo determinar el proveedor seleccionado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                proveedoresBL.EliminarProv(proveedorSeleccionado);
                MessageBox.Show("Proveedor eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarGrid();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar proveedor: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvProveedores_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void dgvProveedores_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                var actual = proveedoresSource.Current as Proveedores;
                if (actual == null)
                {
                    idSeleccionado = 0;
                    return;
                }

                idSeleccionado = actual.id_proveedor;
                tbNombreProv.Text = actual.nombre ?? string.Empty;
                tbDireccionProv.Text = actual.direccion ?? string.Empty;
                tbTelefonoProv.Text = actual.telefono ?? string.Empty;
                tbCorreoProv.Text = actual.email ?? string.Empty;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al seleccionar proveedor: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void tbBuscarProv_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
