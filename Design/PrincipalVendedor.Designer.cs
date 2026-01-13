namespace AutoNova_System.Design
{
    partial class PrincipalVendedor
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
            label3 = new Label();
            treeView2 = new TreeView();
            panelMenu = new Panel();
            panel3 = new Panel();
            btnCerrar = new FontAwesome.Sharp.IconButton();
            btnUsuario = new FontAwesome.Sharp.IconButton();
            iconButton4 = new FontAwesome.Sharp.IconButton();
            panel4 = new Panel();
            pic1 = new PictureBox();
            dataVehiculo = new DataGridView();
            txtFiltrar = new TextBox();
            label2 = new Label();
            label5 = new Label();
            btnActualizar = new FontAwesome.Sharp.IconButton();
            lblUsuario = new Label();
            lblDateTime = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            timer2 = new System.Windows.Forms.Timer(components);
            panelMenu.SuspendLayout();
            panel3.SuspendLayout();
            panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pic1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataVehiculo).BeginInit();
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
            iconButton2.Location = new Point(143, 9);
            iconButton2.Margin = new Padding(3, 2, 3, 2);
            iconButton2.Name = "iconButton2";
            iconButton2.Size = new Size(42, 41);
            iconButton2.TabIndex = 32;
            iconButton2.UseVisualStyleBackColor = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.DarkCyan;
            label3.Font = new Font("MS Reference Sans Serif", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ButtonFace;
            label3.Location = new Point(191, 19);
            label3.Name = "label3";
            label3.Size = new Size(71, 24);
            label3.TabIndex = 25;
            label3.Text = "HOME";
            // 
            // treeView2
            // 
            treeView2.BackColor = Color.DarkCyan;
            treeView2.Location = new Point(-2, 0);
            treeView2.Margin = new Padding(3, 2, 3, 2);
            treeView2.Name = "treeView2";
            treeView2.Size = new Size(1276, 51);
            treeView2.TabIndex = 23;
            // 
            // panelMenu
            // 
            panelMenu.BackColor = Color.Indigo;
            panelMenu.Controls.Add(panel3);
            panelMenu.Controls.Add(btnUsuario);
            panelMenu.Controls.Add(iconButton4);
            panelMenu.Controls.Add(panel4);
            panelMenu.Dock = DockStyle.Left;
            panelMenu.Location = new Point(0, 0);
            panelMenu.Margin = new Padding(3, 2, 3, 2);
            panelMenu.Name = "panelMenu";
            panelMenu.Size = new Size(137, 599);
            panelMenu.TabIndex = 33;
            // 
            // panel3
            // 
            panel3.Controls.Add(btnCerrar);
            panel3.Location = new Point(-2, 546);
            panel3.Margin = new Padding(3, 2, 3, 2);
            panel3.Name = "panel3";
            panel3.Size = new Size(139, 53);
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
            btnCerrar.Size = new Size(139, 53);
            btnCerrar.TabIndex = 6;
            btnCerrar.Text = "Cerrar Sesion";
            btnCerrar.TextAlign = ContentAlignment.MiddleLeft;
            btnCerrar.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnCerrar.UseVisualStyleBackColor = true;
            btnCerrar.Click += btnCerrar_Click;
            // 
            // btnUsuario
            // 
            btnUsuario.Cursor = Cursors.Hand;
            btnUsuario.Dock = DockStyle.Top;
            btnUsuario.FlatAppearance.BorderSize = 0;
            btnUsuario.FlatStyle = FlatStyle.Flat;
            btnUsuario.Font = new Font("Yu Gothic", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUsuario.ForeColor = SystemColors.ButtonHighlight;
            btnUsuario.IconChar = FontAwesome.Sharp.IconChar.CartPlus;
            btnUsuario.IconColor = Color.White;
            btnUsuario.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnUsuario.IconSize = 28;
            btnUsuario.ImageAlign = ContentAlignment.MiddleLeft;
            btnUsuario.Location = new Point(0, 155);
            btnUsuario.Margin = new Padding(3, 2, 3, 2);
            btnUsuario.Name = "btnUsuario";
            btnUsuario.Size = new Size(137, 56);
            btnUsuario.TabIndex = 3;
            btnUsuario.Text = "Venta";
            btnUsuario.TextAlign = ContentAlignment.MiddleLeft;
            btnUsuario.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnUsuario.UseVisualStyleBackColor = true;
            btnUsuario.Click += btnUsuario_Click;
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
            iconButton4.Size = new Size(137, 55);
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
            panel4.Size = new Size(137, 100);
            panel4.TabIndex = 0;
            // 
            // pic1
            // 
            pic1.Anchor = AnchorStyles.None;
            pic1.Image = Properties.Resources.coche;
            pic1.Location = new Point(5, -10);
            pic1.Margin = new Padding(3, 2, 3, 2);
            pic1.Name = "pic1";
            pic1.Size = new Size(132, 110);
            pic1.TabIndex = 0;
            pic1.TabStop = false;
            // 
            // dataVehiculo
            // 
            dataVehiculo.BackgroundColor = Color.LightSeaGreen;
            dataVehiculo.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataVehiculo.Location = new Point(163, 267);
            dataVehiculo.Margin = new Padding(3, 2, 3, 2);
            dataVehiculo.Name = "dataVehiculo";
            dataVehiculo.RowHeadersWidth = 51;
            dataVehiculo.Size = new Size(1082, 255);
            dataVehiculo.TabIndex = 34;
            // 
            // txtFiltrar
            // 
            txtFiltrar.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtFiltrar.Location = new Point(363, 217);
            txtFiltrar.Margin = new Padding(3, 2, 3, 2);
            txtFiltrar.Name = "txtFiltrar";
            txtFiltrar.Size = new Size(289, 25);
            txtFiltrar.TabIndex = 36;
            txtFiltrar.TextChanged += txtFiltrar_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.SlateBlue;
            label2.Location = new Point(163, 222);
            label2.Name = "label2";
            label2.Size = new Size(189, 19);
            label2.TabIndex = 35;
            label2.Text = "DATOS DEL VEHICULO:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Gill Sans MT", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.DarkSlateBlue;
            label5.Location = new Point(534, 115);
            label5.Name = "label5";
            label5.Size = new Size(354, 67);
            label5.TabIndex = 41;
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
            btnActualizar.Location = new Point(1041, 200);
            btnActualizar.Margin = new Padding(3, 2, 3, 2);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(204, 41);
            btnActualizar.TabIndex = 42;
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
            lblUsuario.Location = new Point(992, 9);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(114, 17);
            lblUsuario.TabIndex = 76;
            lblUsuario.Text = "USER:VENDEDOR";
            // 
            // lblDateTime
            // 
            lblDateTime.AutoSize = true;
            lblDateTime.BackColor = Color.DarkCyan;
            lblDateTime.Font = new Font("Nirmala UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDateTime.ForeColor = SystemColors.ButtonFace;
            lblDateTime.Location = new Point(992, 26);
            lblDateTime.Name = "lblDateTime";
            lblDateTime.Size = new Size(88, 17);
            lblDateTime.TabIndex = 77;
            lblDateTime.Text = "Fecha y Hora";
            // 
            // timer1
            // 
            timer1.Tick += timer1_Tick;
            // 
            // PrincipalVendedor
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
            Controls.Add(dataVehiculo);
            Controls.Add(panelMenu);
            Controls.Add(iconButton2);
            Controls.Add(label3);
            Controls.Add(treeView2);
            Margin = new Padding(3, 2, 3, 2);
            Name = "PrincipalVendedor";
            Text = "Principal Vendedor";
            Load += PrincipalVendedor_Load;
            panelMenu.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pic1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataVehiculo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private FontAwesome.Sharp.IconButton iconButton2;
        private Label label3;
        private TreeView treeView2;
        private Panel panelMenu;
        private Panel panel3;
        private FontAwesome.Sharp.IconButton btnCerrar;
        private FontAwesome.Sharp.IconButton btnUsuario;
        private FontAwesome.Sharp.IconButton iconButton4;
        private Panel panel4;
        private PictureBox pic1;
        private DataGridView dataVehiculo;
        private TextBox txtFiltrar;
        private Label label2;
        private Label label5;
        private FontAwesome.Sharp.IconButton btnActualizar;
        private Label lblUsuario;
        private Label lblDateTime;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Timer timer2;
    }
}