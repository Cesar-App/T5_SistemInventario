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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using CapaEntidades;

namespace CapaPresentacion
{
    public partial class Form1 : Form
    {
        private int intentosFallidos = 0;
        private const int MAX_INTENTOS = 3;
        public Form1()
        {
            InitializeComponent();
            txtContraseña.UseSystemPasswordChar = false;
        }

        /*
         
         Usuarios:

           Username     Contraseña
         ('jperez'       '123456'),
         ('mlopez'       '12345'),
         ('csanchez'     '1234');

        */

        private void Form1_Load(object sender, EventArgs e)
        {
            CentrarElementos();
            lbLogin.Parent = pnFondo;
            gpLogin.BackColor = Color.FromArgb(5, 0, 0, 0);
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            CentrarElementos();
        }

        private void CentrarElementos()
        {
            gpLogin.Left = (this.ClientSize.Width - gpLogin.Width) / 2;
            gpLogin.Top = (this.ClientSize.Height - gpLogin.Height) / 2;

            lbLogin.Left = (this.ClientSize.Width - lbLogin.Width) / 2;
            lbLogin.Top = (this.ClientSize.Height - lbLogin.Height) / 5;
        }

        private void LimpiarLogin()
        {
            txtUsuario.Text = "Ingrese su Usuario";
            txtUsuario.ForeColor = Color.DarkGray;

            txtContraseña.Text = "Ingrese su Contraseña";
            txtContraseña.ForeColor = Color.DarkGray;
            txtContraseña.UseSystemPasswordChar = false;

            chbVerPass.Checked = true;
        }

        private void pnFondo_Paint(object sender, PaintEventArgs e)
        {

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            MessageBox.Show("Funcionalidad de recuperación de contraseña no implementada.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void chbVerPass_CheckedChanged(object sender, EventArgs e)
        {
            txtContraseña.UseSystemPasswordChar = !chbVerPass.Checked;
        }

        private void btnAcceder_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string contraseña = txtContraseña.Text.Trim();

            if (usuario == "" || contraseña == "")
            {
                MessageBox.Show("Por favor ingrese usuario y contraseña.",
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                UsuariosBL bl = new UsuariosBL();
                bool loginValido = bl.ValidarUsuario(usuario, contraseña);

                if (loginValido)
                {
                    int idUsuario = bl.ObtenerIdUsuario(usuario); // nuevo método
                    UsuarioSesion.IdUsuario = idUsuario;          // asignar sesión correctamente

                    // Determinar rol y nombre del usuario y guardarlos en la sesión
                    string rolAsignado = null;
                    switch (usuario)
                    {
                        case "jperez":
                            rolAsignado = "Administrador";
                            break;
                        case "mlopez":
                            rolAsignado = "Almacen";
                            break;
                        case "csanchez":
                            rolAsignado = "Consulta";
                            break;
                    }

                    // Si tienes un nombre completo en la BD, preferirlo; aquí usamos el username como fallback
                    UsuarioSesion.NombreUsuario = usuario;
                    UsuarioSesion.Rol = rolAsignado ?? "N/A";

                    this.Hide();
                    FrmMDI principal = new FrmMDI();
                    principal.Usuario = usuario;
                    principal.Rol = UsuarioSesion.Rol;

                    principal.ShowDialog();

                    LimpiarLogin();

                    this.Show();
                }
                else
                {

                    intentosFallidos++;
                    int intentosRestantes = MAX_INTENTOS - intentosFallidos;

                    if (intentosRestantes > 0)
                    {
                        MessageBox.Show($"Usuario o contraseña incorrectos. Te quedan {intentosRestantes} intentos.",
                                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        btnAcceder.Focus();
                    }
                    else
                    {
                        MessageBox.Show("Has excedido el número de intentos. La aplicación se cerrará.",
                                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        Application.Exit();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al conectar con la base de datos: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtUsuario_Enter(object sender, EventArgs e)
        {
            if (txtUsuario.Text == "Ingrese su Usuario")
            {
                txtUsuario.Text = "";
                txtUsuario.ForeColor = Color.Black;
            }
        }

        private void txtUsuario_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtUsuario_Leave(object sender, EventArgs e)
        {
            if (txtUsuario.Text == "")
            {
                txtUsuario.Text = "Ingrese su Usuario";
                txtUsuario.ForeColor = Color.DarkGray;
            }
        }

        private void txtContraseña_Enter(object sender, EventArgs e)
        {
            if (txtContraseña.Text == "Ingrese su Contraseña")
            {
                txtContraseña.Text = "";
                txtContraseña.ForeColor = Color.Black;
            }
        }

        private void txtContraseña_Leave(object sender, EventArgs e)
        {
            if (txtContraseña.Text == "")
            {
                txtContraseña.Text = "Ingrese su Contraseña";
                txtContraseña.ForeColor = Color.DarkGray;
            }
        }

        private void gpLogin_Enter(object sender, EventArgs e)
        {

        }
    }
}
