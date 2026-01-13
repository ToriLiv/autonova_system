namespace AutoNova_System.Design
{
    partial class PrincipalAdministrador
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
            components = new System.ComponentModel.Container();
            panelMenu = new Panel();
            btnModelo = new FontAwesome.Sharp.IconButton();
            btnMarca = new FontAwesome.Sharp.IconButton();
            btnVenta = new FontAwesome.Sharp.IconButton();
            btnProveedor = new FontAwesome.Sharp.IconButton();
            panel2 = new Panel();
            btnCerrar = new FontAwesome.Sharp.IconButton();
            btnReporte = new FontAwesome.Sharp.IconButton();
            btnUsuario = new FontAwesome.Sharp.IconButton();
            btnCliente = new FontAwesome.Sharp.IconButton();
            btnVehiculo = new FontAwesome.Sharp.IconButton();
            logo = new Panel();
            pic1 = new PictureBox();
            btnActualizar = new FontAwesome.Sharp.IconButton();
            label5 = new Label();
            txtFiltrar = new TextBox();
            label2 = new Label();
            dataVehiculo = new DataGridView();
            treeView2 = new TreeView();
            iconButton1 = new FontAwesome.Sharp.IconButton();
            label6 = new Label();
            lblUsuario = new Label();
            lblDateTime = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            panelMenu.SuspendLayout();
            panel2.SuspendLayout();
            logo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pic1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataVehiculo).BeginInit();
            SuspendLayout();
            // 
            // panelMenu
            // 
            panelMenu.BackColor = Color.Indigo;
            panelMenu.Controls.Add(btnModelo);
            panelMenu.Controls.Add(btnMarca);
            panelMenu.Controls.Add(btnVenta);
            panelMenu.Controls.Add(btnProveedor);
            panelMenu.Controls.Add(panel2);
            panelMenu.Controls.Add(btnReporte);
            panelMenu.Controls.Add(btnUsuario);
            panelMenu.Controls.Add(btnCliente);
            panelMenu.Controls.Add(btnVehiculo);
            panelMenu.Controls.Add(logo);
            panelMenu.Dock = DockStyle.Left;
            panelMenu.Location = new Point(0, 0);
            panelMenu.Margin = new Padding(3, 2, 3, 2);
            panelMenu.Name = "panelMenu";
            panelMenu.Size = new Size(140, 599);
            panelMenu.TabIndex = 6;
            // 
            // btnModelo
            // 
            btnModelo.Cursor = Cursors.Hand;
            btnModelo.Dock = DockStyle.Top;
            btnModelo.FlatAppearance.BorderSize = 0;
            btnModelo.FlatStyle = FlatStyle.Flat;
            btnModelo.Font = new Font("Yu Gothic", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnModelo.ForeColor = SystemColors.ButtonHighlight;
            btnModelo.IconChar = FontAwesome.Sharp.IconChar.CarTunnel;
            btnModelo.IconColor = Color.White;
            btnModelo.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnModelo.IconSize = 28;
            btnModelo.ImageAlign = ContentAlignment.MiddleLeft;
            btnModelo.Location = new Point(0, 467);
            btnModelo.Margin = new Padding(3, 2, 3, 2);
            btnModelo.Name = "btnModelo";
            btnModelo.Size = new Size(140, 45);
            btnModelo.TabIndex = 9;
            btnModelo.Text = "Modelo";
            btnModelo.TextAlign = ContentAlignment.MiddleLeft;
            btnModelo.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnModelo.UseVisualStyleBackColor = true;
            btnModelo.Click += btnModelo_Click;
            // 
            // btnMarca
            // 
            btnMarca.Cursor = Cursors.Hand;
            btnMarca.Dock = DockStyle.Top;
            btnMarca.FlatAppearance.BorderSize = 0;
            btnMarca.FlatStyle = FlatStyle.Flat;
            btnMarca.Font = new Font("Yu Gothic", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMarca.ForeColor = SystemColors.ButtonHighlight;
            btnMarca.IconChar = FontAwesome.Sharp.IconChar.Tag;
            btnMarca.IconColor = Color.White;
            btnMarca.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnMarca.IconSize = 28;
            btnMarca.ImageAlign = ContentAlignment.MiddleLeft;
            btnMarca.Location = new Point(0, 418);
            btnMarca.Margin = new Padding(3, 2, 3, 2);
            btnMarca.Name = "btnMarca";
            btnMarca.Size = new Size(140, 49);
            btnMarca.TabIndex = 8;
            btnMarca.Text = "Marca";
            btnMarca.TextAlign = ContentAlignment.MiddleLeft;
            btnMarca.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnMarca.UseVisualStyleBackColor = true;
            btnMarca.Click += btnMarca_Click;
            // 
            // btnVenta
            // 
            btnVenta.Cursor = Cursors.Hand;
            btnVenta.Dock = DockStyle.Top;
            btnVenta.FlatAppearance.BorderSize = 0;
            btnVenta.FlatStyle = FlatStyle.Flat;
            btnVenta.Font = new Font("Yu Gothic", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVenta.ForeColor = SystemColors.ButtonHighlight;
            btnVenta.IconChar = FontAwesome.Sharp.IconChar.CartPlus;
            btnVenta.IconColor = Color.White;
            btnVenta.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnVenta.IconSize = 28;
            btnVenta.ImageAlign = ContentAlignment.MiddleLeft;
            btnVenta.Location = new Point(0, 369);
            btnVenta.Margin = new Padding(3, 2, 3, 2);
            btnVenta.Name = "btnVenta";
            btnVenta.Size = new Size(140, 49);
            btnVenta.TabIndex = 7;
            btnVenta.Text = "Venta";
            btnVenta.TextAlign = ContentAlignment.MiddleLeft;
            btnVenta.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnVenta.UseVisualStyleBackColor = true;
            btnVenta.Click += btnVenta_Click;
            // 
            // btnProveedor
            // 
            btnProveedor.Cursor = Cursors.Hand;
            btnProveedor.Dock = DockStyle.Top;
            btnProveedor.FlatAppearance.BorderSize = 0;
            btnProveedor.FlatStyle = FlatStyle.Flat;
            btnProveedor.Font = new Font("Yu Gothic", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnProveedor.ForeColor = SystemColors.ButtonHighlight;
            btnProveedor.IconChar = FontAwesome.Sharp.IconChar.Tags;
            btnProveedor.IconColor = Color.White;
            btnProveedor.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnProveedor.IconSize = 28;
            btnProveedor.ImageAlign = ContentAlignment.MiddleLeft;
            btnProveedor.Location = new Point(0, 317);
            btnProveedor.Margin = new Padding(3, 2, 3, 2);
            btnProveedor.Name = "btnProveedor";
            btnProveedor.Size = new Size(140, 52);
            btnProveedor.TabIndex = 6;
            btnProveedor.Text = "Proveedores";
            btnProveedor.TextAlign = ContentAlignment.MiddleLeft;
            btnProveedor.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnProveedor.UseVisualStyleBackColor = true;
            btnProveedor.Click += btnProveedor_Click;
            // 
            // panel2
            // 
            panel2.Controls.Add(btnCerrar);
            panel2.Location = new Point(0, 549);
            panel2.Margin = new Padding(3, 2, 3, 2);
            panel2.Name = "panel2";
            panel2.Size = new Size(147, 56);
            panel2.TabIndex = 5;
            // 
            // btnCerrar
            // 
            btnCerrar.Cursor = Cursors.Hand;
            btnCerrar.Dock = DockStyle.Top;
            btnCerrar.FlatAppearance.BorderSize = 0;
            btnCerrar.FlatStyle = FlatStyle.Flat;
            btnCerrar.Font = new Font("Yu Gothic", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCerrar.ForeColor = SystemColors.ButtonHighlight;
            btnCerrar.IconChar = FontAwesome.Sharp.IconChar.PowerOff;
            btnCerrar.IconColor = Color.White;
            btnCerrar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnCerrar.IconSize = 28;
            btnCerrar.ImageAlign = ContentAlignment.MiddleLeft;
            btnCerrar.Location = new Point(0, 0);
            btnCerrar.Margin = new Padding(3, 2, 3, 2);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(147, 54);
            btnCerrar.TabIndex = 6;
            btnCerrar.Text = "Cerrar Sesion";
            btnCerrar.TextAlign = ContentAlignment.MiddleLeft;
            btnCerrar.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnCerrar.UseVisualStyleBackColor = true;
            btnCerrar.Click += btnCerrar_Click;
            // 
            // btnReporte
            // 
            btnReporte.Cursor = Cursors.Hand;
            btnReporte.Dock = DockStyle.Top;
            btnReporte.FlatAppearance.BorderSize = 0;
            btnReporte.FlatStyle = FlatStyle.Flat;
            btnReporte.Font = new Font("Yu Gothic", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnReporte.ForeColor = SystemColors.ButtonHighlight;
            btnReporte.IconChar = FontAwesome.Sharp.IconChar.Book;
            btnReporte.IconColor = Color.White;
            btnReporte.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnReporte.IconSize = 28;
            btnReporte.ImageAlign = ContentAlignment.MiddleLeft;
            btnReporte.Location = new Point(0, 265);
            btnReporte.Margin = new Padding(3, 2, 3, 2);
            btnReporte.Name = "btnReporte";
            btnReporte.Size = new Size(140, 52);
            btnReporte.TabIndex = 4;
            btnReporte.Text = "Reportes";
            btnReporte.TextAlign = ContentAlignment.MiddleLeft;
            btnReporte.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnReporte.UseVisualStyleBackColor = true;
            btnReporte.Click += btnReporte_Click;
            // 
            // btnUsuario
            // 
            btnUsuario.Cursor = Cursors.Hand;
            btnUsuario.Dock = DockStyle.Top;
            btnUsuario.FlatAppearance.BorderSize = 0;
            btnUsuario.FlatStyle = FlatStyle.Flat;
            btnUsuario.Font = new Font("Yu Gothic", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUsuario.ForeColor = SystemColors.ButtonHighlight;
            btnUsuario.IconChar = FontAwesome.Sharp.IconChar.UserPlus;
            btnUsuario.IconColor = Color.White;
            btnUsuario.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnUsuario.IconSize = 28;
            btnUsuario.ImageAlign = ContentAlignment.MiddleLeft;
            btnUsuario.Location = new Point(0, 215);
            btnUsuario.Margin = new Padding(3, 2, 3, 2);
            btnUsuario.Name = "btnUsuario";
            btnUsuario.Size = new Size(140, 50);
            btnUsuario.TabIndex = 3;
            btnUsuario.Text = "Usuarios";
            btnUsuario.TextAlign = ContentAlignment.MiddleLeft;
            btnUsuario.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnUsuario.UseVisualStyleBackColor = true;
            btnUsuario.Click += btnUsuario_Click;
            // 
            // btnCliente
            // 
            btnCliente.Cursor = Cursors.Hand;
            btnCliente.Dock = DockStyle.Top;
            btnCliente.FlatAppearance.BorderSize = 0;
            btnCliente.FlatStyle = FlatStyle.Flat;
            btnCliente.Font = new Font("Yu Gothic", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCliente.ForeColor = SystemColors.ButtonHighlight;
            btnCliente.IconChar = FontAwesome.Sharp.IconChar.PersonCirclePlus;
            btnCliente.IconColor = Color.White;
            btnCliente.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnCliente.IconSize = 32;
            btnCliente.ImageAlign = ContentAlignment.MiddleLeft;
            btnCliente.Location = new Point(0, 165);
            btnCliente.Margin = new Padding(3, 2, 3, 2);
            btnCliente.Name = "btnCliente";
            btnCliente.Size = new Size(140, 50);
            btnCliente.TabIndex = 2;
            btnCliente.Text = "Clientes";
            btnCliente.TextAlign = ContentAlignment.MiddleLeft;
            btnCliente.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnCliente.UseVisualStyleBackColor = true;
            btnCliente.Click += btnCliente_Click;
            // 
            // btnVehiculo
            // 
            btnVehiculo.Cursor = Cursors.Hand;
            btnVehiculo.Dock = DockStyle.Top;
            btnVehiculo.FlatAppearance.BorderSize = 0;
            btnVehiculo.FlatStyle = FlatStyle.Flat;
            btnVehiculo.Font = new Font("Yu Gothic", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVehiculo.ForeColor = SystemColors.ButtonHighlight;
            btnVehiculo.IconChar = FontAwesome.Sharp.IconChar.Car;
            btnVehiculo.IconColor = Color.White;
            btnVehiculo.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnVehiculo.IconSize = 32;
            btnVehiculo.ImageAlign = ContentAlignment.MiddleLeft;
            btnVehiculo.Location = new Point(0, 108);
            btnVehiculo.Margin = new Padding(3, 2, 3, 2);
            btnVehiculo.Name = "btnVehiculo";
            btnVehiculo.Size = new Size(140, 57);
            btnVehiculo.TabIndex = 1;
            btnVehiculo.Text = "Vehiculos";
            btnVehiculo.TextAlign = ContentAlignment.MiddleLeft;
            btnVehiculo.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnVehiculo.UseVisualStyleBackColor = true;
            btnVehiculo.Click += btnVehiculo_Click;
            // 
            // logo
            // 
            logo.Controls.Add(pic1);
            logo.Dock = DockStyle.Top;
            logo.Location = new Point(0, 0);
            logo.Margin = new Padding(3, 2, 3, 2);
            logo.Name = "logo";
            logo.Size = new Size(140, 108);
            logo.TabIndex = 0;
            // 
            // pic1
            // 
            pic1.Anchor = AnchorStyles.None;
            pic1.Image = Properties.Resources.coche;
            pic1.Location = new Point(0, 0);
            pic1.Margin = new Padding(3, 2, 3, 2);
            pic1.Name = "pic1";
            pic1.Size = new Size(140, 108);
            pic1.TabIndex = 0;
            pic1.TabStop = false;
            // 
            // btnActualizar
            // 
            btnActualizar.BackColor = Color.Indigo;
            btnActualizar.Cursor = Cursors.Hand;
            btnActualizar.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnActualizar.ForeColor = SystemColors.ButtonHighlight;
            btnActualizar.IconChar = FontAwesome.Sharp.IconChar.None;
            btnActualizar.IconColor = Color.Black;
            btnActualizar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnActualizar.Location = new Point(1052, 197);
            btnActualizar.Margin = new Padding(3, 2, 3, 2);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(204, 41);
            btnActualizar.TabIndex = 59;
            btnActualizar.Text = "ACTUALIZAR DATOS";
            btnActualizar.UseVisualStyleBackColor = false;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Gill Sans MT", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.DarkSlateBlue;
            label5.Location = new Point(541, 108);
            label5.Name = "label5";
            label5.Size = new Size(354, 67);
            label5.TabIndex = 58;
            label5.Text = "INVENTARIO";
            // 
            // txtFiltrar
            // 
            txtFiltrar.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtFiltrar.Location = new Point(360, 215);
            txtFiltrar.Margin = new Padding(3, 2, 3, 2);
            txtFiltrar.Name = "txtFiltrar";
            txtFiltrar.Size = new Size(291, 25);
            txtFiltrar.TabIndex = 53;
            txtFiltrar.TextChanged += txtFiltrar_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.SlateBlue;
            label2.Location = new Point(150, 220);
            label2.Name = "label2";
            label2.Size = new Size(189, 19);
            label2.TabIndex = 52;
            label2.Text = "DATOS DEL VEHICULO:";
            // 
            // dataVehiculo
            // 
            dataVehiculo.BackgroundColor = Color.LightSeaGreen;
            dataVehiculo.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataVehiculo.Location = new Point(150, 265);
            dataVehiculo.Margin = new Padding(3, 2, 3, 2);
            dataVehiculo.Name = "dataVehiculo";
            dataVehiculo.RowHeadersWidth = 51;
            dataVehiculo.Size = new Size(1106, 258);
            dataVehiculo.TabIndex = 51;
            // 
            // treeView2
            // 
            treeView2.BackColor = Color.DarkCyan;
            treeView2.Location = new Point(140, 0);
            treeView2.Margin = new Padding(3, 2, 3, 2);
            treeView2.Name = "treeView2";
            treeView2.Size = new Size(1135, 51);
            treeView2.TabIndex = 69;
            // 
            // iconButton1
            // 
            iconButton1.BackColor = Color.DarkCyan;
            iconButton1.FlatAppearance.BorderSize = 0;
            iconButton1.FlatStyle = FlatStyle.Flat;
            iconButton1.IconChar = FontAwesome.Sharp.IconChar.House;
            iconButton1.IconColor = Color.White;
            iconButton1.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButton1.Location = new Point(146, 9);
            iconButton1.Margin = new Padding(3, 2, 3, 2);
            iconButton1.Name = "iconButton1";
            iconButton1.Size = new Size(42, 41);
            iconButton1.TabIndex = 70;
            iconButton1.UseVisualStyleBackColor = false;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.DarkCyan;
            label6.Font = new Font("MS Reference Sans Serif", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = SystemColors.ButtonFace;
            label6.Location = new Point(194, 19);
            label6.Name = "label6";
            label6.Size = new Size(71, 24);
            label6.TabIndex = 71;
            label6.Text = "HOME";
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.BackColor = Color.DarkCyan;
            lblUsuario.Font = new Font("Nirmala UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUsuario.ForeColor = SystemColors.ButtonFace;
            lblUsuario.Location = new Point(971, 9);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(156, 17);
            lblUsuario.TabIndex = 72;
            lblUsuario.Text = "USER: ADMINISTRADOR";
            // 
            // lblDateTime
            // 
            lblDateTime.AutoSize = true;
            lblDateTime.BackColor = Color.DarkCyan;
            lblDateTime.Font = new Font("Nirmala UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDateTime.ForeColor = SystemColors.ButtonFace;
            lblDateTime.Location = new Point(971, 26);
            lblDateTime.Name = "lblDateTime";
            lblDateTime.Size = new Size(88, 17);
            lblDateTime.TabIndex = 78;
            lblDateTime.Text = "Fecha y Hora";
            // 
            // timer1
            // 
            timer1.Tick += timer1_Tick;
            // 
            // PrincipalAdministrador
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightCyan;
            ClientSize = new Size(1268, 599);
            Controls.Add(lblDateTime);
            Controls.Add(lblUsuario);
            Controls.Add(label6);
            Controls.Add(iconButton1);
            Controls.Add(treeView2);
            Controls.Add(btnActualizar);
            Controls.Add(label5);
            Controls.Add(txtFiltrar);
            Controls.Add(label2);
            Controls.Add(dataVehiculo);
            Controls.Add(panelMenu);
            Margin = new Padding(3, 2, 3, 2);
            Name = "PrincipalAdministrador";
            Text = "Principal Administrador";
            Load += PrincipalAdministrador_Load;
            panelMenu.ResumeLayout(false);
            panel2.ResumeLayout(false);
            logo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pic1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataVehiculo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Panel panelMenu;
        private FontAwesome.Sharp.IconButton btnVehiculo;
        private FontAwesome.Sharp.IconButton btnReporte;
        private FontAwesome.Sharp.IconButton btnUsuario;
        private FontAwesome.Sharp.IconButton btnCliente;
        private Panel logo;
        private PictureBox pic1;
        private Panel panel2;
        private FontAwesome.Sharp.IconButton btnCerrar;
        private FontAwesome.Sharp.IconButton btnProveedor;
        private FontAwesome.Sharp.IconButton btnVenta;
        private FontAwesome.Sharp.IconButton btnActualizar;
        private Label label5;
        private TextBox txtFiltrar;
        private Label label2;
        private DataGridView dataVehiculo;
        private FontAwesome.Sharp.IconButton btnModelo;
        private FontAwesome.Sharp.IconButton btnMarca;
        private TreeView treeView2;
        private FontAwesome.Sharp.IconButton iconButton1;
        private Label label6;
        private Label lblUsuario;
        private Label lblDateTime;
        private System.Windows.Forms.Timer timer1;
    }
}