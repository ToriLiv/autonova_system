namespace AutoNova_System.Design
{
    partial class VisualizarCliente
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
            btnRegresar = new FontAwesome.Sharp.IconButton();
            groupBox3 = new GroupBox();
            btnActualizar = new FontAwesome.Sharp.IconButton();
            txtFiltrar = new TextBox();
            label8 = new Label();
            groupBox4 = new GroupBox();
            dataCliente = new DataGridView();
            groupBox3.SuspendLayout();
            groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataCliente).BeginInit();
            SuspendLayout();
            // 
            // btnRegresar
            // 
            btnRegresar.BackColor = Color.DarkSlateBlue;
            btnRegresar.Cursor = Cursors.Hand;
            btnRegresar.Font = new Font("Nirmala UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegresar.ForeColor = SystemColors.ButtonHighlight;
            btnRegresar.IconChar = FontAwesome.Sharp.IconChar.None;
            btnRegresar.IconColor = Color.Black;
            btnRegresar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnRegresar.Location = new Point(519, 438);
            btnRegresar.Margin = new Padding(3, 2, 3, 2);
            btnRegresar.Name = "btnRegresar";
            btnRegresar.Size = new Size(101, 39);
            btnRegresar.TabIndex = 35;
            btnRegresar.Text = "REGRESAR";
            btnRegresar.UseVisualStyleBackColor = false;
            btnRegresar.Click += btnRegresar_Click;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(btnActualizar);
            groupBox3.Controls.Add(txtFiltrar);
            groupBox3.Controls.Add(label8);
            groupBox3.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox3.ForeColor = Color.FromArgb(64, 0, 64);
            groupBox3.Location = new Point(12, 28);
            groupBox3.Margin = new Padding(3, 2, 3, 2);
            groupBox3.Name = "groupBox3";
            groupBox3.Padding = new Padding(3, 2, 3, 2);
            groupBox3.Size = new Size(1148, 64);
            groupBox3.TabIndex = 33;
            groupBox3.TabStop = false;
            groupBox3.Text = "Filtrar Datos";
            // 
            // btnActualizar
            // 
            btnActualizar.BackColor = Color.DarkSlateBlue;
            btnActualizar.Cursor = Cursors.Hand;
            btnActualizar.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnActualizar.ForeColor = SystemColors.ButtonHighlight;
            btnActualizar.IconChar = FontAwesome.Sharp.IconChar.None;
            btnActualizar.IconColor = Color.Black;
            btnActualizar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnActualizar.Location = new Point(935, 21);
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
            txtFiltrar.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtFiltrar.Location = new Point(217, 25);
            txtFiltrar.Margin = new Padding(3, 2, 3, 2);
            txtFiltrar.Name = "txtFiltrar";
            txtFiltrar.Size = new Size(317, 25);
            txtFiltrar.TabIndex = 27;
            txtFiltrar.TextChanged += txtFiltrar_TextChanged;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Times New Roman", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.Indigo;
            label8.Location = new Point(17, 28);
            label8.Name = "label8";
            label8.Size = new Size(170, 17);
            label8.TabIndex = 26;
            label8.Text = "DATOS DEL CLIENTE:";
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(dataCliente);
            groupBox4.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox4.ForeColor = Color.FromArgb(64, 0, 64);
            groupBox4.Location = new Point(12, 116);
            groupBox4.Margin = new Padding(3, 2, 3, 2);
            groupBox4.Name = "groupBox4";
            groupBox4.Padding = new Padding(3, 2, 3, 2);
            groupBox4.Size = new Size(1148, 303);
            groupBox4.TabIndex = 34;
            groupBox4.TabStop = false;
            groupBox4.Text = "Tabla Clientes";
            // 
            // dataCliente
            // 
            dataCliente.BackgroundColor = Color.Indigo;
            dataCliente.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataCliente.Location = new Point(17, 50);
            dataCliente.Margin = new Padding(3, 2, 3, 2);
            dataCliente.Name = "dataCliente";
            dataCliente.RowHeadersWidth = 51;
            dataCliente.Size = new Size(1113, 222);
            dataCliente.TabIndex = 0;
            dataCliente.CellDoubleClick += dataCliente_CellDoubleClick;
            // 
            // VisualizarCliente
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightCyan;
            ClientSize = new Size(1172, 505);
            Controls.Add(btnRegresar);
            Controls.Add(groupBox3);
            Controls.Add(groupBox4);
            Name = "VisualizarCliente";
            Text = "VisualizarCliente";
            Load += VisualizarCliente_Load;
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataCliente).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private FontAwesome.Sharp.IconButton btnRegresar;
        private GroupBox groupBox3;
        private FontAwesome.Sharp.IconButton btnActualizar;
        private TextBox txtFiltrar;
        private Label label8;
        private GroupBox groupBox4;
        private DataGridView dataCliente;
    }
}