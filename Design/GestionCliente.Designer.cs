namespace AutoNova_System.Design
{
    partial class GestionCliente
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
            groupBox1 = new GroupBox();
            txtDui = new TextBox();
            label9 = new Label();
            label6 = new Label();
            txtDireccionCliente = new TextBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            txtTelefonoCliente = new TextBox();
            txtNombreCliente = new TextBox();
            txtCorreoCliente = new TextBox();
            txtApellidoCliente = new TextBox();
            txtIdCliente = new TextBox();
            groupBox4 = new GroupBox();
            dataCliente = new DataGridView();
            btnActualizar = new FontAwesome.Sharp.IconButton();
            groupBox2 = new GroupBox();
            reporteCliente = new FontAwesome.Sharp.IconButton();
            btnFinalizar = new FontAwesome.Sharp.IconButton();
            btnEliminar = new FontAwesome.Sharp.IconButton();
            btnEditar = new FontAwesome.Sharp.IconButton();
            btnAgregar = new FontAwesome.Sharp.IconButton();
            groupBox3 = new GroupBox();
            txtFiltrar = new TextBox();
            label8 = new Label();
            groupBox1.SuspendLayout();
            groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataCliente).BeginInit();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtDui);
            groupBox1.Controls.Add(label9);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(txtDireccionCliente);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(txtTelefonoCliente);
            groupBox1.Controls.Add(txtNombreCliente);
            groupBox1.Controls.Add(txtCorreoCliente);
            groupBox1.Controls.Add(txtApellidoCliente);
            groupBox1.Controls.Add(txtIdCliente);
            groupBox1.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox1.ForeColor = Color.DarkSlateGray;
            groupBox1.Location = new Point(12, 20);
            groupBox1.Margin = new Padding(3, 2, 3, 2);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 2, 3, 2);
            groupBox1.Size = new Size(886, 258);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Datos del Cliente";
            // 
            // txtDui
            // 
            txtDui.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDui.Location = new Point(586, 41);
            txtDui.Margin = new Padding(3, 2, 3, 2);
            txtDui.Name = "txtDui";
            txtDui.Size = new Size(120, 25);
            txtDui.TabIndex = 14;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.Indigo;
            label9.Location = new Point(476, 51);
            label9.Name = "label9";
            label9.Size = new Size(43, 19);
            label9.TabIndex = 13;
            label9.Text = "DUI:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.Indigo;
            label6.Location = new Point(39, 211);
            label6.Name = "label6";
            label6.Size = new Size(106, 19);
            label6.TabIndex = 12;
            label6.Text = "DIRECCION:";
            // 
            // txtDireccionCliente
            // 
            txtDireccionCliente.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDireccionCliente.Location = new Point(164, 202);
            txtDireccionCliente.Margin = new Padding(3, 2, 3, 2);
            txtDireccionCliente.Name = "txtDireccionCliente";
            txtDireccionCliente.Size = new Size(207, 25);
            txtDireccionCliente.TabIndex = 11;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.Indigo;
            label5.Location = new Point(40, 97);
            label5.Name = "label5";
            label5.Size = new Size(87, 19);
            label5.TabIndex = 10;
            label5.Text = "NOMBRE:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.Indigo;
            label4.Location = new Point(475, 103);
            label4.Name = "label4";
            label4.Size = new Size(94, 19);
            label4.TabIndex = 9;
            label4.Text = "APELLIDO:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Indigo;
            label3.Location = new Point(476, 153);
            label3.Name = "label3";
            label3.Size = new Size(83, 19);
            label3.TabIndex = 8;
            label3.Text = "CORREO:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Indigo;
            label2.Location = new Point(40, 152);
            label2.Name = "label2";
            label2.Size = new Size(99, 19);
            label2.TabIndex = 7;
            label2.Text = "TELEFONO:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Indigo;
            label1.Location = new Point(39, 49);
            label1.Name = "label1";
            label1.Size = new Size(32, 19);
            label1.TabIndex = 6;
            label1.Text = "ID:";
            // 
            // txtTelefonoCliente
            // 
            txtTelefonoCliente.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTelefonoCliente.Location = new Point(164, 146);
            txtTelefonoCliente.Margin = new Padding(3, 2, 3, 2);
            txtTelefonoCliente.Name = "txtTelefonoCliente";
            txtTelefonoCliente.Size = new Size(207, 25);
            txtTelefonoCliente.TabIndex = 5;
            // 
            // txtNombreCliente
            // 
            txtNombreCliente.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNombreCliente.Location = new Point(164, 88);
            txtNombreCliente.Margin = new Padding(3, 2, 3, 2);
            txtNombreCliente.Name = "txtNombreCliente";
            txtNombreCliente.Size = new Size(202, 25);
            txtNombreCliente.TabIndex = 4;
            // 
            // txtCorreoCliente
            // 
            txtCorreoCliente.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCorreoCliente.Location = new Point(586, 143);
            txtCorreoCliente.Margin = new Padding(3, 2, 3, 2);
            txtCorreoCliente.Name = "txtCorreoCliente";
            txtCorreoCliente.Size = new Size(207, 25);
            txtCorreoCliente.TabIndex = 2;
            // 
            // txtApellidoCliente
            // 
            txtApellidoCliente.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtApellidoCliente.Location = new Point(586, 93);
            txtApellidoCliente.Margin = new Padding(3, 2, 3, 2);
            txtApellidoCliente.Name = "txtApellidoCliente";
            txtApellidoCliente.Size = new Size(207, 25);
            txtApellidoCliente.TabIndex = 1;
            // 
            // txtIdCliente
            // 
            txtIdCliente.Enabled = false;
            txtIdCliente.Font = new Font("Times New Roman", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtIdCliente.Location = new Point(164, 40);
            txtIdCliente.Margin = new Padding(3, 2, 3, 2);
            txtIdCliente.Name = "txtIdCliente";
            txtIdCliente.Size = new Size(94, 25);
            txtIdCliente.TabIndex = 0;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(dataCliente);
            groupBox4.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox4.ForeColor = Color.DarkSlateGray;
            groupBox4.Location = new Point(12, 350);
            groupBox4.Margin = new Padding(3, 2, 3, 2);
            groupBox4.Name = "groupBox4";
            groupBox4.Padding = new Padding(3, 2, 3, 2);
            groupBox4.Size = new Size(1190, 231);
            groupBox4.TabIndex = 1;
            groupBox4.TabStop = false;
            groupBox4.Text = "Tabla Clientes";
            // 
            // dataCliente
            // 
            dataCliente.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataCliente.BackgroundColor = Color.Indigo;
            dataCliente.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataCliente.Location = new Point(6, 41);
            dataCliente.Margin = new Padding(3, 2, 3, 2);
            dataCliente.Name = "dataCliente";
            dataCliente.RowHeadersWidth = 51;
            dataCliente.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataCliente.Size = new Size(1178, 162);
            dataCliente.TabIndex = 0;
            dataCliente.SelectionChanged += dataCliente_SelectionChanged;
            // 
            // btnActualizar
            // 
            btnActualizar.BackColor = Color.SlateBlue;
            btnActualizar.Cursor = Cursors.Hand;
            btnActualizar.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnActualizar.ForeColor = SystemColors.ButtonHighlight;
            btnActualizar.IconChar = FontAwesome.Sharp.IconChar.None;
            btnActualizar.IconColor = Color.Black;
            btnActualizar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnActualizar.Location = new Point(966, 19);
            btnActualizar.Margin = new Padding(3, 2, 3, 2);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(195, 33);
            btnActualizar.TabIndex = 18;
            btnActualizar.Text = "ACTUALIZAR DATOS";
            btnActualizar.UseVisualStyleBackColor = false;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(reporteCliente);
            groupBox2.Controls.Add(btnFinalizar);
            groupBox2.Controls.Add(btnEliminar);
            groupBox2.Controls.Add(btnEditar);
            groupBox2.Controls.Add(btnAgregar);
            groupBox2.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox2.ForeColor = Color.DarkSlateGray;
            groupBox2.Location = new Point(947, 20);
            groupBox2.Margin = new Padding(3, 2, 3, 2);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(3, 2, 3, 2);
            groupBox2.Size = new Size(255, 258);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Operaciones";
            // 
            // reporteCliente
            // 
            reporteCliente.BackColor = Color.LightSeaGreen;
            reporteCliente.Cursor = Cursors.Hand;
            reporteCliente.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            reporteCliente.ForeColor = SystemColors.ButtonHighlight;
            reporteCliente.IconChar = FontAwesome.Sharp.IconChar.None;
            reporteCliente.IconColor = Color.Black;
            reporteCliente.IconFont = FontAwesome.Sharp.IconFont.Auto;
            reporteCliente.Location = new Point(68, 157);
            reporteCliente.Margin = new Padding(3, 2, 3, 2);
            reporteCliente.Name = "reporteCliente";
            reporteCliente.Size = new Size(131, 41);
            reporteCliente.TabIndex = 4;
            reporteCliente.Text = "REPORTE";
            reporteCliente.UseVisualStyleBackColor = false;
            reporteCliente.Click += reporteCliente_Click;
            // 
            // btnFinalizar
            // 
            btnFinalizar.BackColor = Color.LightSeaGreen;
            btnFinalizar.Cursor = Cursors.Hand;
            btnFinalizar.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnFinalizar.ForeColor = SystemColors.ButtonHighlight;
            btnFinalizar.IconChar = FontAwesome.Sharp.IconChar.None;
            btnFinalizar.IconColor = Color.Black;
            btnFinalizar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnFinalizar.Location = new Point(68, 202);
            btnFinalizar.Margin = new Padding(3, 2, 3, 2);
            btnFinalizar.Name = "btnFinalizar";
            btnFinalizar.Size = new Size(131, 41);
            btnFinalizar.TabIndex = 3;
            btnFinalizar.Text = "FINALIZAR";
            btnFinalizar.UseVisualStyleBackColor = false;
            btnFinalizar.Click += btnFinalizar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.LightSeaGreen;
            btnEliminar.Cursor = Cursors.Hand;
            btnEliminar.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEliminar.ForeColor = SystemColors.ButtonHighlight;
            btnEliminar.IconChar = FontAwesome.Sharp.IconChar.None;
            btnEliminar.IconColor = Color.Black;
            btnEliminar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnEliminar.Location = new Point(68, 112);
            btnEliminar.Margin = new Padding(3, 2, 3, 2);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(131, 41);
            btnEliminar.TabIndex = 2;
            btnEliminar.Text = "ELIMINAR";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnEditar
            // 
            btnEditar.BackColor = Color.LightSeaGreen;
            btnEditar.Cursor = Cursors.Hand;
            btnEditar.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEditar.ForeColor = SystemColors.ButtonHighlight;
            btnEditar.IconChar = FontAwesome.Sharp.IconChar.None;
            btnEditar.IconColor = Color.Black;
            btnEditar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnEditar.Location = new Point(68, 67);
            btnEditar.Margin = new Padding(3, 2, 3, 2);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(131, 41);
            btnEditar.TabIndex = 1;
            btnEditar.Text = "MODIFICAR";
            btnEditar.UseVisualStyleBackColor = false;
            btnEditar.Click += btnEditar_Click;
            // 
            // btnAgregar
            // 
            btnAgregar.BackColor = Color.LightSeaGreen;
            btnAgregar.Cursor = Cursors.Hand;
            btnAgregar.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAgregar.ForeColor = SystemColors.ButtonHighlight;
            btnAgregar.IconChar = FontAwesome.Sharp.IconChar.None;
            btnAgregar.IconColor = Color.Black;
            btnAgregar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnAgregar.Location = new Point(68, 22);
            btnAgregar.Margin = new Padding(3, 2, 3, 2);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(131, 41);
            btnAgregar.TabIndex = 0;
            btnAgregar.Text = "AGREGAR";
            btnAgregar.UseVisualStyleBackColor = false;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(btnActualizar);
            groupBox3.Controls.Add(txtFiltrar);
            groupBox3.Controls.Add(label8);
            groupBox3.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox3.ForeColor = Color.DarkSlateGray;
            groupBox3.Location = new Point(12, 282);
            groupBox3.Margin = new Padding(3, 2, 3, 2);
            groupBox3.Name = "groupBox3";
            groupBox3.Padding = new Padding(3, 2, 3, 2);
            groupBox3.Size = new Size(1190, 64);
            groupBox3.TabIndex = 5;
            groupBox3.TabStop = false;
            groupBox3.Text = "Filtrar Datos";
            // 
            // txtFiltrar
            // 
            txtFiltrar.Location = new Point(230, 27);
            txtFiltrar.Margin = new Padding(3, 2, 3, 2);
            txtFiltrar.Name = "txtFiltrar";
            txtFiltrar.Size = new Size(260, 25);
            txtFiltrar.TabIndex = 27;
            txtFiltrar.TextChanged += txtFiltrar_TextChanged;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Times New Roman", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.SlateBlue;
            label8.Location = new Point(40, 32);
            label8.Name = "label8";
            label8.Size = new Size(170, 17);
            label8.TabIndex = 26;
            label8.Text = "DATOS DEL CLIENTE:";
            // 
            // GestionCliente
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightCyan;
            ClientSize = new Size(1214, 599);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox4);
            Controls.Add(groupBox1);
            Margin = new Padding(3, 2, 3, 2);
            Name = "GestionCliente";
            Text = "GestionClientes";
            Load += GestionCliente_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataCliente).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private GroupBox groupBox4;
        private GroupBox groupBox2;
        private DataGridView dataCliente;
        private TextBox txtNombreCliente;
        private TextBox txtCorreoCliente;
        private TextBox txtApellidoCliente;
        private TextBox txtIdCliente;
        private TextBox txtTelefonoCliente;
        private FontAwesome.Sharp.IconButton btnFinalizar;
        private FontAwesome.Sharp.IconButton btnEliminar;
        private FontAwesome.Sharp.IconButton btnEditar;
        private FontAwesome.Sharp.IconButton btnAgregar;
        private Label label1;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label6;
        private TextBox txtDireccionCliente;
        private FontAwesome.Sharp.IconButton btnActualizar;
        private GroupBox groupBox3;
        private TextBox txtFiltrar;
        private Label label8;
        private TextBox txtDui;
        private Label label9;
        private FontAwesome.Sharp.IconButton reporteCliente;
    }
}