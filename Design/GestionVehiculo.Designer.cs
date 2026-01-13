namespace AutoNova_System.Design
{
    partial class GestionVehiculo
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
            groupBox2 = new GroupBox();
            reporteVehiculo = new FontAwesome.Sharp.IconButton();
            btnFinalizar = new FontAwesome.Sharp.IconButton();
            btnEliminar = new FontAwesome.Sharp.IconButton();
            btnEditar = new FontAwesome.Sharp.IconButton();
            btnAgregar = new FontAwesome.Sharp.IconButton();
            label3 = new Label();
            groupBox3 = new GroupBox();
            btnActualizar = new FontAwesome.Sharp.IconButton();
            txtFiltrar = new TextBox();
            label8 = new Label();
            groupBox4 = new GroupBox();
            dataVehiculo = new DataGridView();
            groupBox1 = new GroupBox();
            label13 = new Label();
            cmbTransmision = new ComboBox();
            label12 = new Label();
            label11 = new Label();
            cmbTipo = new ComboBox();
            cmbProveedor = new ComboBox();
            label10 = new Label();
            cmbMarca = new ComboBox();
            label5 = new Label();
            cmbModelo = new ComboBox();
            label2 = new Label();
            label1 = new Label();
            txtPrecio = new TextBox();
            txtColor = new TextBox();
            label9 = new Label();
            txtVin = new TextBox();
            txtYear = new TextBox();
            txtIdVehiculo = new TextBox();
            label4 = new Label();
            label6 = new Label();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataVehiculo).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(reporteVehiculo);
            groupBox2.Controls.Add(btnFinalizar);
            groupBox2.Controls.Add(btnEliminar);
            groupBox2.Controls.Add(btnEditar);
            groupBox2.Controls.Add(btnAgregar);
            groupBox2.Controls.Add(label3);
            groupBox2.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox2.ForeColor = Color.DarkSlateGray;
            groupBox2.Location = new Point(981, 22);
            groupBox2.Margin = new Padding(3, 2, 3, 2);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(3, 2, 3, 2);
            groupBox2.Size = new Size(221, 265);
            groupBox2.TabIndex = 11;
            groupBox2.TabStop = false;
            groupBox2.Text = "Operaciones";
            // 
            // reporteVehiculo
            // 
            reporteVehiculo.BackColor = Color.LightSeaGreen;
            reporteVehiculo.Cursor = Cursors.Hand;
            reporteVehiculo.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            reporteVehiculo.ForeColor = SystemColors.ButtonHighlight;
            reporteVehiculo.IconChar = FontAwesome.Sharp.IconChar.None;
            reporteVehiculo.IconColor = Color.Black;
            reporteVehiculo.IconFont = FontAwesome.Sharp.IconFont.Auto;
            reporteVehiculo.Location = new Point(47, 166);
            reporteVehiculo.Margin = new Padding(3, 2, 3, 2);
            reporteVehiculo.Name = "reporteVehiculo";
            reporteVehiculo.Size = new Size(131, 41);
            reporteVehiculo.TabIndex = 4;
            reporteVehiculo.Text = "REPORTE";
            reporteVehiculo.UseVisualStyleBackColor = false;
            reporteVehiculo.Click += reporteVehiculo_Click;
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
            btnFinalizar.Location = new Point(47, 211);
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
            btnEliminar.Location = new Point(47, 121);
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
            btnEditar.Location = new Point(47, 76);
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
            btnAgregar.Location = new Point(47, 31);
            btnAgregar.Margin = new Padding(3, 2, 3, 2);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(131, 41);
            btnAgregar.TabIndex = 0;
            btnAgregar.Text = "AGREGAR";
            btnAgregar.UseVisualStyleBackColor = false;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.Indigo;
            label3.Location = new Point(-151, 4);
            label3.Name = "label3";
            label3.Size = new Size(60, 17);
            label3.TabIndex = 8;
            label3.Text = "STOCK:";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(btnActualizar);
            groupBox3.Controls.Add(txtFiltrar);
            groupBox3.Controls.Add(label8);
            groupBox3.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox3.ForeColor = Color.DarkSlateGray;
            groupBox3.Location = new Point(12, 291);
            groupBox3.Margin = new Padding(3, 2, 3, 2);
            groupBox3.Name = "groupBox3";
            groupBox3.Padding = new Padding(3, 2, 3, 2);
            groupBox3.Size = new Size(1190, 64);
            groupBox3.TabIndex = 12;
            groupBox3.TabStop = false;
            groupBox3.Text = "Filtrar Datos";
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
            btnActualizar.Location = new Point(979, 18);
            btnActualizar.Margin = new Padding(3, 2, 3, 2);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(195, 33);
            btnActualizar.TabIndex = 18;
            btnActualizar.Text = "ACTUALIZAR DATOS";
            btnActualizar.UseVisualStyleBackColor = false;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // txtFiltrar
            // 
            txtFiltrar.Location = new Point(253, 24);
            txtFiltrar.Margin = new Padding(3, 2, 3, 2);
            txtFiltrar.Name = "txtFiltrar";
            txtFiltrar.Size = new Size(304, 25);
            txtFiltrar.TabIndex = 27;
            txtFiltrar.TextChanged += txtFiltrar_TextChanged;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Times New Roman", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.SlateBlue;
            label8.Location = new Point(43, 33);
            label8.Name = "label8";
            label8.Size = new Size(184, 17);
            label8.TabIndex = 26;
            label8.Text = "DATOS DEL VEHICULO:";
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(dataVehiculo);
            groupBox4.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox4.ForeColor = Color.DarkSlateGray;
            groupBox4.Location = new Point(12, 359);
            groupBox4.Margin = new Padding(3, 2, 3, 2);
            groupBox4.Name = "groupBox4";
            groupBox4.Padding = new Padding(3, 2, 3, 2);
            groupBox4.Size = new Size(1190, 229);
            groupBox4.TabIndex = 13;
            groupBox4.TabStop = false;
            groupBox4.Text = "Tabla Vehiculos";
            // 
            // dataVehiculo
            // 
            dataVehiculo.BackgroundColor = Color.Indigo;
            dataVehiculo.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataVehiculo.Location = new Point(6, 32);
            dataVehiculo.Margin = new Padding(3, 2, 3, 2);
            dataVehiculo.Name = "dataVehiculo";
            dataVehiculo.RowHeadersWidth = 51;
            dataVehiculo.Size = new Size(1178, 178);
            dataVehiculo.TabIndex = 0;
            dataVehiculo.SelectionChanged += dataVehiculo_SelectionChanged;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label13);
            groupBox1.Controls.Add(cmbTransmision);
            groupBox1.Controls.Add(label12);
            groupBox1.Controls.Add(label11);
            groupBox1.Controls.Add(cmbTipo);
            groupBox1.Controls.Add(cmbProveedor);
            groupBox1.Controls.Add(label10);
            groupBox1.Controls.Add(cmbMarca);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(cmbModelo);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(txtPrecio);
            groupBox1.Controls.Add(txtColor);
            groupBox1.Controls.Add(label9);
            groupBox1.Controls.Add(txtVin);
            groupBox1.Controls.Add(txtYear);
            groupBox1.Controls.Add(txtIdVehiculo);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label6);
            groupBox1.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox1.ForeColor = Color.DarkSlateGray;
            groupBox1.Location = new Point(12, 22);
            groupBox1.Margin = new Padding(3, 2, 3, 2);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 2, 3, 2);
            groupBox1.Size = new Size(889, 265);
            groupBox1.TabIndex = 10;
            groupBox1.TabStop = false;
            groupBox1.Text = "Datos del Vehiculo";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label13.ForeColor = Color.Indigo;
            label13.Location = new Point(482, 72);
            label13.Name = "label13";
            label13.Size = new Size(129, 19);
            label13.TabIndex = 26;
            label13.Text = "TRANSMISION:";
            // 
            // cmbTransmision
            // 
            cmbTransmision.DropDownHeight = 150;
            cmbTransmision.DropDownWidth = 100;
            cmbTransmision.FormattingEnabled = true;
            cmbTransmision.IntegralHeight = false;
            cmbTransmision.Location = new Point(636, 66);
            cmbTransmision.Name = "cmbTransmision";
            cmbTransmision.Size = new Size(169, 25);
            cmbTransmision.TabIndex = 25;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.ForeColor = Color.Indigo;
            label12.Location = new Point(40, 74);
            label12.Name = "label12";
            label12.Size = new Size(43, 19);
            label12.TabIndex = 24;
            label12.Text = "VIN:";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.ForeColor = Color.Indigo;
            label11.Location = new Point(482, 29);
            label11.Name = "label11";
            label11.Size = new Size(51, 19);
            label11.TabIndex = 23;
            label11.Text = "TIPO:";
            // 
            // cmbTipo
            // 
            cmbTipo.DropDownHeight = 150;
            cmbTipo.DropDownWidth = 150;
            cmbTipo.FormattingEnabled = true;
            cmbTipo.IntegralHeight = false;
            cmbTipo.Location = new Point(636, 23);
            cmbTipo.Name = "cmbTipo";
            cmbTipo.Size = new Size(169, 25);
            cmbTipo.TabIndex = 22;
            // 
            // cmbProveedor
            // 
            cmbProveedor.DropDownHeight = 150;
            cmbProveedor.DropDownWidth = 100;
            cmbProveedor.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbProveedor.FormattingEnabled = true;
            cmbProveedor.IntegralHeight = false;
            cmbProveedor.Location = new Point(636, 220);
            cmbProveedor.Margin = new Padding(3, 2, 3, 2);
            cmbProveedor.Name = "cmbProveedor";
            cmbProveedor.Size = new Size(169, 25);
            cmbProveedor.TabIndex = 18;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.ForeColor = Color.Indigo;
            label10.Location = new Point(482, 224);
            label10.Name = "label10";
            label10.Size = new Size(114, 19);
            label10.TabIndex = 16;
            label10.Text = "PROVEEDOR:";
            // 
            // cmbMarca
            // 
            cmbMarca.DropDownHeight = 150;
            cmbMarca.DropDownWidth = 100;
            cmbMarca.FormattingEnabled = true;
            cmbMarca.IntegralHeight = false;
            cmbMarca.Location = new Point(636, 166);
            cmbMarca.Name = "cmbMarca";
            cmbMarca.Size = new Size(169, 25);
            cmbMarca.TabIndex = 21;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.Indigo;
            label5.Location = new Point(40, 165);
            label5.Name = "label5";
            label5.Size = new Size(71, 19);
            label5.TabIndex = 10;
            label5.Text = "COLOR:";
            // 
            // cmbModelo
            // 
            cmbModelo.DropDownHeight = 150;
            cmbModelo.DropDownWidth = 100;
            cmbModelo.FormattingEnabled = true;
            cmbModelo.IntegralHeight = false;
            cmbModelo.Location = new Point(636, 116);
            cmbModelo.Name = "cmbModelo";
            cmbModelo.Size = new Size(169, 25);
            cmbModelo.TabIndex = 20;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Indigo;
            label2.Location = new Point(40, 116);
            label2.Name = "label2";
            label2.Size = new Size(74, 19);
            label2.TabIndex = 7;
            label2.Text = "PRECIO:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Indigo;
            label1.Location = new Point(40, 34);
            label1.Name = "label1";
            label1.Size = new Size(32, 19);
            label1.TabIndex = 6;
            label1.Text = "ID:";
            // 
            // txtPrecio
            // 
            txtPrecio.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPrecio.Location = new Point(125, 110);
            txtPrecio.Margin = new Padding(3, 2, 3, 2);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Size = new Size(180, 25);
            txtPrecio.TabIndex = 5;
            // 
            // txtColor
            // 
            txtColor.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtColor.Location = new Point(125, 158);
            txtColor.Margin = new Padding(3, 2, 3, 2);
            txtColor.Name = "txtColor";
            txtColor.Size = new Size(180, 25);
            txtColor.TabIndex = 4;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.Indigo;
            label9.Location = new Point(40, 218);
            label9.Name = "label9";
            label9.Size = new Size(49, 19);
            label9.TabIndex = 14;
            label9.Text = "AÑO:";
            // 
            // txtVin
            // 
            txtVin.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtVin.Location = new Point(123, 66);
            txtVin.Margin = new Padding(3, 2, 3, 2);
            txtVin.Name = "txtVin";
            txtVin.Size = new Size(166, 25);
            txtVin.TabIndex = 1;
            // 
            // txtYear
            // 
            txtYear.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtYear.Location = new Point(123, 211);
            txtYear.Margin = new Padding(3, 2, 3, 2);
            txtYear.Name = "txtYear";
            txtYear.Size = new Size(182, 25);
            txtYear.TabIndex = 13;
            // 
            // txtIdVehiculo
            // 
            txtIdVehiculo.Enabled = false;
            txtIdVehiculo.Font = new Font("Times New Roman", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtIdVehiculo.Location = new Point(123, 27);
            txtIdVehiculo.Margin = new Padding(3, 2, 3, 2);
            txtIdVehiculo.Name = "txtIdVehiculo";
            txtIdVehiculo.Size = new Size(81, 25);
            txtIdVehiculo.TabIndex = 0;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.Indigo;
            label4.Location = new Point(482, 124);
            label4.Name = "label4";
            label4.Size = new Size(86, 19);
            label4.TabIndex = 9;
            label4.Text = "MODELO:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.Indigo;
            label6.Location = new Point(482, 174);
            label6.Name = "label6";
            label6.Size = new Size(75, 19);
            label6.TabIndex = 12;
            label6.Text = "MARCA:";
            // 
            // GestionVehiculo
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightCyan;
            ClientSize = new Size(1214, 599);
            Controls.Add(groupBox2);
            Controls.Add(groupBox3);
            Controls.Add(groupBox4);
            Controls.Add(groupBox1);
            Margin = new Padding(3, 2, 3, 2);
            Name = "GestionVehiculo";
            Text = "GestionVehiculo";
            Load += GestionVehiculo_Load;
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataVehiculo).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox2;
        private FontAwesome.Sharp.IconButton reporteVehiculo;
        private FontAwesome.Sharp.IconButton btnFinalizar;
        private FontAwesome.Sharp.IconButton btnEliminar;
        private FontAwesome.Sharp.IconButton btnEditar;
        private FontAwesome.Sharp.IconButton btnAgregar;
        private GroupBox groupBox3;
        private TextBox txtFiltrar;
        private Label label8;
        private GroupBox groupBox4;
        private FontAwesome.Sharp.IconButton btnActualizar;
        private DataGridView dataVehiculo;
        private GroupBox groupBox1;
        private ComboBox cmbProveedor;
        private Label label10;
        private Label label9;
        private TextBox txtYear;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox txtPrecio;
        private TextBox txtColor;
        private TextBox txtVin;
        private TextBox txtIdVehiculo;
        private ComboBox cmbTipo;
        private ComboBox cmbMarca;
        private ComboBox cmbModelo;
        private Label label11;
        private Label label12;
        private ComboBox cmbTransmision;
        private Label label13;
    }
}