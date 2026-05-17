namespace CapaPresentacion
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnFondo = new System.Windows.Forms.Panel();
            this.gpLogin = new System.Windows.Forms.GroupBox();
            this.linkLabel1 = new System.Windows.Forms.LinkLabel();
            this.btnAcceder = new System.Windows.Forms.Button();
            this.chbVerPass = new System.Windows.Forms.CheckBox();
            this.txtContraseña = new System.Windows.Forms.TextBox();
            this.txtUsuario = new System.Windows.Forms.TextBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lbLogin = new System.Windows.Forms.Label();
            this.pnFondo.SuspendLayout();
            this.gpLogin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pnFondo
            // 
            this.pnFondo.AutoSize = true;
            this.pnFondo.BackgroundImage = global::CapaPresentacion.Properties.Resources.Fondo;
            this.pnFondo.Controls.Add(this.gpLogin);
            this.pnFondo.Controls.Add(this.lbLogin);
            this.pnFondo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnFondo.Location = new System.Drawing.Point(0, 0);
            this.pnFondo.Name = "pnFondo";
            this.pnFondo.Size = new System.Drawing.Size(800, 629);
            this.pnFondo.TabIndex = 0;
            this.pnFondo.Paint += new System.Windows.Forms.PaintEventHandler(this.pnFondo_Paint);
            // 
            // gpLogin
            // 
            this.gpLogin.BackColor = System.Drawing.SystemColors.Control;
            this.gpLogin.Controls.Add(this.linkLabel1);
            this.gpLogin.Controls.Add(this.btnAcceder);
            this.gpLogin.Controls.Add(this.chbVerPass);
            this.gpLogin.Controls.Add(this.txtContraseña);
            this.gpLogin.Controls.Add(this.txtUsuario);
            this.gpLogin.Controls.Add(this.pictureBox1);
            this.gpLogin.Location = new System.Drawing.Point(192, 71);
            this.gpLogin.Name = "gpLogin";
            this.gpLogin.Size = new System.Drawing.Size(445, 521);
            this.gpLogin.TabIndex = 5;
            this.gpLogin.TabStop = false;
            this.gpLogin.Enter += new System.EventHandler(this.gpLogin_Enter);
            // 
            // linkLabel1
            // 
            this.linkLabel1.AutoSize = true;
            this.linkLabel1.BackColor = System.Drawing.Color.Transparent;
            this.linkLabel1.Location = new System.Drawing.Point(73, 463);
            this.linkLabel1.Name = "linkLabel1";
            this.linkLabel1.Size = new System.Drawing.Size(310, 20);
            this.linkLabel1.TabIndex = 6;
            this.linkLabel1.TabStop = true;
            this.linkLabel1.Text = "Olvidaste tu Contraseña? Recuperala Aqui";
            this.linkLabel1.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel1_LinkClicked);
            // 
            // btnAcceder
            // 
            this.btnAcceder.BackColor = System.Drawing.Color.Transparent;
            this.btnAcceder.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAcceder.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnAcceder.Location = new System.Drawing.Point(149, 390);
            this.btnAcceder.Name = "btnAcceder";
            this.btnAcceder.Size = new System.Drawing.Size(159, 37);
            this.btnAcceder.TabIndex = 4;
            this.btnAcceder.Text = "Acceder";
            this.btnAcceder.UseVisualStyleBackColor = false;
            this.btnAcceder.Click += new System.EventHandler(this.btnAcceder_Click);
            // 
            // chbVerPass
            // 
            this.chbVerPass.AutoSize = true;
            this.chbVerPass.BackColor = System.Drawing.Color.Transparent;
            this.chbVerPass.Checked = true;
            this.chbVerPass.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chbVerPass.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chbVerPass.Location = new System.Drawing.Point(68, 336);
            this.chbVerPass.Name = "chbVerPass";
            this.chbVerPass.Size = new System.Drawing.Size(176, 26);
            this.chbVerPass.TabIndex = 3;
            this.chbVerPass.Text = "Ver Contraseña";
            this.chbVerPass.UseVisualStyleBackColor = false;
            this.chbVerPass.CheckedChanged += new System.EventHandler(this.chbVerPass_CheckedChanged);
            // 
            // txtContraseña
            // 
            this.txtContraseña.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtContraseña.ForeColor = System.Drawing.Color.DarkGray;
            this.txtContraseña.Location = new System.Drawing.Point(83, 282);
            this.txtContraseña.Name = "txtContraseña";
            this.txtContraseña.Size = new System.Drawing.Size(281, 32);
            this.txtContraseña.TabIndex = 2;
            this.txtContraseña.Text = "Ingrese su Contraseña";
            this.txtContraseña.UseSystemPasswordChar = true;
            this.txtContraseña.Enter += new System.EventHandler(this.txtContraseña_Enter);
            this.txtContraseña.Leave += new System.EventHandler(this.txtContraseña_Leave);
            // 
            // txtUsuario
            // 
            this.txtUsuario.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUsuario.ForeColor = System.Drawing.Color.DarkGray;
            this.txtUsuario.Location = new System.Drawing.Point(83, 217);
            this.txtUsuario.Name = "txtUsuario";
            this.txtUsuario.Size = new System.Drawing.Size(281, 32);
            this.txtUsuario.TabIndex = 1;
            this.txtUsuario.Text = "Ingrese su Usuario";
            this.txtUsuario.TextChanged += new System.EventHandler(this.txtUsuario_TextChanged);
            this.txtUsuario.Enter += new System.EventHandler(this.txtUsuario_Enter);
            this.txtUsuario.Leave += new System.EventHandler(this.txtUsuario_Leave);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.Image = global::CapaPresentacion.Properties.Resources.descargar;
            this.pictureBox1.Location = new System.Drawing.Point(110, 15);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(231, 162);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // lbLogin
            // 
            this.lbLogin.AutoSize = true;
            this.lbLogin.BackColor = System.Drawing.Color.Transparent;
            this.lbLogin.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbLogin.Location = new System.Drawing.Point(268, 9);
            this.lbLogin.Name = "lbLogin";
            this.lbLogin.Size = new System.Drawing.Size(319, 46);
            this.lbLogin.TabIndex = 1;
            this.lbLogin.Text = "Inicio de Sesion";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 629);
            this.Controls.Add(this.pnFondo);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Form1";
            this.ShowIcon = false;
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Form1_Load);
            this.pnFondo.ResumeLayout(false);
            this.pnFondo.PerformLayout();
            this.gpLogin.ResumeLayout(false);
            this.gpLogin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnFondo;
        private System.Windows.Forms.Label lbLogin;
        private System.Windows.Forms.GroupBox gpLogin;
        private System.Windows.Forms.Button btnAcceder;
        private System.Windows.Forms.CheckBox chbVerPass;
        private System.Windows.Forms.TextBox txtContraseña;
        private System.Windows.Forms.TextBox txtUsuario;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.LinkLabel linkLabel1;
    }
}

