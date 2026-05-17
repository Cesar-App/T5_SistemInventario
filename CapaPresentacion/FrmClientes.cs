using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CapaNegocio;
using CapaEntidades;

namespace CapaPresentacion
{
    public partial class FrmClientes : Form
    {
        ClientesBL clientesBL = new ClientesBL();
        private int idSeleccionado = 0;
        private BindingSource clientesSource = new BindingSource();

        public FrmClientes()
        {
            InitializeComponent();

            // Mejora de selección y binding
            dgvClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvClientes.MultiSelect = false;
            dgvClientes.AutoGenerateColumns = true;
            dgvClientes.DataSource = clientesSource;

            // Usamos SelectionChanged porque es más fiable para poblar los TextBox
            dgvClientes.SelectionChanged += dgvClientes_SelectionChanged;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FrmClientes_Load(object sender, EventArgs e)
        {
            CargarGrid();
            dgvClientes.Columns["estado"].Visible = false;
            dgvClientes.Columns["id_cliente"].Visible = false;
        }

        private void CargarGrid()
        {
            try
            {
                var lista = clientesBL.ListarCli();
                clientesSource.DataSource = lista;
                dgvClientes.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar clientes: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimpiarCampos()
        {
            idSeleccionado = 0;
            tbNombreCli.Clear();
            tbDireccionCli.Clear();
            tbTelefonoCli.Clear();
            tbCorreoCli.Clear();
            tbBuscarCli.Clear();
            dgvClientes.ClearSelection();
        }

        private bool EsEmailGmailValido(string correo)
        {
            if (string.IsNullOrWhiteSpace(correo)) return false;
            // Validación sencilla: debe terminar en @gmail.com (case-insensitive)
            return correo.Trim().EndsWith("@gmail.com", StringComparison.OrdinalIgnoreCase);
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                string nombre = tbNombreCli.Text.Trim();
                string direccion = tbDireccionCli.Text.Trim();
                string telefono = tbTelefonoCli.Text.Trim();
                string correo = tbCorreoCli.Text.Trim();

                if (string.IsNullOrEmpty(nombre))
                {
                    MessageBox.Show("El nombre del cliente es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrEmpty(direccion))
                {
                    MessageBox.Show("La dirección del cliente es obligatoria.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrEmpty(telefono))
                {
                    MessageBox.Show("El teléfono del cliente es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!EsEmailGmailValido(correo))
                {
                    MessageBox.Show("El correo debe terminar en @gmail.com.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Clientes cliente = new Clientes
                {
                    id_cliente = 0,
                    nombre = nombre,
                    direccion = direccion,
                    telefono = telefono,
                    correo = correo,
                    estado = true
                };

                clientesBL.InsertarCli(cliente);
                MessageBox.Show("Cliente agregado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarGrid();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al agregar cliente: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            try
            {
                if (idSeleccionado == 0)
                {
                    MessageBox.Show("Seleccione un cliente de la lista para actualizar.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                string nombre = tbNombreCli.Text.Trim();
                string direccion = tbDireccionCli.Text.Trim();
                string telefono = tbTelefonoCli.Text.Trim();
                string correo = tbCorreoCli.Text.Trim();

                if (string.IsNullOrEmpty(nombre))
                {
                    MessageBox.Show("El nombre del cliente es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrEmpty(direccion))
                {
                    MessageBox.Show("La dirección del cliente es obligatoria.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrEmpty(telefono))
                {
                    MessageBox.Show("El teléfono del cliente es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!EsEmailGmailValido(correo))
                {
                    MessageBox.Show("El correo debe terminar en @gmail.com.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Clientes cliente = new Clientes
                {
                    id_cliente = idSeleccionado,
                    nombre = nombre,
                    direccion = direccion,
                    telefono = telefono,
                    correo = correo,
                    estado = true
                };

                clientesBL.InsertarCli(cliente); // InsertarCli gestiona insertar o actualizar según id_cliente
                MessageBox.Show("Cliente actualizado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarGrid();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar cliente: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvClientes.CurrentRow == null || clientesSource.Current == null)
                {
                    MessageBox.Show("Seleccione un cliente de la lista para eliminar.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var confirm = MessageBox.Show("¿Está seguro que desea eliminar el cliente seleccionado?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (confirm != DialogResult.Yes) return;

                Clientes clienteSeleccionado = clientesSource.Current as Clientes;
                if (clienteSeleccionado == null)
                {
                    MessageBox.Show("No se pudo determinar el cliente seleccionado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                clientesBL.EliminarProd(clienteSeleccionado);
                MessageBox.Show("Cliente eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarGrid();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar cliente: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Se mantiene el CellClick por compatibilidad, pero la lógica principal está en SelectionChanged
        private void dgvClientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // opcional: delegar a SelectionChanged si se desea
            // dgvClientes_SelectionChanged(sender, EventArgs.Empty);
        }

        private void dgvClientes_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                var actual = clientesSource.Current as Clientes;
                if (actual == null)
                {
                    idSeleccionado = 0;
                    return;
                }

                idSeleccionado = actual.id_cliente;
                tbNombreCli.Text = actual.nombre ?? string.Empty;
                tbDireccionCli.Text = actual.direccion ?? string.Empty;
                tbTelefonoCli.Text = actual.telefono ?? string.Empty;
                tbCorreoCli.Text = actual.correo ?? string.Empty;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al seleccionar cliente: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void tbBuscarCli_TextChanged(object sender, EventArgs e)
        {
            string filtro = tbBuscarCli.Text.ToLower();

            var filtrado = clientesBL.ListarCli()
                .Where(cl => cl.nombre.ToLower().Contains(filtro))
                .ToList();

            dgvClientes.DataSource = filtrado;
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            tbBuscarCli.Text = "";
            tbNombreCli.Text = "";
            tbDireccionCli.Text = "";
            tbTelefonoCli.Text = "";
            tbCorreoCli.Text = "";
        }
    }
}
