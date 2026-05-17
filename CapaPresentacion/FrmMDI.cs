using System;
using System.Windows.Forms;

namespace CapaPresentacion
{
    public partial class FrmMDI : Form
    {
        public string Usuario { get; set; }
        public string Rol { get; set; }
        public FrmMDI()
        {
            InitializeComponent();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult resultado = MessageBox.Show(
            "¿Desea salir del Sistema?",
            "Confirmación",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning
            );

            if (resultado == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void FrmMDI_Load(object sender, EventArgs e)
        {
            lbNomUsuario.Text = Usuario;
            lbNomRol.Text = Rol;

            LBIdUsuario.Text = UsuarioSesion.IdUsuario.ToString();

            lbTiempo.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");

            Timer timer = new Timer();
            timer.Interval = 1000;

            timer.Tick += (s, evt) =>
            {
                lbTiempo.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
            };

            timer.Start();

            // Aplicar permisos según el rol del usuario
            ApplyRolePermissions();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            DialogResult resultado = MessageBox.Show(
            "¿Desea cerrar sesión?",
            "Confirmación",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
            );

            if (resultado == DialogResult.Yes)
            {
                this.Close();
            }

        }

        private void lbTitulo_Click(object sender, EventArgs e)
        {

        }

        private void AbrirFormulario(Form formulario)
        {
            foreach (Form f in this.MdiChildren)
            {
                f.Close();
            }

            formulario.Dock = DockStyle.Fill;
            formulario.Show();
        }

        private void btnProductos_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmProductos(UsuarioSesion.IdUsuario));
        }

        private void btnCategorias_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmCategorias(UsuarioSesion.IdUsuario));
        }

        private void btnMovimientos_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmMovimientos(UsuarioSesion.IdUsuario));
        }

        private void btnConMov_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmConsultaMovimientos());
        }

        private void btnClientes_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmClientes());
        }

        private void btnProveedores_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmProveedores());
        }

        // Nuevo método para habilitar/ocultar controles según rol
        private void ApplyRolePermissions()
        {
            // Preferir la propiedad Rol pasada al formulario; si está vacía, usar la sesión
            var role = !string.IsNullOrWhiteSpace(this.Rol) ? this.Rol : (UsuarioSesion.Rol ?? string.Empty);

            // Desactivar por defecto (mantener siempre accesibles botones críticos como salir/sesión)
            btnProductos.Enabled = false;
            btnCategorias.Enabled = false;
            btnMovimientos.Enabled = false;
            btnConMov.Enabled = false;
            btnClientes.Enabled = false;
            btnProveedores.Enabled = false;

            switch (role)
            {
                case "Administrador":
                    // acceso total
                    btnProductos.Enabled = true;
                    btnCategorias.Enabled = true;
                    btnMovimientos.Enabled = true;
                    btnConMov.Enabled = true;
                    btnClientes.Enabled = true;
                    btnProveedores.Enabled = true;
                    break;

                case "Almacen":
                    // solo Movimientos
                    btnMovimientos.Enabled = true;
                    break;

                case "Consulta":
                    // solo Consultar Movimientos (Detalle)
                    btnConMov.Enabled = true;
                    break;

                default:
                    // sin permisos adicionales
                    break;
            }
        }
    }
}
