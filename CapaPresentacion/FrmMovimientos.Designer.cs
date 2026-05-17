namespace CapaPresentacion
{
    partial class FrmMovimientos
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
            this.label5 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnAceptarDM = new System.Windows.Forms.Button();
            this.dgvDetalleMov = new System.Windows.Forms.DataGridView();
            this.btnCancelarDM = new System.Windows.Forms.Button();
            this.btnStoreDM = new System.Windows.Forms.Button();
            this.nudCantidadM = new System.Windows.Forms.NumericUpDown();
            this.label9 = new System.Windows.Forms.Label();
            this.cbProductoM = new System.Windows.Forms.ComboBox();
            this.tbNumeroM = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnActualizar = new System.Windows.Forms.Button();
            this.cbProvCli = new System.Windows.Forms.ComboBox();
            this.lbProvCli = new System.Windows.Forms.Label();
            this.tbFechaM = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnAceptar = new System.Windows.Forms.Button();
            this.dgvMovimiento = new System.Windows.Forms.DataGridView();
            this.cbTipoM = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnSalir = new System.Windows.Forms.Button();
            this.pnFondo.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetalleMov)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCantidadM)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMovimiento)).BeginInit();
            this.SuspendLayout();
            // 
            // pnFondo
            // 
            this.pnFondo.AutoSize = true;
            this.pnFondo.BackgroundImage = global::CapaPresentacion.Properties.Resources.Fondo;
            this.pnFondo.Controls.Add(this.label5);
            this.pnFondo.Controls.Add(this.groupBox2);
            this.pnFondo.Controls.Add(this.groupBox1);
            this.pnFondo.Controls.Add(this.btnSalir);
            this.pnFondo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnFondo.Location = new System.Drawing.Point(0, 0);
            this.pnFondo.Name = "pnFondo";
            this.pnFondo.Size = new System.Drawing.Size(1896, 1050);
            this.pnFondo.TabIndex = 0;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(576, 11);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(424, 52);
            this.label5.TabIndex = 8;
            this.label5.Text = "Datos Movimientos:";
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.Color.Transparent;
            this.groupBox2.Controls.Add(this.btnAceptarDM);
            this.groupBox2.Controls.Add(this.dgvDetalleMov);
            this.groupBox2.Controls.Add(this.btnCancelarDM);
            this.groupBox2.Controls.Add(this.btnStoreDM);
            this.groupBox2.Controls.Add(this.nudCantidadM);
            this.groupBox2.Controls.Add(this.label9);
            this.groupBox2.Controls.Add(this.cbProductoM);
            this.groupBox2.Controls.Add(this.tbNumeroM);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold);
            this.groupBox2.Location = new System.Drawing.Point(238, 575);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(1356, 409);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TabStop = false;
            // 
            // btnAceptarDM
            // 
            this.btnAceptarDM.Location = new System.Drawing.Point(1112, 131);
            this.btnAceptarDM.Name = "btnAceptarDM";
            this.btnAceptarDM.Size = new System.Drawing.Size(188, 63);
            this.btnAceptarDM.TabIndex = 21;
            this.btnAceptarDM.Text = "Aceptar";
            this.btnAceptarDM.UseVisualStyleBackColor = true;
            this.btnAceptarDM.Click += new System.EventHandler(this.button3_Click_1);
            // 
            // dgvDetalleMov
            // 
            this.dgvDetalleMov.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dgvDetalleMov.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgvDetalleMov.BackgroundColor = System.Drawing.SystemColors.ControlLightLight;
            this.dgvDetalleMov.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDetalleMov.Location = new System.Drawing.Point(76, 131);
            this.dgvDetalleMov.Name = "dgvDetalleMov";
            this.dgvDetalleMov.ReadOnly = true;
            this.dgvDetalleMov.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders;
            this.dgvDetalleMov.RowTemplate.Height = 28;
            this.dgvDetalleMov.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDetalleMov.Size = new System.Drawing.Size(955, 259);
            this.dgvDetalleMov.TabIndex = 19;
            // 
            // btnCancelarDM
            // 
            this.btnCancelarDM.Location = new System.Drawing.Point(1112, 301);
            this.btnCancelarDM.Name = "btnCancelarDM";
            this.btnCancelarDM.Size = new System.Drawing.Size(188, 63);
            this.btnCancelarDM.TabIndex = 20;
            this.btnCancelarDM.Text = "Cancelar";
            this.btnCancelarDM.UseVisualStyleBackColor = true;
            this.btnCancelarDM.Click += new System.EventHandler(this.btnCancelarDM_Click);
            // 
            // btnStoreDM
            // 
            this.btnStoreDM.Location = new System.Drawing.Point(1112, 214);
            this.btnStoreDM.Name = "btnStoreDM";
            this.btnStoreDM.Size = new System.Drawing.Size(188, 63);
            this.btnStoreDM.TabIndex = 19;
            this.btnStoreDM.Text = "Almacenar";
            this.btnStoreDM.UseVisualStyleBackColor = true;
            this.btnStoreDM.Click += new System.EventHandler(this.btnStoreDM_Click);
            // 
            // nudCantidadM
            // 
            this.nudCantidadM.Location = new System.Drawing.Point(1150, 51);
            this.nudCantidadM.Name = "nudCantidadM";
            this.nudCantidadM.Size = new System.Drawing.Size(120, 32);
            this.nudCantidadM.TabIndex = 15;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(1008, 54);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(114, 26);
            this.label9.TabIndex = 14;
            this.label9.Text = "Cantidad:";
            // 
            // cbProductoM
            // 
            this.cbProductoM.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbProductoM.FormattingEnabled = true;
            this.cbProductoM.Location = new System.Drawing.Point(752, 51);
            this.cbProductoM.Name = "cbProductoM";
            this.cbProductoM.Size = new System.Drawing.Size(180, 34);
            this.cbProductoM.TabIndex = 9;
            // 
            // tbNumeroM
            // 
            this.tbNumeroM.BackColor = System.Drawing.SystemColors.Control;
            this.tbNumeroM.Location = new System.Drawing.Point(350, 50);
            this.tbNumeroM.Name = "tbNumeroM";
            this.tbNumeroM.ReadOnly = true;
            this.tbNumeroM.Size = new System.Drawing.Size(203, 32);
            this.tbNumeroM.TabIndex = 7;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(619, 54);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(114, 26);
            this.label6.TabIndex = 8;
            this.label6.Text = "Producto:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(55, 53);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(271, 26);
            this.label4.TabIndex = 3;
            this.label4.Text = "Número del Movimiento:";
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.Transparent;
            this.groupBox1.Controls.Add(this.btnActualizar);
            this.groupBox1.Controls.Add(this.cbProvCli);
            this.groupBox1.Controls.Add(this.lbProvCli);
            this.groupBox1.Controls.Add(this.tbFechaM);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.btnCancelar);
            this.groupBox1.Controls.Add(this.btnAceptar);
            this.groupBox1.Controls.Add(this.dgvMovimiento);
            this.groupBox1.Controls.Add(this.cbTipoM);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(58, 66);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1809, 453);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            // 
            // btnActualizar
            // 
            this.btnActualizar.BackColor = System.Drawing.Color.Aqua;
            this.btnActualizar.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnActualizar.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnActualizar.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnActualizar.Location = new System.Drawing.Point(240, 361);
            this.btnActualizar.Name = "btnActualizar";
            this.btnActualizar.Size = new System.Drawing.Size(115, 48);
            this.btnActualizar.TabIndex = 21;
            this.btnActualizar.Text = "▲";
            this.btnActualizar.UseVisualStyleBackColor = false;
            this.btnActualizar.Click += new System.EventHandler(this.button3_Click);
            // 
            // cbProvCli
            // 
            this.cbProvCli.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbProvCli.FormattingEnabled = true;
            this.cbProvCli.Location = new System.Drawing.Point(180, 195);
            this.cbProvCli.Name = "cbProvCli";
            this.cbProvCli.Size = new System.Drawing.Size(200, 34);
            this.cbProvCli.TabIndex = 20;
            // 
            // lbProvCli
            // 
            this.lbProvCli.AutoSize = true;
            this.lbProvCli.Location = new System.Drawing.Point(42, 198);
            this.lbProvCli.Name = "lbProvCli";
            this.lbProvCli.Size = new System.Drawing.Size(93, 26);
            this.lbProvCli.TabIndex = 19;
            this.lbProvCli.Text = "Entidad";
            // 
            // tbFechaM
            // 
            this.tbFechaM.BackColor = System.Drawing.SystemColors.Control;
            this.tbFechaM.Location = new System.Drawing.Point(318, 127);
            this.tbFechaM.Name = "tbFechaM";
            this.tbFechaM.ReadOnly = true;
            this.tbFechaM.Size = new System.Drawing.Size(203, 32);
            this.tbFechaM.TabIndex = 10;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(42, 130);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(252, 26);
            this.label8.TabIndex = 9;
            this.label8.Text = "Fecha del Movimiento:";
            // 
            // btnCancelar
            // 
            this.btnCancelar.BackColor = System.Drawing.Color.Red;
            this.btnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnCancelar.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancelar.ForeColor = System.Drawing.Color.White;
            this.btnCancelar.Location = new System.Drawing.Point(324, 274);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(112, 48);
            this.btnCancelar.TabIndex = 18;
            this.btnCancelar.Text = "✘";
            this.btnCancelar.UseVisualStyleBackColor = false;
            // 
            // btnAceptar
            // 
            this.btnAceptar.BackColor = System.Drawing.Color.Lime;
            this.btnAceptar.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnAceptar.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAceptar.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnAceptar.Location = new System.Drawing.Point(153, 274);
            this.btnAceptar.Name = "btnAceptar";
            this.btnAceptar.Size = new System.Drawing.Size(115, 48);
            this.btnAceptar.TabIndex = 17;
            this.btnAceptar.Text = "✔";
            this.btnAceptar.UseVisualStyleBackColor = false;
            this.btnAceptar.Click += new System.EventHandler(this.btnAceptar_Click);
            // 
            // dgvMovimiento
            // 
            this.dgvMovimiento.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMovimiento.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgvMovimiento.BackgroundColor = System.Drawing.SystemColors.ControlLightLight;
            this.dgvMovimiento.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMovimiento.Location = new System.Drawing.Point(612, 55);
            this.dgvMovimiento.Name = "dgvMovimiento";
            this.dgvMovimiento.ReadOnly = true;
            this.dgvMovimiento.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders;
            this.dgvMovimiento.RowTemplate.Height = 28;
            this.dgvMovimiento.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMovimiento.Size = new System.Drawing.Size(1166, 354);
            this.dgvMovimiento.TabIndex = 16;
            this.dgvMovimiento.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMovimiento_CellClick_1);
            this.dgvMovimiento.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMovimiento_CellContentClick);
            // 
            // cbTipoM
            // 
            this.cbTipoM.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbTipoM.FormattingEnabled = true;
            this.cbTipoM.Items.AddRange(new object[] {
            "Entrada",
            "Salida"});
            this.cbTipoM.Location = new System.Drawing.Point(289, 58);
            this.cbTipoM.Name = "cbTipoM";
            this.cbTipoM.Size = new System.Drawing.Size(200, 34);
            this.cbTipoM.TabIndex = 4;
            this.cbTipoM.SelectedIndexChanged += new System.EventHandler(this.cbTipoM_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(42, 61);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(226, 26);
            this.label1.TabIndex = 0;
            this.label1.Text = "Tipo de Movimiento:";
            // 
            // btnSalir
            // 
            this.btnSalir.BackColor = System.Drawing.Color.Transparent;
            this.btnSalir.FlatAppearance.BorderSize = 3;
            this.btnSalir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSalir.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSalir.ForeColor = System.Drawing.Color.Red;
            this.btnSalir.Location = new System.Drawing.Point(12, 12);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(150, 46);
            this.btnSalir.TabIndex = 0;
            this.btnSalir.Text = "Regresar";
            this.btnSalir.UseVisualStyleBackColor = false;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // FrmMovimientos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1896, 1050);
            this.Controls.Add(this.pnFondo);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmMovimientos";
            this.ShowIcon = false;
            this.Text = "      ";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FrmMovimientos_Load);
            this.pnFondo.ResumeLayout(false);
            this.pnFondo.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetalleMov)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCantidadM)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMovimiento)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnFondo;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.ComboBox cbTipoM;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cbProductoM;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox tbNumeroM;
        private System.Windows.Forms.NumericUpDown nudCantidadM;
        private System.Windows.Forms.DataGridView dgvMovimiento;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btnAceptar;
        private System.Windows.Forms.Button btnCancelarDM;
        private System.Windows.Forms.Button btnStoreDM;
        private System.Windows.Forms.TextBox tbFechaM;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.DataGridView dgvDetalleMov;
        private System.Windows.Forms.ComboBox cbProvCli;
        private System.Windows.Forms.Label lbProvCli;
        private System.Windows.Forms.Button btnActualizar;
        private System.Windows.Forms.Button btnAceptarDM;
    }
}