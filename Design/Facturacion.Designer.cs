namespace AutoNova_System.Design
{
    partial class Facturacion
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
            btnVisualizar = new FontAwesome.Sharp.IconButton();
            btnFinalizar = new FontAwesome.Sharp.IconButton();
            iconButton5 = new FontAwesome.Sharp.IconButton();
            txtEliminar = new FontAwesome.Sharp.IconButton();
            groupBox4 = new GroupBox();
            dataFactura = new DataGridView();
            groupBox1 = new GroupBox();
            txtYear = new TextBox();
            txtVin = new TextBox();
            label3 = new Label();
            label12 = new Label();
            label4 = new Label();
            txtPrecio = new TextBox();
            label11 = new Label();
            txtColor = new TextBox();
            label10 = new Label();
            txtModelo = new TextBox();
            label9 = new Label();
            txtMarca = new TextBox();
            cmbVehiculo = new ComboBox();
            label5 = new Label();
            groupBox3 = new GroupBox();
            cmbPlazo = new ComboBox();
            lblPlazo = new Label();
            label19 = new Label();
            txtDireccion = new TextBox();
            label18 = new Label();
            txtCorreo = new TextBox();
            label16 = new Label();
            txtDui = new TextBox();
            label15 = new Label();
            txtTelefono = new TextBox();
            label14 = new Label();
            txtApellido = new TextBox();
            cmbMetodoPago = new ComboBox();
            label6 = new Label();
            label7 = new Label();
            txtNombre = new TextBox();
            btnLimpiar = new FontAwesome.Sharp.IconButton();
            btnConsultar = new FontAwesome.Sharp.IconButton();
            btnVender = new FontAwesome.Sharp.IconButton();
            iconButton7 = new FontAwesome.Sharp.IconButton();
            dtpFecha = new DateTimePicker();
            label8 = new Label();
            txtMonto = new TextBox();
            label1 = new Label();
            label13 = new Label();
            txtIdFactura = new TextBox();
            GeneratePdf = new FontAwesome.Sharp.IconButton();
            groupBox5 = new GroupBox();
            label20 = new Label();
            cmbCliente = new ComboBox();
            lblCuota = new Label();
            txtCuota = new TextBox();
            txtPrima = new TextBox();
            lblPrima = new Label();
            txtSaldo = new TextBox();
            lblSaldo = new Label();
            groupBox2.SuspendLayout();
            groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataFactura).BeginInit();
            groupBox1.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox5.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnVisualizar);
            groupBox2.Controls.Add(btnFinalizar);
            groupBox2.Controls.Add(iconButton5);
            groupBox2.Controls.Add(txtEliminar);
            groupBox2.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox2.ForeColor = Color.DarkSlateGray;
            groupBox2.Location = new Point(954, 175);
            groupBox2.Margin = new Padding(3, 2, 3, 2);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(3, 2, 3, 2);
            groupBox2.Size = new Size(228, 207);
            groupBox2.TabIndex = 9;
            groupBox2.TabStop = false;
            groupBox2.Text = "Operaciones Vehiculos";
            // 
            // btnVisualizar
            // 
            btnVisualizar.BackColor = Color.LightSeaGreen;
            btnVisualizar.Cursor = Cursors.Hand;
            btnVisualizar.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVisualizar.ForeColor = SystemColors.ButtonHighlight;
            btnVisualizar.IconChar = FontAwesome.Sharp.IconChar.None;
            btnVisualizar.IconColor = Color.Black;
            btnVisualizar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnVisualizar.Location = new Point(47, 24);
            btnVisualizar.Margin = new Padding(3, 2, 3, 2);
            btnVisualizar.Name = "btnVisualizar";
            btnVisualizar.Size = new Size(131, 40);
            btnVisualizar.TabIndex = 26;
            btnVisualizar.Text = "CONSULTAR";
            btnVisualizar.UseVisualStyleBackColor = false;
            btnVisualizar.Click += btnVisualizar_Click;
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
            btnFinalizar.Location = new Point(47, 155);
            btnFinalizar.Margin = new Padding(3, 2, 3, 2);
            btnFinalizar.Name = "btnFinalizar";
            btnFinalizar.Size = new Size(131, 41);
            btnFinalizar.TabIndex = 25;
            btnFinalizar.Text = "FINALIZAR";
            btnFinalizar.UseVisualStyleBackColor = false;
            btnFinalizar.Click += btnFinalizar_Click;
            // 
            // iconButton5
            // 
            iconButton5.BackColor = Color.LightSeaGreen;
            iconButton5.Cursor = Cursors.Hand;
            iconButton5.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            iconButton5.ForeColor = SystemColors.ButtonHighlight;
            iconButton5.IconChar = FontAwesome.Sharp.IconChar.None;
            iconButton5.IconColor = Color.Black;
            iconButton5.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButton5.Location = new Point(47, 68);
            iconButton5.Margin = new Padding(3, 2, 3, 2);
            iconButton5.Name = "iconButton5";
            iconButton5.Size = new Size(131, 38);
            iconButton5.TabIndex = 24;
            iconButton5.Text = "AGREGAR";
            iconButton5.UseVisualStyleBackColor = false;
            iconButton5.Click += iconButton5_Click_1;
            // 
            // txtEliminar
            // 
            txtEliminar.BackColor = Color.LightSeaGreen;
            txtEliminar.Cursor = Cursors.Hand;
            txtEliminar.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtEliminar.ForeColor = SystemColors.ButtonHighlight;
            txtEliminar.IconChar = FontAwesome.Sharp.IconChar.None;
            txtEliminar.IconColor = Color.Black;
            txtEliminar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            txtEliminar.Location = new Point(47, 110);
            txtEliminar.Margin = new Padding(3, 2, 3, 2);
            txtEliminar.Name = "txtEliminar";
            txtEliminar.Size = new Size(131, 40);
            txtEliminar.TabIndex = 2;
            txtEliminar.Text = "ELIMINAR";
            txtEliminar.UseVisualStyleBackColor = false;
            txtEliminar.Click += txtEliminar_Click;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(dataFactura);
            groupBox4.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox4.ForeColor = Color.DarkSlateGray;
            groupBox4.Location = new Point(34, 386);
            groupBox4.Margin = new Padding(3, 2, 3, 2);
            groupBox4.Name = "groupBox4";
            groupBox4.Padding = new Padding(3, 2, 3, 2);
            groupBox4.Size = new Size(892, 172);
            groupBox4.TabIndex = 11;
            groupBox4.TabStop = false;
            groupBox4.Text = "Detalle Venta";
            // 
            // dataFactura
            // 
            dataFactura.BackgroundColor = Color.Indigo;
            dataFactura.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataFactura.Location = new Point(32, 26);
            dataFactura.Margin = new Padding(3, 2, 3, 2);
            dataFactura.Name = "dataFactura";
            dataFactura.RowHeadersWidth = 51;
            dataFactura.Size = new Size(829, 123);
            dataFactura.TabIndex = 0;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtYear);
            groupBox1.Controls.Add(txtVin);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label12);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(txtPrecio);
            groupBox1.Controls.Add(label11);
            groupBox1.Controls.Add(txtColor);
            groupBox1.Controls.Add(label10);
            groupBox1.Controls.Add(txtModelo);
            groupBox1.Controls.Add(label9);
            groupBox1.Controls.Add(txtMarca);
            groupBox1.Controls.Add(cmbVehiculo);
            groupBox1.Controls.Add(label5);
            groupBox1.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox1.ForeColor = Color.DarkSlateGray;
            groupBox1.Location = new Point(34, 175);
            groupBox1.Margin = new Padding(3, 2, 3, 2);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 2, 3, 2);
            groupBox1.Size = new Size(892, 207);
            groupBox1.TabIndex = 8;
            groupBox1.TabStop = false;
            groupBox1.Text = "Datos Vehiculo";
            // 
            // txtYear
            // 
            txtYear.Font = new Font("Times New Roman", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtYear.Location = new Point(701, 76);
            txtYear.Margin = new Padding(3, 2, 3, 2);
            txtYear.Name = "txtYear";
            txtYear.ReadOnly = true;
            txtYear.Size = new Size(160, 25);
            txtYear.TabIndex = 33;
            // 
            // txtVin
            // 
            txtVin.Font = new Font("Times New Roman", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtVin.Location = new Point(106, 84);
            txtVin.Margin = new Padding(3, 2, 3, 2);
            txtVin.Name = "txtVin";
            txtVin.ReadOnly = true;
            txtVin.Size = new Size(188, 25);
            txtVin.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Indigo;
            label3.Location = new Point(24, 92);
            label3.Name = "label3";
            label3.Size = new Size(40, 17);
            label3.TabIndex = 8;
            label3.Text = "VIN:";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Times New Roman", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.ForeColor = Color.Indigo;
            label12.Location = new Point(621, 84);
            label12.Name = "label12";
            label12.Size = new Size(47, 17);
            label12.TabIndex = 32;
            label12.Text = "AÑO:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Times New Roman", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.Indigo;
            label4.Location = new Point(24, 144);
            label4.Name = "label4";
            label4.Size = new Size(72, 17);
            label4.TabIndex = 31;
            label4.Text = "PRECIO:";
            // 
            // txtPrecio
            // 
            txtPrecio.Font = new Font("Times New Roman", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtPrecio.Location = new Point(106, 136);
            txtPrecio.Margin = new Padding(3, 2, 3, 2);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.ReadOnly = true;
            txtPrecio.Size = new Size(134, 25);
            txtPrecio.TabIndex = 30;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Times New Roman", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.ForeColor = Color.Indigo;
            label11.Location = new Point(621, 146);
            label11.Name = "label11";
            label11.Size = new Size(69, 17);
            label11.TabIndex = 29;
            label11.Text = "COLOR:";
            // 
            // txtColor
            // 
            txtColor.Font = new Font("Times New Roman", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtColor.Location = new Point(701, 136);
            txtColor.Margin = new Padding(3, 2, 3, 2);
            txtColor.Name = "txtColor";
            txtColor.ReadOnly = true;
            txtColor.Size = new Size(160, 25);
            txtColor.TabIndex = 28;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Times New Roman", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.ForeColor = Color.Indigo;
            label10.Location = new Point(318, 146);
            label10.Name = "label10";
            label10.Size = new Size(83, 17);
            label10.TabIndex = 27;
            label10.Text = "MODELO:";
            // 
            // txtModelo
            // 
            txtModelo.Font = new Font("Times New Roman", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtModelo.Location = new Point(407, 136);
            txtModelo.Margin = new Padding(3, 2, 3, 2);
            txtModelo.Name = "txtModelo";
            txtModelo.ReadOnly = true;
            txtModelo.Size = new Size(173, 25);
            txtModelo.TabIndex = 26;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Times New Roman", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.Indigo;
            label9.Location = new Point(319, 90);
            label9.Name = "label9";
            label9.Size = new Size(72, 17);
            label9.TabIndex = 25;
            label9.Text = "MARCA:";
            // 
            // txtMarca
            // 
            txtMarca.Font = new Font("Times New Roman", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtMarca.Location = new Point(407, 81);
            txtMarca.Margin = new Padding(3, 2, 3, 2);
            txtMarca.Name = "txtMarca";
            txtMarca.ReadOnly = true;
            txtMarca.Size = new Size(173, 25);
            txtMarca.TabIndex = 24;
            // 
            // cmbVehiculo
            // 
            cmbVehiculo.BackColor = SystemColors.ControlLightLight;
            cmbVehiculo.DropDownHeight = 150;
            cmbVehiculo.Font = new Font("Times New Roman", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cmbVehiculo.ForeColor = Color.FromArgb(64, 0, 64);
            cmbVehiculo.FormattingEnabled = true;
            cmbVehiculo.IntegralHeight = false;
            cmbVehiculo.Location = new Point(121, 32);
            cmbVehiculo.Margin = new Padding(3, 2, 3, 2);
            cmbVehiculo.Name = "cmbVehiculo";
            cmbVehiculo.Size = new Size(218, 25);
            cmbVehiculo.TabIndex = 23;
            cmbVehiculo.Text = "SELECCIONE VEHICULO";
            cmbVehiculo.SelectedIndexChanged += cmbVehiculo_SelectedIndexChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Times New Roman", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.Indigo;
            label5.Location = new Point(23, 40);
            label5.Name = "label5";
            label5.Size = new Size(95, 17);
            label5.TabIndex = 10;
            label5.Text = "VEHICULO:";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(cmbPlazo);
            groupBox3.Controls.Add(lblPlazo);
            groupBox3.Controls.Add(label19);
            groupBox3.Controls.Add(txtDireccion);
            groupBox3.Controls.Add(label18);
            groupBox3.Controls.Add(txtCorreo);
            groupBox3.Controls.Add(label16);
            groupBox3.Controls.Add(txtDui);
            groupBox3.Controls.Add(label15);
            groupBox3.Controls.Add(txtTelefono);
            groupBox3.Controls.Add(label14);
            groupBox3.Controls.Add(txtApellido);
            groupBox3.Controls.Add(cmbMetodoPago);
            groupBox3.Controls.Add(label6);
            groupBox3.Controls.Add(label7);
            groupBox3.Controls.Add(txtNombre);
            groupBox3.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox3.ForeColor = Color.DarkSlateGray;
            groupBox3.Location = new Point(34, 42);
            groupBox3.Margin = new Padding(3, 2, 3, 2);
            groupBox3.Name = "groupBox3";
            groupBox3.Padding = new Padding(3, 2, 3, 2);
            groupBox3.Size = new Size(1148, 129);
            groupBox3.TabIndex = 12;
            groupBox3.TabStop = false;
            groupBox3.Text = "Datos Factura";
            // 
            // cmbPlazo
            // 
            cmbPlazo.Font = new Font("Times New Roman", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cmbPlazo.FormattingEnabled = true;
            cmbPlazo.Location = new Point(972, 54);
            cmbPlazo.Name = "cmbPlazo";
            cmbPlazo.Size = new Size(111, 25);
            cmbPlazo.TabIndex = 36;
            cmbPlazo.SelectedIndexChanged += cmbPlazo_SelectedIndexChanged;
            // 
            // lblPlazo
            // 
            lblPlazo.AutoSize = true;
            lblPlazo.Font = new Font("Times New Roman", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPlazo.ForeColor = Color.Indigo;
            lblPlazo.Location = new Point(827, 59);
            lblPlazo.Name = "lblPlazo";
            lblPlazo.Size = new Size(72, 17);
            lblPlazo.TabIndex = 35;
            lblPlazo.Text = "PLAZOS:";
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Font = new Font("Times New Roman", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label19.ForeColor = Color.Indigo;
            label19.Location = new Point(21, 102);
            label19.Name = "label19";
            label19.Size = new Size(102, 17);
            label19.TabIndex = 34;
            label19.Text = "DIRECCION:";
            // 
            // txtDireccion
            // 
            txtDireccion.Location = new Point(193, 94);
            txtDireccion.Margin = new Padding(3, 2, 3, 2);
            txtDireccion.Name = "txtDireccion";
            txtDireccion.Size = new Size(207, 25);
            txtDireccion.TabIndex = 33;
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Font = new Font("Times New Roman", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label18.ForeColor = Color.Indigo;
            label18.Location = new Point(436, 102);
            label18.Name = "label18";
            label18.Size = new Size(80, 17);
            label18.TabIndex = 32;
            label18.Text = "CORREO:";
            // 
            // txtCorreo
            // 
            txtCorreo.Location = new Point(621, 94);
            txtCorreo.Margin = new Padding(3, 2, 3, 2);
            txtCorreo.Name = "txtCorreo";
            txtCorreo.Size = new Size(182, 25);
            txtCorreo.TabIndex = 31;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Font = new Font("Times New Roman", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label16.ForeColor = Color.Indigo;
            label16.Location = new Point(436, 26);
            label16.Name = "label16";
            label16.Size = new Size(113, 17);
            label16.TabIndex = 28;
            label16.Text = "DUI CLIENTE:";
            // 
            // txtDui
            // 
            txtDui.Location = new Point(621, 18);
            txtDui.Margin = new Padding(3, 2, 3, 2);
            txtDui.Name = "txtDui";
            txtDui.Size = new Size(182, 25);
            txtDui.TabIndex = 27;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Times New Roman", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label15.ForeColor = Color.Indigo;
            label15.Location = new Point(436, 60);
            label15.Name = "label15";
            label15.Size = new Size(169, 17);
            label15.TabIndex = 26;
            label15.Text = "TELEFONO CLIENTE:";
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(621, 56);
            txtTelefono.Margin = new Padding(3, 2, 3, 2);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(182, 25);
            txtTelefono.TabIndex = 25;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Times New Roman", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label14.ForeColor = Color.Indigo;
            label14.Location = new Point(19, 62);
            label14.Name = "label14";
            label14.Size = new Size(164, 17);
            label14.TabIndex = 24;
            label14.Text = "APELLIDO CLIENTE:";
            // 
            // txtApellido
            // 
            txtApellido.Location = new Point(193, 56);
            txtApellido.Margin = new Padding(3, 2, 3, 2);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(207, 25);
            txtApellido.TabIndex = 23;
            // 
            // cmbMetodoPago
            // 
            cmbMetodoPago.Font = new Font("Times New Roman", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cmbMetodoPago.FormattingEnabled = true;
            cmbMetodoPago.Location = new Point(972, 19);
            cmbMetodoPago.Margin = new Padding(3, 2, 3, 2);
            cmbMetodoPago.Name = "cmbMetodoPago";
            cmbMetodoPago.Size = new Size(162, 25);
            cmbMetodoPago.TabIndex = 22;
            cmbMetodoPago.SelectedIndexChanged += cmbMetodoPago_SelectedIndexChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Times New Roman", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.Indigo;
            label6.Location = new Point(827, 23);
            label6.Name = "label6";
            label6.Size = new Size(129, 17);
            label6.TabIndex = 21;
            label6.Text = "METODO PAGO:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Times New Roman", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.Indigo;
            label7.Location = new Point(19, 26);
            label7.Name = "label7";
            label7.Size = new Size(155, 17);
            label7.TabIndex = 19;
            label7.Text = "NOMBRE CLIENTE:";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(193, 20);
            txtNombre.Margin = new Padding(3, 2, 3, 2);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(207, 25);
            txtNombre.TabIndex = 14;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.DarkCyan;
            btnLimpiar.Cursor = Cursors.Hand;
            btnLimpiar.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLimpiar.ForeColor = SystemColors.ButtonHighlight;
            btnLimpiar.IconChar = FontAwesome.Sharp.IconChar.None;
            btnLimpiar.IconColor = Color.Black;
            btnLimpiar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnLimpiar.Location = new Point(954, 7);
            btnLimpiar.Margin = new Padding(3, 2, 3, 2);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(111, 33);
            btnLimpiar.TabIndex = 37;
            btnLimpiar.Text = "LIMPIAR";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnConsultar
            // 
            btnConsultar.BackColor = Color.DarkCyan;
            btnConsultar.Cursor = Cursors.Hand;
            btnConsultar.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnConsultar.ForeColor = SystemColors.ButtonHighlight;
            btnConsultar.IconChar = FontAwesome.Sharp.IconChar.None;
            btnConsultar.IconColor = Color.Black;
            btnConsultar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnConsultar.Location = new Point(1071, 7);
            btnConsultar.Margin = new Padding(3, 2, 3, 2);
            btnConsultar.Name = "btnConsultar";
            btnConsultar.Size = new Size(111, 33);
            btnConsultar.TabIndex = 27;
            btnConsultar.Text = "CONSULTAR";
            btnConsultar.UseVisualStyleBackColor = false;
            btnConsultar.Click += btnConsultar_Click;
            // 
            // btnVender
            // 
            btnVender.BackColor = Color.LightSeaGreen;
            btnVender.Cursor = Cursors.Hand;
            btnVender.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVender.ForeColor = SystemColors.ButtonHighlight;
            btnVender.IconChar = FontAwesome.Sharp.IconChar.None;
            btnVender.IconColor = Color.Black;
            btnVender.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnVender.Location = new Point(47, 28);
            btnVender.Margin = new Padding(3, 2, 3, 2);
            btnVender.Name = "btnVender";
            btnVender.Size = new Size(131, 42);
            btnVender.TabIndex = 4;
            btnVender.Text = "VENDER";
            btnVender.UseVisualStyleBackColor = false;
            btnVender.Click += btnVender_Click;
            // 
            // iconButton7
            // 
            iconButton7.BackColor = Color.LightSeaGreen;
            iconButton7.Cursor = Cursors.Hand;
            iconButton7.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            iconButton7.ForeColor = SystemColors.ButtonHighlight;
            iconButton7.IconChar = FontAwesome.Sharp.IconChar.None;
            iconButton7.IconColor = Color.Black;
            iconButton7.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButton7.Location = new Point(47, 120);
            iconButton7.Margin = new Padding(3, 2, 3, 2);
            iconButton7.Name = "iconButton7";
            iconButton7.Size = new Size(131, 42);
            iconButton7.TabIndex = 13;
            iconButton7.Text = "CANCELAR";
            iconButton7.UseVisualStyleBackColor = false;
            iconButton7.Click += iconButton7_Click;
            // 
            // dtpFecha
            // 
            dtpFecha.Enabled = false;
            dtpFecha.Font = new Font("Times New Roman", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dtpFecha.Location = new Point(286, 12);
            dtpFecha.Margin = new Padding(3, 2, 3, 2);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(231, 22);
            dtpFecha.TabIndex = 14;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Times New Roman", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.Indigo;
            label8.Location = new Point(214, 19);
            label8.Name = "label8";
            label8.Size = new Size(66, 17);
            label8.TabIndex = 23;
            label8.Text = "FECHA:";
            // 
            // txtMonto
            // 
            txtMonto.BackColor = SystemColors.ButtonFace;
            txtMonto.Enabled = false;
            txtMonto.Font = new Font("Times New Roman", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtMonto.Location = new Point(180, 564);
            txtMonto.Margin = new Padding(3, 2, 3, 2);
            txtMonto.Name = "txtMonto";
            txtMonto.Size = new Size(179, 25);
            txtMonto.TabIndex = 27;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Indigo;
            label1.Location = new Point(34, 570);
            label1.Name = "label1";
            label1.Size = new Size(132, 19);
            label1.TabIndex = 26;
            label1.Text = "MONTO TOTAL:";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Times New Roman", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label13.ForeColor = Color.Indigo;
            label13.Location = new Point(48, 19);
            label13.Name = "label13";
            label13.Size = new Size(30, 17);
            label13.TabIndex = 28;
            label13.Text = "ID:";
            // 
            // txtIdFactura
            // 
            txtIdFactura.Enabled = false;
            txtIdFactura.Font = new Font("Times New Roman", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtIdFactura.Location = new Point(91, 13);
            txtIdFactura.Margin = new Padding(3, 2, 3, 2);
            txtIdFactura.Name = "txtIdFactura";
            txtIdFactura.Size = new Size(94, 25);
            txtIdFactura.TabIndex = 23;
            // 
            // GeneratePdf
            // 
            GeneratePdf.BackColor = Color.LightSeaGreen;
            GeneratePdf.Cursor = Cursors.Hand;
            GeneratePdf.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            GeneratePdf.ForeColor = SystemColors.ButtonHighlight;
            GeneratePdf.IconChar = FontAwesome.Sharp.IconChar.None;
            GeneratePdf.IconColor = Color.Black;
            GeneratePdf.IconFont = FontAwesome.Sharp.IconFont.Auto;
            GeneratePdf.Location = new Point(47, 74);
            GeneratePdf.Margin = new Padding(3, 2, 3, 2);
            GeneratePdf.Name = "GeneratePdf";
            GeneratePdf.Size = new Size(131, 42);
            GeneratePdf.TabIndex = 29;
            GeneratePdf.Text = "FACTURAR";
            GeneratePdf.UseVisualStyleBackColor = false;
            GeneratePdf.Click += GeneratePdf_Click;
            // 
            // groupBox5
            // 
            groupBox5.Controls.Add(btnVender);
            groupBox5.Controls.Add(GeneratePdf);
            groupBox5.Controls.Add(iconButton7);
            groupBox5.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox5.ForeColor = Color.DarkSlateGray;
            groupBox5.Location = new Point(954, 386);
            groupBox5.Margin = new Padding(3, 2, 3, 2);
            groupBox5.Name = "groupBox5";
            groupBox5.Padding = new Padding(3, 2, 3, 2);
            groupBox5.Size = new Size(228, 172);
            groupBox5.TabIndex = 27;
            groupBox5.TabStop = false;
            groupBox5.Text = "Operaciones Facturación";
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.Font = new Font("Times New Roman", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label20.ForeColor = Color.Indigo;
            label20.Location = new Point(538, 17);
            label20.Name = "label20";
            label20.Size = new Size(186, 17);
            label20.TabIndex = 35;
            label20.Text = "CLIENTE REGISTRADO:";
            // 
            // cmbCliente
            // 
            cmbCliente.DropDownHeight = 150;
            cmbCliente.Font = new Font("Times New Roman", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cmbCliente.FormattingEnabled = true;
            cmbCliente.IntegralHeight = false;
            cmbCliente.Location = new Point(734, 12);
            cmbCliente.Name = "cmbCliente";
            cmbCliente.Size = new Size(192, 25);
            cmbCliente.TabIndex = 36;
            cmbCliente.SelectedIndexChanged += cmbCliente_SelectedIndexChanged;
            // 
            // lblCuota
            // 
            lblCuota.AutoSize = true;
            lblCuota.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCuota.ForeColor = Color.Indigo;
            lblCuota.Location = new Point(940, 570);
            lblCuota.Name = "lblCuota";
            lblCuota.Size = new Size(77, 19);
            lblCuota.TabIndex = 38;
            lblCuota.Text = "CUOTAS:";
            // 
            // txtCuota
            // 
            txtCuota.BackColor = SystemColors.ButtonFace;
            txtCuota.Enabled = false;
            txtCuota.Font = new Font("Times New Roman", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtCuota.Location = new Point(1024, 564);
            txtCuota.Margin = new Padding(3, 2, 3, 2);
            txtCuota.Name = "txtCuota";
            txtCuota.Size = new Size(158, 25);
            txtCuota.TabIndex = 39;
            // 
            // txtPrima
            // 
            txtPrima.BackColor = SystemColors.ButtonFace;
            txtPrima.Enabled = false;
            txtPrima.Font = new Font("Times New Roman", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtPrima.Location = new Point(470, 564);
            txtPrima.Margin = new Padding(3, 2, 3, 2);
            txtPrima.Name = "txtPrima";
            txtPrima.Size = new Size(158, 25);
            txtPrima.TabIndex = 41;
            // 
            // lblPrima
            // 
            lblPrima.AutoSize = true;
            lblPrima.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPrima.ForeColor = Color.Indigo;
            lblPrima.Location = new Point(389, 570);
            lblPrima.Name = "lblPrima";
            lblPrima.Size = new Size(68, 19);
            lblPrima.TabIndex = 40;
            lblPrima.Text = "PRIMA:";
            // 
            // txtSaldo
            // 
            txtSaldo.BackColor = SystemColors.ButtonFace;
            txtSaldo.Enabled = false;
            txtSaldo.Font = new Font("Times New Roman", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtSaldo.Location = new Point(768, 564);
            txtSaldo.Margin = new Padding(3, 2, 3, 2);
            txtSaldo.Name = "txtSaldo";
            txtSaldo.Size = new Size(158, 25);
            txtSaldo.TabIndex = 43;
            // 
            // lblSaldo
            // 
            lblSaldo.AutoSize = true;
            lblSaldo.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSaldo.ForeColor = Color.Indigo;
            lblSaldo.Location = new Point(672, 570);
            lblSaldo.Name = "lblSaldo";
            lblSaldo.Size = new Size(68, 19);
            lblSaldo.TabIndex = 42;
            lblSaldo.Text = "SALDO:";
            // 
            // Facturacion
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightCyan;
            ClientSize = new Size(1214, 599);
            Controls.Add(btnConsultar);
            Controls.Add(btnLimpiar);
            Controls.Add(lblSaldo);
            Controls.Add(txtSaldo);
            Controls.Add(txtPrima);
            Controls.Add(lblPrima);
            Controls.Add(txtCuota);
            Controls.Add(lblCuota);
            Controls.Add(cmbCliente);
            Controls.Add(label20);
            Controls.Add(groupBox5);
            Controls.Add(txtIdFactura);
            Controls.Add(label13);
            Controls.Add(txtMonto);
            Controls.Add(label1);
            Controls.Add(label8);
            Controls.Add(dtpFecha);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox4);
            Controls.Add(groupBox1);
            Margin = new Padding(3, 2, 3, 2);
            Name = "Facturacion";
            Text = "Facturacion";
            Load += Facturacion_Load;
            groupBox2.ResumeLayout(false);
            groupBox4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataFactura).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox5.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private GroupBox groupBox2;
        private FontAwesome.Sharp.IconButton txtEliminar;
        private GroupBox groupBox4;
        private DataGridView dataFactura;
        private GroupBox groupBox1;
        private Label label5;
        private Label label3;
        private TextBox txtVin;
        private GroupBox groupBox3;
        private TextBox txtNombre;
        private FontAwesome.Sharp.IconButton btnVender;
        private FontAwesome.Sharp.IconButton iconButton7;
        private Label label6;
        private Label label7;
        private FontAwesome.Sharp.IconButton iconButton5;
        private ComboBox cmbVehiculo;
        private ComboBox cmbMetodoPago;
        private DateTimePicker dtpFecha;
        private Label label8;
        private Label label9;
        private TextBox txtMarca;
        private TextBox txtMonto;
        private Label label1;
        private TextBox txtYear;
        private Label label12;
        private Label label4;
        private TextBox txtPrecio;
        private Label label11;
        private TextBox txtColor;
        private Label label10;
        private TextBox txtModelo;
        private Label label13;
        private TextBox txtIdFactura;
        private Label label15;
        private TextBox txtTelefono;
        private Label label14;
        private TextBox txtApellido;
        private FontAwesome.Sharp.IconButton btnFinalizar;
        private FontAwesome.Sharp.IconButton btnVisualizar;
        private FontAwesome.Sharp.IconButton GeneratePdf;
        private Label label16;
        private TextBox txtDui;
        private Label label19;
        private TextBox txtDireccion;
        private Label label18;
        private TextBox txtCorreo;
        private GroupBox groupBox5;
        private Label label20;
        private ComboBox cmbCliente;
        private ComboBox cmbPlazo;
        private Label lblPlazo;
        private Label lblCuota;
        private TextBox txtCuota;
        private TextBox txtPrima;
        private Label lblPrima;
        private TextBox txtSaldo;
        private Label lblSaldo;
        private FontAwesome.Sharp.IconButton btnLimpiar;
        private FontAwesome.Sharp.IconButton btnConsultar;
    }
}