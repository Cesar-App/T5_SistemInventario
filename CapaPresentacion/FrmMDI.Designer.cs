namespace CapaPresentacion
{
    partial class FrmMDI
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnFondo = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lbTitulo = new System.Windows.Forms.Label();
            this.gbInfo = new System.Windows.Forms.GroupBox();
            this.LBIdUsuario = new System.Windows.Forms.Label();
            this.lbID = new System.Windows.Forms.Label();
            this.lbTiempo = new System.Windows.Forms.Label();
            this.lbNomRol = new System.Windows.Forms.Label();
            this.lbRol = new System.Windows.Forms.Label();
            this.lbNomUsuario = new System.Windows.Forms.Label();
            this.lbUsuario = new System.Windows.Forms.Label();
            this.pnNav = new System.Windows.Forms.Panel();
            this.btnConMov = new System.Windows.Forms.Button();
            this.btnMovimientos = new System.Windows.Forms.Button();
            this.btnSesion = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.btnProductos = new System.Windows.Forms.Button();
            this.btnCategorias = new System.Windows.Forms.Button();
            this.pnNavegation = new System.Windows.Forms.Panel();
            this.pnSlideBar = new System.Windows.Forms.Panel();
            this.btnClientes = new System.Windows.Forms.Button();
            this.btnProveedores = new System.Windows.Forms.Button();
            this.pnFondo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.gbInfo.SuspendLayout();
            this.pnNav.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnFondo
            // 
            this.pnFondo.AutoSize = true;
            this.pnFondo.BackgroundImage = global::CapaPresentacion.Properties.Resources.Fondo;
            this.pnFondo.Controls.Add(this.pictureBox1);
            this.pnFondo.Controls.Add(this.lbTitulo);
            this.pnFondo.Controls.Add(this.gbInfo);
            this.pnFondo.Controls.Add(this.pnNav);
            this.pnFondo.Controls.Add(this.pnNavegation);
            this.pnFondo.Controls.Add(this.pnSlideBar);
            this.pnFondo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnFondo.Location = new System.Drawing.Point(0, 0);
            this.pnFondo.Name = "pnFondo";
            this.pnFondo.Size = new System.Drawing.Size(1502, 898);
            this.pnFondo.TabIndex = 0;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.Image = global::CapaPresentacion.Properties.Resources.IconoInventario;
            this.pictureBox1.Location = new System.Drawing.Point(579, 384);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(988, 435);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 14;
            this.pictureBox1.TabStop = false;
            // 
            // lbTitulo
            // 
            this.lbTitulo.AutoSize = true;
            this.lbTitulo.BackColor = System.Drawing.Color.Transparent;
            this.lbTitulo.Font = new System.Drawing.Font("Palatino Linotype", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTitulo.Location = new System.Drawing.Point(304, 275);
            this.lbTitulo.Name = "lbTitulo";
            this.lbTitulo.Size = new System.Drawing.Size(1612, 97);
            this.lbTitulo.TabIndex = 13;
            this.lbTitulo.Text = "Bienvenido al Sistema de Gestion de Inventario";
            this.lbTitulo.Click += new System.EventHandler(this.lbTitulo_Click);
            // 
            // gbInfo
            // 
            this.gbInfo.BackColor = System.Drawing.Color.Transparent;
            this.gbInfo.Controls.Add(this.LBIdUsuario);
            this.gbInfo.Controls.Add(this.lbID);
            this.gbInfo.Controls.Add(this.lbTiempo);
            this.gbInfo.Controls.Add(this.lbNomRol);
            this.gbInfo.Controls.Add(this.lbRol);
            this.gbInfo.Controls.Add(this.lbNomUsuario);
            this.gbInfo.Controls.Add(this.lbUsuario);
            this.gbInfo.Dock = System.Windows.Forms.DockStyle.Top;
            this.gbInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbInfo.Location = new System.Drawing.Point(289, 0);
            this.gbInfo.Name = "gbInfo";
            this.gbInfo.Size = new System.Drawing.Size(1213, 136);
            this.gbInfo.TabIndex = 12;
            this.gbInfo.TabStop = false;
            // 
            // LBIdUsuario
            // 
            this.LBIdUsuario.AutoSize = true;
            this.LBIdUsuario.Location = new System.Drawing.Point(1260, 35);
            this.LBIdUsuario.Name = "LBIdUsuario";
            this.LBIdUsuario.Size = new System.Drawing.Size(43, 32);
            this.LBIdUsuario.TabIndex = 16;
            this.LBIdUsuario.Text = "ID";
            // 
            // lbID
            // 
            this.lbID.AutoSize = true;
            this.lbID.Location = new System.Drawing.Point(1100, 35);
            this.lbID.Name = "lbID";
            this.lbID.Size = new System.Drawing.Size(161, 32);
            this.lbID.TabIndex = 15;
            this.lbID.Text = "Id Usuario:";
            // 
            // lbTiempo
            // 
            this.lbTiempo.AutoSize = true;
            this.lbTiempo.Location = new System.Drawing.Point(1094, 93);
            this.lbTiempo.Name = "lbTiempo";
            this.lbTiempo.Size = new System.Drawing.Size(115, 32);
            this.lbTiempo.TabIndex = 14;
            this.lbTiempo.Text = "Tiempo";
            // 
            // lbNomRol
            // 
            this.lbNomRol.AutoSize = true;
            this.lbNomRol.Location = new System.Drawing.Point(76, 95);
            this.lbNomRol.Name = "lbNomRol";
            this.lbNomRol.Size = new System.Drawing.Size(60, 32);
            this.lbNomRol.TabIndex = 13;
            this.lbNomRol.Text = "Rol";
            // 
            // lbRol
            // 
            this.lbRol.AutoSize = true;
            this.lbRol.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lbRol.Location = new System.Drawing.Point(3, 101);
            this.lbRol.Name = "lbRol";
            this.lbRol.Size = new System.Drawing.Size(69, 32);
            this.lbRol.TabIndex = 12;
            this.lbRol.Text = "Rol:";
            // 
            // lbNomUsuario
            // 
            this.lbNomUsuario.AutoSize = true;
            this.lbNomUsuario.Location = new System.Drawing.Point(135, 35);
            this.lbNomUsuario.Name = "lbNomUsuario";
            this.lbNomUsuario.Size = new System.Drawing.Size(119, 32);
            this.lbNomUsuario.TabIndex = 11;
            this.lbNomUsuario.Text = "Usuario";
            // 
            // lbUsuario
            // 
            this.lbUsuario.AutoSize = true;
            this.lbUsuario.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbUsuario.Location = new System.Drawing.Point(3, 35);
            this.lbUsuario.Name = "lbUsuario";
            this.lbUsuario.Size = new System.Drawing.Size(128, 32);
            this.lbUsuario.TabIndex = 10;
            this.lbUsuario.Text = "Usuario:";
            // 
            // pnNav
            // 
            this.pnNav.AutoSize = true;
            this.pnNav.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.pnNav.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnNav.Controls.Add(this.btnProveedores);
            this.pnNav.Controls.Add(this.btnClientes);
            this.pnNav.Controls.Add(this.btnConMov);
            this.pnNav.Controls.Add(this.btnMovimientos);
            this.pnNav.Controls.Add(this.btnSesion);
            this.pnNav.Controls.Add(this.btnSalir);
            this.pnNav.Controls.Add(this.btnProductos);
            this.pnNav.Controls.Add(this.btnCategorias);
            this.pnNav.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnNav.Location = new System.Drawing.Point(0, 0);
            this.pnNav.Name = "pnNav";
            this.pnNav.Size = new System.Drawing.Size(289, 898);
            this.pnNav.TabIndex = 9;
            // 
            // btnConMov
            // 
            this.btnConMov.BackColor = System.Drawing.Color.Transparent;
            this.btnConMov.BackgroundImage = global::CapaPresentacion.Properties.Resources.FondoBoton;
            this.btnConMov.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnConMov.FlatAppearance.BorderSize = 0;
            this.btnConMov.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConMov.Font = new System.Drawing.Font("Palatino Linotype", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConMov.Location = new System.Drawing.Point(7, 351);
            this.btnConMov.Name = "btnConMov";
            this.btnConMov.Size = new System.Drawing.Size(274, 134);
            this.btnConMov.TabIndex = 6;
            this.btnConMov.Text = " Consultar Movimientos";
            this.btnConMov.UseVisualStyleBackColor = false;
            this.btnConMov.Click += new System.EventHandler(this.btnConMov_Click);
            // 
            // btnMovimientos
            // 
            this.btnMovimientos.BackColor = System.Drawing.Color.Transparent;
            this.btnMovimientos.BackgroundImage = global::CapaPresentacion.Properties.Resources.FondoBoton;
            this.btnMovimientos.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnMovimientos.FlatAppearance.BorderSize = 0;
            this.btnMovimientos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMovimientos.Font = new System.Drawing.Font("Palatino Linotype", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMovimientos.Location = new System.Drawing.Point(7, 239);
            this.btnMovimientos.Name = "btnMovimientos";
            this.btnMovimientos.Size = new System.Drawing.Size(274, 94);
            this.btnMovimientos.TabIndex = 5;
            this.btnMovimientos.Text = "Movimientos";
            this.btnMovimientos.UseVisualStyleBackColor = false;
            this.btnMovimientos.Click += new System.EventHandler(this.btnMovimientos_Click);
            // 
            // btnSesion
            // 
            this.btnSesion.BackColor = System.Drawing.Color.Transparent;
            this.btnSesion.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSesion.FlatAppearance.BorderColor = System.Drawing.Color.DarkCyan;
            this.btnSesion.FlatAppearance.BorderSize = 2;
            this.btnSesion.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnSesion.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.btnSesion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSesion.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSesion.ForeColor = System.Drawing.Color.DarkCyan;
            this.btnSesion.Location = new System.Drawing.Point(0, 880);
            this.btnSesion.Name = "btnSesion";
            this.btnSesion.Size = new System.Drawing.Size(284, 54);
            this.btnSesion.TabIndex = 4;
            this.btnSesion.Text = "Cerrar Sesion";
            this.btnSesion.UseVisualStyleBackColor = false;
            this.btnSesion.Click += new System.EventHandler(this.button3_Click);
            // 
            // btnSalir
            // 
            this.btnSalir.BackColor = System.Drawing.Color.Transparent;
            this.btnSalir.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSalir.FlatAppearance.BorderColor = System.Drawing.Color.Red;
            this.btnSalir.FlatAppearance.BorderSize = 2;
            this.btnSalir.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnSalir.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.btnSalir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSalir.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSalir.ForeColor = System.Drawing.Color.Red;
            this.btnSalir.Location = new System.Drawing.Point(0, 940);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(284, 54);
            this.btnSalir.TabIndex = 0;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = false;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // btnProductos
            // 
            this.btnProductos.BackColor = System.Drawing.Color.Transparent;
            this.btnProductos.BackgroundImage = global::CapaPresentacion.Properties.Resources.FondoBoton;
            this.btnProductos.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnProductos.FlatAppearance.BorderSize = 0;
            this.btnProductos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProductos.Font = new System.Drawing.Font("Palatino Linotype", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnProductos.Location = new System.Drawing.Point(7, 17);
            this.btnProductos.Name = "btnProductos";
            this.btnProductos.Size = new System.Drawing.Size(274, 94);
            this.btnProductos.TabIndex = 2;
            this.btnProductos.Text = "Productos";
            this.btnProductos.UseVisualStyleBackColor = false;
            this.btnProductos.Click += new System.EventHandler(this.btnProductos_Click);
            // 
            // btnCategorias
            // 
            this.btnCategorias.BackColor = System.Drawing.Color.Transparent;
            this.btnCategorias.BackgroundImage = global::CapaPresentacion.Properties.Resources.FondoBoton;
            this.btnCategorias.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnCategorias.FlatAppearance.BorderSize = 0;
            this.btnCategorias.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCategorias.Font = new System.Drawing.Font("Palatino Linotype", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCategorias.Location = new System.Drawing.Point(7, 127);
            this.btnCategorias.Name = "btnCategorias";
            this.btnCategorias.Size = new System.Drawing.Size(274, 94);
            this.btnCategorias.TabIndex = 3;
            this.btnCategorias.Text = "Categorias";
            this.btnCategorias.UseVisualStyleBackColor = false;
            this.btnCategorias.Click += new System.EventHandler(this.btnCategorias_Click);
            // 
            // pnNavegation
            // 
            this.pnNavegation.AutoSize = true;
            this.pnNavegation.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnNavegation.Location = new System.Drawing.Point(0, 0);
            this.pnNavegation.Name = "pnNavegation";
            this.pnNavegation.Size = new System.Drawing.Size(0, 898);
            this.pnNavegation.TabIndex = 8;
            // 
            // pnSlideBar
            // 
            this.pnSlideBar.AutoSize = true;
            this.pnSlideBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnSlideBar.Location = new System.Drawing.Point(0, 0);
            this.pnSlideBar.Name = "pnSlideBar";
            this.pnSlideBar.Size = new System.Drawing.Size(1502, 0);
            this.pnSlideBar.TabIndex = 1;
            // 
            // btnClientes
            // 
            this.btnClientes.BackColor = System.Drawing.Color.Transparent;
            this.btnClientes.BackgroundImage = global::CapaPresentacion.Properties.Resources.FondoBoton;
            this.btnClientes.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnClientes.FlatAppearance.BorderSize = 0;
            this.btnClientes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClientes.Font = new System.Drawing.Font("Palatino Linotype", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClientes.Location = new System.Drawing.Point(7, 504);
            this.btnClientes.Name = "btnClientes";
            this.btnClientes.Size = new System.Drawing.Size(274, 94);
            this.btnClientes.TabIndex = 7;
            this.btnClientes.Text = "Clientes";
            this.btnClientes.UseVisualStyleBackColor = false;
            this.btnClientes.Click += new System.EventHandler(this.btnClientes_Click);
            // 
            // btnProveedores
            // 
            this.btnProveedores.BackColor = System.Drawing.Color.Transparent;
            this.btnProveedores.BackgroundImage = global::CapaPresentacion.Properties.Resources.FondoBoton;
            this.btnProveedores.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnProveedores.FlatAppearance.BorderSize = 0;
            this.btnProveedores.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProveedores.Font = new System.Drawing.Font("Palatino Linotype", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnProveedores.Location = new System.Drawing.Point(7, 621);
            this.btnProveedores.Name = "btnProveedores";
            this.btnProveedores.Size = new System.Drawing.Size(274, 94);
            this.btnProveedores.TabIndex = 8;
            this.btnProveedores.Text = "Proveedores";
            this.btnProveedores.UseVisualStyleBackColor = false;
            this.btnProveedores.Click += new System.EventHandler(this.btnProveedores_Click);
            // 
            // FrmMDI
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1502, 898);
            this.Controls.Add(this.pnFondo);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmMDI";
            this.ShowIcon = false;
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FrmMDI_Load);
            this.pnFondo.ResumeLayout(false);
            this.pnFondo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.gbInfo.ResumeLayout(false);
            this.gbInfo.PerformLayout();
            this.pnNav.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnFondo;
        private System.Windows.Forms.Panel pnSlideBar;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.Button btnProductos;
        private System.Windows.Forms.Button btnCategorias;
        private System.Windows.Forms.Panel pnNavegation;
        private System.Windows.Forms.Panel pnNav;
        private System.Windows.Forms.GroupBox gbInfo;
        private System.Windows.Forms.Label lbUsuario;
        private System.Windows.Forms.Button btnSesion;
        private System.Windows.Forms.Label lbNomUsuario;
        private System.Windows.Forms.Label lbNomRol;
        private System.Windows.Forms.Label lbRol;
        private System.Windows.Forms.Button btnMovimientos;
        private System.Windows.Forms.Label lbTitulo;
        private System.Windows.Forms.Label lbTiempo;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnConMov;
        private System.Windows.Forms.Label LBIdUsuario;
        private System.Windows.Forms.Label lbID;
        private System.Windows.Forms.Button btnProveedores;
        private System.Windows.Forms.Button btnClientes;
    }
}