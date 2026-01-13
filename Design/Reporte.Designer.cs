namespace AutoNova_System.Design
{
    partial class ReporteVenta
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
            btnGenerarReporte = new FontAwesome.Sharp.IconButton();
            label7 = new Label();
            label1 = new Label();
            btnFinalizar = new FontAwesome.Sharp.IconButton();
            dtpFechaInicio = new DateTimePicker();
            dtpFechaFin = new DateTimePicker();
            dataReporte = new DataGridView();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataReporte).BeginInit();
            SuspendLayout();
            // 
            // btnGenerarReporte
            // 
            btnGenerarReporte.BackColor = Color.LightSeaGreen;
            btnGenerarReporte.Cursor = Cursors.Hand;
            btnGenerarReporte.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGenerarReporte.ForeColor = SystemColors.ButtonHighlight;
            btnGenerarReporte.IconChar = FontAwesome.Sharp.IconChar.None;
            btnGenerarReporte.IconColor = Color.Black;
            btnGenerarReporte.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnGenerarReporte.Location = new Point(963, 75);
            btnGenerarReporte.Margin = new Padding(3, 2, 3, 2);
            btnGenerarReporte.Name = "btnGenerarReporte";
            btnGenerarReporte.Size = new Size(183, 35);
            btnGenerarReporte.TabIndex = 25;
            btnGenerarReporte.Text = "GENERAR REPORTE";
            btnGenerarReporte.UseVisualStyleBackColor = false;
            btnGenerarReporte.Click += btnGenerarReporte_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Times New Roman", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.Indigo;
            label7.Location = new Point(61, 92);
            label7.Name = "label7";
            label7.Size = new Size(121, 17);
            label7.TabIndex = 26;
            label7.Text = "FECHA INICIO:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Indigo;
            label1.Location = new Point(496, 92);
            label1.Name = "label1";
            label1.Size = new Size(95, 17);
            label1.TabIndex = 28;
            label1.Text = "FECHA FIN:";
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
            btnFinalizar.Location = new Point(1015, 531);
            btnFinalizar.Margin = new Padding(3, 2, 3, 2);
            btnFinalizar.Name = "btnFinalizar";
            btnFinalizar.Size = new Size(131, 41);
            btnFinalizar.TabIndex = 30;
            btnFinalizar.Text = "FINALIZAR";
            btnFinalizar.UseVisualStyleBackColor = false;
            btnFinalizar.Click += btnFinalizar_Click;
            // 
            // dtpFechaInicio
            // 
            dtpFechaInicio.CalendarFont = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpFechaInicio.Location = new Point(191, 87);
            dtpFechaInicio.Name = "dtpFechaInicio";
            dtpFechaInicio.Size = new Size(232, 23);
            dtpFechaInicio.TabIndex = 31;
            // 
            // dtpFechaFin
            // 
            dtpFechaFin.Location = new Point(604, 87);
            dtpFechaFin.Name = "dtpFechaFin";
            dtpFechaFin.Size = new Size(245, 23);
            dtpFechaFin.TabIndex = 32;
            // 
            // dataReporte
            // 
            dataReporte.BackgroundColor = Color.Indigo;
            dataReporte.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataReporte.GridColor = Color.Indigo;
            dataReporte.Location = new Point(59, 133);
            dataReporte.Name = "dataReporte";
            dataReporte.Size = new Size(1087, 377);
            dataReporte.TabIndex = 33;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(0, 64, 64);
            label2.Location = new Point(59, 36);
            label2.Name = "label2";
            label2.Size = new Size(105, 26);
            label2.TabIndex = 34;
            label2.Text = "VENTAS";
            // 
            // ReporteVenta
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightCyan;
            ClientSize = new Size(1214, 599);
            Controls.Add(label2);
            Controls.Add(dataReporte);
            Controls.Add(dtpFechaFin);
            Controls.Add(dtpFechaInicio);
            Controls.Add(btnFinalizar);
            Controls.Add(label1);
            Controls.Add(label7);
            Controls.Add(btnGenerarReporte);
            Margin = new Padding(3, 2, 3, 2);
            Name = "ReporteVenta";
            Text = "Reporte";
            Load += ReporteVenta_Load;
            ((System.ComponentModel.ISupportInitialize)dataReporte).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private FontAwesome.Sharp.IconButton btnGenerarReporte;
        private Label label7;
        private Label label1;
        private FontAwesome.Sharp.IconButton btnFinalizar;
        private DateTimePicker dtpFechaInicio;
        private DateTimePicker dtpFechaFin;
        private DataGridView dataReporte;
        private Label label2;
    }
}