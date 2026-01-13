namespace AutoNova_System.Design
{
    partial class PrincipalGerente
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
            iconButton2 = new FontAwesome.Sharp.IconButton();
            dataVehiculo = new DataGridView();
            label3 = new Label();
            treeView2 = new TreeView();
            panelMenu = new Panel();
            panel3 = new Panel();
            btnCerrar = new FontAwesome.Sharp.IconButton();
            btnReporte = new FontAwesome.Sharp.IconButton();
            btnVenta = new FontAwesome.Sharp.IconButton();
            iconButton4 = new FontAwesome.Sharp.IconButton();
            panel4 = new Panel();
            pic1 = new PictureBox();
            txtFiltrar = new TextBox();
            label2 = new Label();
            label5 = new Label();
            btnActualizar = new FontAwesome.Sharp.IconButton();
            lblUsuario = new Label();
            lblDateTime = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)dataVehiculo).BeginInit();
            panelMenu.SuspendLayout();
            panel3.SuspendLayout();
            panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pic1).BeginInit();
            SuspendLayout();
            // 
            // iconButton2
            // 
            iconButton2.BackColor = Color.DarkCyan;
            iconButton2.FlatAppearance.BorderSize = 0;
            iconButton2.FlatStyle = FlatStyle.Flat;
            iconButton2.IconChar = FontAwesome.Sharp.IconChar.House;
            iconButton2.IconColor = Color.White;
            iconButton2.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButton2.Location = new Point(146, 9);
            iconButton2.Margin = new Padding(3, 2, 3, 2);
            iconButton2.Name = "iconButton2";
            iconButton2.Size = new Size(42, 42);
            iconButton2.TabIndex = 22;
            iconButton2.UseVisualStyleBackColor = false;
            // 
            // dataVehiculo
            // 
            dataVehiculo.BackgroundColor = Color.LightSeaGreen;
            dataVehiculo.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataVehiculo.Location = new Point(162, 267);
            dataVehiculo.Margin = new Padding(3, 2, 3, 2);
            dataVehiculo.Name = "dataVehiculo";
            dataVehiculo.RowHeadersWidth = 51;
            dataVehiculo.Size = new Size(1081, 250);
            dataVehiculo.TabIndex = 17;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.DarkCyan;
            label3.Font = new Font("MS Reference Sans Serif", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ButtonFace;
            label3.Location = new Point(194, 19);
            label3.Name = "label3";
            label3.Size = new Size(71, 24);
            label3.TabIndex = 15;
            label3.Text = "HOME";
            // 
            // treeView2
            // 
            treeView2.BackColor = Color.DarkCyan;
            treeView2.ForeColor = SystemColors.WindowText;
            treeView2.Location = new Point(3, 0);
            treeView2.Margin = new Padding(3, 2, 3, 2);
            treeView2.Name = "treeView2";
            treeView2.Size = new Size(1268, 51);
            treeView2.TabIndex = 13;
            // 
            // panelMenu
            // 
            panelMenu.BackColor = Color.Indigo;
            panelMenu.Controls.Add(panel3);
            panelMenu.Controls.Add(btnReporte);
            panelMenu.Controls.Add(btnVenta);
            panelMenu.Controls.Add(iconButton4);
            panelMenu.Controls.Add(panel4);
            panelMenu.Dock = DockStyle.Left;
            panelMenu.Location = new Point(0, 0);
            panelMenu.Margin = new Padding(3, 2, 3, 2);
            panelMenu.Name = "panelMenu";
            panelMenu.Size = new Size(140, 599);
            panelMenu.TabIndex = 23;
            // 
            // panel3
            // 
            panel3.Controls.Add(btnCerrar);
            panel3.Location = new Point(-2, 545);
            panel3.Margin = new Padding(3, 2, 3, 2);
            panel3.Name = "panel3";
            panel3.Size = new Size(160, 54);
            panel3.TabIndex = 5;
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
            btnCerrar.Size = new Size(160, 54);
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
            btnReporte.Location = new Point(0, 213);
            btnReporte.Margin = new Padding(3, 2, 3, 2);
            btnReporte.Name = "btnReporte";
            btnReporte.Size = new Size(140, 57);
            btnReporte.TabIndex = 4;
            btnReporte.Text = "Reportes";
            btnReporte.TextAlign = ContentAlignment.MiddleLeft;
            btnReporte.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnReporte.UseVisualStyleBackColor = true;
            btnReporte.Click += btnReporte_Click;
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
            btnVenta.Location = new Point(0, 155);
            btnVenta.Margin = new Padding(3, 2, 3, 2);
            btnVenta.Name = "btnVenta";
            btnVenta.Size = new Size(140, 58);
            btnVenta.TabIndex = 3;
            btnVenta.Text = "Venta";
            btnVenta.TextAlign = ContentAlignment.MiddleLeft;
            btnVenta.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnVenta.UseVisualStyleBackColor = true;
            btnVenta.Click += btnUsuario_Click;
            // 
            // iconButton4
            // 
            iconButton4.Cursor = Cursors.Hand;
            iconButton4.Dock = DockStyle.Top;
            iconButton4.FlatAppearance.BorderSize = 0;
            iconButton4.FlatStyle = FlatStyle.Flat;
            iconButton4.Font = new Font("Yu Gothic", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            iconButton4.ForeColor = SystemColors.ButtonHighlight;
            iconButton4.IconChar = FontAwesome.Sharp.IconChar.PersonCirclePlus;
            iconButton4.IconColor = Color.White;
            iconButton4.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButton4.IconSize = 32;
            iconButton4.ImageAlign = ContentAlignment.MiddleLeft;
            iconButton4.Location = new Point(0, 100);
            iconButton4.Margin = new Padding(3, 2, 3, 2);
            iconButton4.Name = "iconButton4";
            iconButton4.Size = new Size(140, 55);
            iconButton4.TabIndex = 2;
            iconButton4.Text = "Clientes";
            iconButton4.TextAlign = ContentAlignment.MiddleLeft;
            iconButton4.TextImageRelation = TextImageRelation.ImageBeforeText;
            iconButton4.UseVisualStyleBackColor = true;
            iconButton4.Click += iconButton4_Click;
            // 
            // panel4
            // 
            panel4.Controls.Add(pic1);
            panel4.Dock = DockStyle.Top;
            panel4.Location = new Point(0, 0);
            panel4.Margin = new Padding(3, 2, 3, 2);
            panel4.Name = "panel4";
            panel4.Size = new Size(140, 100);
            panel4.TabIndex = 0;
            // 
            // pic1
            // 
            pic1.Anchor = AnchorStyles.None;
            pic1.Image = Properties.Resources.coche;
            pic1.Location = new Point(3, -12);
            pic1.Margin = new Padding(3, 2, 3, 2);
            pic1.Name = "pic1";
            pic1.Size = new Size(143, 137);
            pic1.TabIndex = 0;
            pic1.TabStop = false;
            // 
            // txtFiltrar
            // 
            txtFiltrar.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtFiltrar.Location = new Point(378, 220);
            txtFiltrar.Margin = new Padding(3, 2, 3, 2);
            txtFiltrar.Name = "txtFiltrar";
            txtFiltrar.Size = new Size(293, 25);
            txtFiltrar.TabIndex = 33;
            txtFiltrar.TextChanged += txtFiltrar_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.SlateBlue;
            label2.Location = new Point(162, 224);
            label2.Name = "label2";
            label2.Size = new Size(189, 19);
            label2.TabIndex = 32;
            label2.Text = "DATOS DEL VEHICULO:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Gill Sans MT", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.DarkSlateBlue;
            label5.Location = new Point(542, 116);
            label5.Name = "label5";
            label5.Size = new Size(354, 67);
            label5.TabIndex = 38;
            label5.Text = "INVENTARIO";
            // 
            // btnActualizar
            // 
            btnActualizar.BackColor = Color.Indigo;
            btnActualizar.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnActualizar.ForeColor = SystemColors.ButtonHighlight;
            btnActualizar.IconChar = FontAwesome.Sharp.IconChar.None;
            btnActualizar.IconColor = Color.Black;
            btnActualizar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnActualizar.Location = new Point(1039, 209);
            btnActualizar.Margin = new Padding(3, 2, 3, 2);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(204, 41);
            btnActualizar.TabIndex = 39;
            btnActualizar.Text = "ACTUALIZAR DATOS";
            btnActualizar.UseVisualStyleBackColor = false;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.BackColor = Color.DarkCyan;
            lblUsuario.Font = new Font("Nirmala UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUsuario.ForeColor = SystemColors.ButtonFace;
            lblUsuario.Location = new Point(1007, 9);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(103, 17);
            lblUsuario.TabIndex = 74;
            lblUsuario.Text = "USER: GERENTE";
            // 
            // lblDateTime
            // 
            lblDateTime.AutoSize = true;
            lblDateTime.BackColor = Color.DarkCyan;
            lblDateTime.Font = new Font("Nirmala UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDateTime.ForeColor = SystemColors.ButtonFace;
            lblDateTime.Location = new Point(1007, 26);
            lblDateTime.Name = "lblDateTime";
            lblDateTime.Size = new Size(88, 17);
            lblDateTime.TabIndex = 78;
            lblDateTime.Text = "Fecha y Hora";
            // 
            // timer1
            // 
            timer1.Tick += timer1_Tick;
            // 
            // PrincipalGerente
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightCyan;
            ClientSize = new Size(1268, 599);
            Controls.Add(lblDateTime);
            Controls.Add(lblUsuario);
            Controls.Add(btnActualizar);
            Controls.Add(label5);
            Controls.Add(txtFiltrar);
            Controls.Add(label2);
            Controls.Add(panelMenu);
            Controls.Add(iconButton2);
            Controls.Add(dataVehiculo);
            Controls.Add(label3);
            Controls.Add(treeView2);
            Margin = new Padding(3, 2, 3, 2);
            Name = "PrincipalGerente";
            Text = "Principal Gerente";
            Load += PrincipalGerente_Load;
            ((System.ComponentModel.ISupportInitialize)dataVehiculo).EndInit();
            panelMenu.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pic1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private FontAwesome.Sharp.IconButton iconButton2;
        private DataGridView dataVehiculo;
        private Label label3;
        private TreeView treeView2;
        private Panel panelMenu;
        private Panel panel3;
        private FontAwesome.Sharp.IconButton btnCerrar;
        private FontAwesome.Sharp.IconButton btnReporte;
        private FontAwesome.Sharp.IconButton btnVenta;
        private FontAwesome.Sharp.IconButton iconButton4;
        private Panel panel4;
        private PictureBox pic1;
        private TextBox txtFiltrar;
        private Label label2;
        private Label label5;
        private FontAwesome.Sharp.IconButton btnActualizar;
        private Label lblUsuario;
        private Label lblDateTime;
        private System.Windows.Forms.Timer timer1;
    }
}