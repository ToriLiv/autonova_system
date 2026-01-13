namespace AutoNova_System
{
    partial class AgregarModelo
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
            groupBox3 = new GroupBox();
            btnActualizar = new FontAwesome.Sharp.IconButton();
            txtFiltrar = new TextBox();
            label8 = new Label();
            groupBox2 = new GroupBox();
            btnModificar = new FontAwesome.Sharp.IconButton();
            btnFinalizar = new FontAwesome.Sharp.IconButton();
            btnAgregar = new FontAwesome.Sharp.IconButton();
            groupBox1 = new GroupBox();
            label5 = new Label();
            txtNombreModelo = new TextBox();
            label2 = new Label();
            txtIdModelo = new TextBox();
            groupBox4 = new GroupBox();
            dataModelo = new DataGridView();
            groupBox3.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox1.SuspendLayout();
            groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataModelo).BeginInit();
            SuspendLayout();
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(btnActualizar);
            groupBox3.Controls.Add(txtFiltrar);
            groupBox3.Controls.Add(label8);
            groupBox3.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox3.ForeColor = Color.DarkSlateGray;
            groupBox3.Location = new Point(152, 241);
            groupBox3.Margin = new Padding(3, 2, 3, 2);
            groupBox3.Name = "groupBox3";
            groupBox3.Padding = new Padding(3, 2, 3, 2);
            groupBox3.Size = new Size(896, 76);
            groupBox3.TabIndex = 42;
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
            btnActualizar.Location = new Point(663, 24);
            btnActualizar.Margin = new Padding(3, 2, 3, 2);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(204, 33);
            btnActualizar.TabIndex = 19;
            btnActualizar.Text = "ACTUALIZAR DATOS";
            btnActualizar.UseVisualStyleBackColor = false;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // txtFiltrar
            // 
            txtFiltrar.Location = new Point(212, 30);
            txtFiltrar.Margin = new Padding(3, 2, 3, 2);
            txtFiltrar.Name = "txtFiltrar";
            txtFiltrar.Size = new Size(245, 25);
            txtFiltrar.TabIndex = 27;
            txtFiltrar.TextChanged += txtFiltrar_TextChanged;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Times New Roman", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.SlateBlue;
            label8.Location = new Point(34, 39);
            label8.Name = "label8";
            label8.Size = new Size(172, 17);
            label8.TabIndex = 26;
            label8.Text = "DATOS DEL MODELO:";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnModificar);
            groupBox2.Controls.Add(btnFinalizar);
            groupBox2.Controls.Add(btnAgregar);
            groupBox2.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox2.ForeColor = Color.DarkSlateGray;
            groupBox2.Location = new Point(815, 31);
            groupBox2.Margin = new Padding(3, 2, 3, 2);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(3, 2, 3, 2);
            groupBox2.Size = new Size(233, 206);
            groupBox2.TabIndex = 41;
            groupBox2.TabStop = false;
            groupBox2.Text = "Operaciones";
            // 
            // btnModificar
            // 
            btnModificar.BackColor = Color.LightSeaGreen;
            btnModificar.Cursor = Cursors.Hand;
            btnModificar.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnModificar.ForeColor = SystemColors.ButtonHighlight;
            btnModificar.IconChar = FontAwesome.Sharp.IconChar.None;
            btnModificar.IconColor = Color.Black;
            btnModificar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnModificar.Location = new Point(58, 88);
            btnModificar.Margin = new Padding(3, 2, 3, 2);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(116, 40);
            btnModificar.TabIndex = 5;
            btnModificar.Text = "MODIFICAR";
            btnModificar.UseVisualStyleBackColor = false;
            btnModificar.Click += btnModificar_Click;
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
            btnFinalizar.Location = new Point(58, 141);
            btnFinalizar.Margin = new Padding(3, 2, 3, 2);
            btnFinalizar.Name = "btnFinalizar";
            btnFinalizar.Size = new Size(114, 39);
            btnFinalizar.TabIndex = 3;
            btnFinalizar.Text = "FINALIZAR";
            btnFinalizar.UseVisualStyleBackColor = false;
            btnFinalizar.Click += btnFinalizar_Click;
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
            btnAgregar.Location = new Point(58, 34);
            btnAgregar.Margin = new Padding(3, 2, 3, 2);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(116, 40);
            btnAgregar.TabIndex = 0;
            btnAgregar.Text = "AGREGAR";
            btnAgregar.UseVisualStyleBackColor = false;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(txtNombreModelo);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(txtIdModelo);
            groupBox1.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox1.ForeColor = Color.DarkSlateGray;
            groupBox1.Location = new Point(152, 31);
            groupBox1.Margin = new Padding(3, 2, 3, 2);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 2, 3, 2);
            groupBox1.Size = new Size(532, 206);
            groupBox1.TabIndex = 40;
            groupBox1.TabStop = false;
            groupBox1.Text = "Registro";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.Indigo;
            label5.Location = new Point(46, 117);
            label5.Name = "label5";
            label5.Size = new Size(87, 19);
            label5.TabIndex = 17;
            label5.Text = "NOMBRE:";
            // 
            // txtNombreModelo
            // 
            txtNombreModelo.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNombreModelo.Location = new Point(169, 115);
            txtNombreModelo.Margin = new Padding(3, 2, 3, 2);
            txtNombreModelo.Name = "txtNombreModelo";
            txtNombreModelo.Size = new Size(225, 25);
            txtNombreModelo.TabIndex = 16;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Indigo;
            label2.Location = new Point(46, 63);
            label2.Name = "label2";
            label2.Size = new Size(32, 19);
            label2.TabIndex = 15;
            label2.Text = "ID:";
            // 
            // txtIdModelo
            // 
            txtIdModelo.Enabled = false;
            txtIdModelo.Font = new Font("Times New Roman", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtIdModelo.Location = new Point(169, 61);
            txtIdModelo.Margin = new Padding(3, 2, 3, 2);
            txtIdModelo.Name = "txtIdModelo";
            txtIdModelo.Size = new Size(94, 25);
            txtIdModelo.TabIndex = 14;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(dataModelo);
            groupBox4.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox4.ForeColor = Color.DarkSlateGray;
            groupBox4.Location = new Point(152, 321);
            groupBox4.Margin = new Padding(3, 2, 3, 2);
            groupBox4.Name = "groupBox4";
            groupBox4.Padding = new Padding(3, 2, 3, 2);
            groupBox4.Size = new Size(896, 243);
            groupBox4.TabIndex = 39;
            groupBox4.TabStop = false;
            groupBox4.Text = "Tabla Modelos";
            // 
            // dataModelo
            // 
            dataModelo.BackgroundColor = Color.Indigo;
            dataModelo.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataModelo.Location = new Point(34, 40);
            dataModelo.Margin = new Padding(3, 2, 3, 2);
            dataModelo.Name = "dataModelo";
            dataModelo.RowHeadersWidth = 51;
            dataModelo.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataModelo.Size = new Size(822, 168);
            dataModelo.TabIndex = 0;
            dataModelo.CellValueChanged += dataModelo_CellValueChanged;
            dataModelo.CurrentCellDirtyStateChanged += dataModelo_CurrentCellDirtyStateChanged;
            dataModelo.SelectionChanged += dataModelo_SelectionChanged;
            // 
            // AgregarModelo
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightCyan;
            ClientSize = new Size(1214, 599);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(groupBox4);
            Name = "AgregarModelo";
            Text = "AgregarModelo";
            Load += AgregarModelo_Load;
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataModelo).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox3;
        private TextBox txtFiltrar;
        private Label label8;
        private GroupBox groupBox2;
        private FontAwesome.Sharp.IconButton btnModificar;
        private FontAwesome.Sharp.IconButton btnFinalizar;
        private FontAwesome.Sharp.IconButton btnAgregar;
        private GroupBox groupBox1;
        private Label label5;
        private TextBox txtNombreModelo;
        private Label label2;
        private TextBox txtIdModelo;
        private GroupBox groupBox4;
        private FontAwesome.Sharp.IconButton btnActualizar;
        private DataGridView dataModelo;
    }
}