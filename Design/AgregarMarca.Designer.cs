namespace AutoNova_System
{
    partial class AgregarMarca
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
            txtNombreMarca = new TextBox();
            label2 = new Label();
            txtIdMarca = new TextBox();
            groupBox4 = new GroupBox();
            dataMarcas = new DataGridView();
            groupBox3.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox1.SuspendLayout();
            groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataMarcas).BeginInit();
            SuspendLayout();
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(btnActualizar);
            groupBox3.Controls.Add(txtFiltrar);
            groupBox3.Controls.Add(label8);
            groupBox3.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox3.ForeColor = Color.DarkSlateGray;
            groupBox3.Location = new Point(155, 232);
            groupBox3.Margin = new Padding(3, 2, 3, 2);
            groupBox3.Name = "groupBox3";
            groupBox3.Padding = new Padding(3, 2, 3, 2);
            groupBox3.Size = new Size(896, 75);
            groupBox3.TabIndex = 38;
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
            btnActualizar.Location = new Point(674, 27);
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
            txtFiltrar.Location = new Point(226, 27);
            txtFiltrar.Margin = new Padding(3, 2, 3, 2);
            txtFiltrar.Name = "txtFiltrar";
            txtFiltrar.Size = new Size(266, 25);
            txtFiltrar.TabIndex = 27;
            txtFiltrar.TextChanged += txtFiltrar_TextChanged;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Times New Roman", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.SlateBlue;
            label8.Location = new Point(36, 36);
            label8.Name = "label8";
            label8.Size = new Size(176, 17);
            label8.TabIndex = 26;
            label8.Text = "DATOS DE LA MARCA:";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnModificar);
            groupBox2.Controls.Add(btnFinalizar);
            groupBox2.Controls.Add(btnAgregar);
            groupBox2.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox2.ForeColor = Color.DarkSlateGray;
            groupBox2.Location = new Point(818, 22);
            groupBox2.Margin = new Padding(3, 2, 3, 2);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(3, 2, 3, 2);
            groupBox2.Size = new Size(233, 206);
            groupBox2.TabIndex = 37;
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
            btnFinalizar.Location = new Point(58, 142);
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
            btnAgregar.Location = new Point(56, 33);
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
            groupBox1.Controls.Add(txtNombreMarca);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(txtIdMarca);
            groupBox1.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox1.ForeColor = Color.DarkSlateGray;
            groupBox1.Location = new Point(155, 22);
            groupBox1.Margin = new Padding(3, 2, 3, 2);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 2, 3, 2);
            groupBox1.Size = new Size(532, 206);
            groupBox1.TabIndex = 36;
            groupBox1.TabStop = false;
            groupBox1.Text = "Registro";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.Indigo;
            label5.Location = new Point(37, 116);
            label5.Name = "label5";
            label5.Size = new Size(87, 19);
            label5.TabIndex = 17;
            label5.Text = "NOMBRE:";
            // 
            // txtNombreMarca
            // 
            txtNombreMarca.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNombreMarca.Location = new Point(160, 110);
            txtNombreMarca.Margin = new Padding(3, 2, 3, 2);
            txtNombreMarca.Name = "txtNombreMarca";
            txtNombreMarca.Size = new Size(210, 25);
            txtNombreMarca.TabIndex = 16;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Indigo;
            label2.Location = new Point(37, 62);
            label2.Name = "label2";
            label2.Size = new Size(32, 19);
            label2.TabIndex = 15;
            label2.Text = "ID:";
            // 
            // txtIdMarca
            // 
            txtIdMarca.Enabled = false;
            txtIdMarca.Font = new Font("Times New Roman", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtIdMarca.Location = new Point(160, 56);
            txtIdMarca.Margin = new Padding(3, 2, 3, 2);
            txtIdMarca.Name = "txtIdMarca";
            txtIdMarca.Size = new Size(94, 25);
            txtIdMarca.TabIndex = 14;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(dataMarcas);
            groupBox4.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox4.ForeColor = Color.DarkSlateGray;
            groupBox4.Location = new Point(155, 323);
            groupBox4.Margin = new Padding(3, 2, 3, 2);
            groupBox4.Name = "groupBox4";
            groupBox4.Padding = new Padding(3, 2, 3, 2);
            groupBox4.Size = new Size(896, 245);
            groupBox4.TabIndex = 35;
            groupBox4.TabStop = false;
            groupBox4.Text = "Tabla Marcas";
            // 
            // dataMarcas
            // 
            dataMarcas.BackgroundColor = Color.Indigo;
            dataMarcas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataMarcas.Location = new Point(19, 34);
            dataMarcas.Margin = new Padding(3, 2, 3, 2);
            dataMarcas.Name = "dataMarcas";
            dataMarcas.RowHeadersWidth = 51;
            dataMarcas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataMarcas.Size = new Size(859, 188);
            dataMarcas.TabIndex = 0;
            dataMarcas.CellValueChanged += dataMarcas_CellValueChanged;
            dataMarcas.CurrentCellDirtyStateChanged += dataMarcas_CurrentCellDirtyStateChanged;
            dataMarcas.SelectionChanged += dataMarcas_SelectionChanged;
            // 
            // AgregarMarca
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightCyan;
            ClientSize = new Size(1214, 599);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(groupBox4);
            Name = "AgregarMarca";
            Text = "AgregarMarca";
            Load += AgregarMarca_Load;
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataMarcas).EndInit();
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
        private TextBox txtNombreMarca;
        private Label label2;
        private TextBox txtIdMarca;
        private GroupBox groupBox4;
        private FontAwesome.Sharp.IconButton btnActualizar;
        private DataGridView dataMarcas;
    }
}