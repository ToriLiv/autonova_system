namespace AutoNova_System
{
    partial class Inicio
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblInventario = new Label();
            lblAutonova = new Label();
            picInicio = new PictureBox();
            btnIniciar = new Button();
            ((System.ComponentModel.ISupportInitialize)picInicio).BeginInit();
            SuspendLayout();
            // 
            // lblInventario
            // 
            lblInventario.AutoSize = true;
            lblInventario.Font = new Font("Palatino Linotype", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblInventario.ForeColor = Color.SteelBlue;
            lblInventario.Location = new Point(68, 368);
            lblInventario.Name = "lblInventario";
            lblInventario.Size = new Size(532, 32);
            lblInventario.TabIndex = 3;
            lblInventario.Text = "SISTEMA DE INVENTARIO DE VEHICULOS";
            // 
            // lblAutonova
            // 
            lblAutonova.AutoSize = true;
            lblAutonova.Font = new Font("Cooper Black", 48F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAutonova.ForeColor = Color.SlateBlue;
            lblAutonova.Location = new Point(127, 45);
            lblAutonova.Name = "lblAutonova";
            lblAutonova.Size = new Size(439, 74);
            lblAutonova.TabIndex = 6;
            lblAutonova.Text = "AUTONOVA";
            // 
            // picInicio
            // 
            picInicio.Anchor = AnchorStyles.None;
            picInicio.Cursor = Cursors.Hand;
            picInicio.Image = Properties.Resources.cars;
            picInicio.Location = new Point(208, 121);
            picInicio.Margin = new Padding(3, 2, 3, 2);
            picInicio.Name = "picInicio";
            picInicio.Size = new Size(264, 245);
            picInicio.SizeMode = PictureBoxSizeMode.Zoom;
            picInicio.TabIndex = 9;
            picInicio.TabStop = false;
            picInicio.Click += picInicio_Click_1;
            // 
            // btnIniciar
            // 
            btnIniciar.BackColor = Color.Indigo;
            btnIniciar.Cursor = Cursors.Hand;
            btnIniciar.Font = new Font("Nirmala UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnIniciar.ForeColor = SystemColors.ButtonHighlight;
            btnIniciar.Location = new Point(268, 412);
            btnIniciar.Margin = new Padding(3, 2, 3, 2);
            btnIniciar.Name = "btnIniciar";
            btnIniciar.Size = new Size(142, 38);
            btnIniciar.TabIndex = 4;
            btnIniciar.Text = "INICIAR";
            btnIniciar.UseVisualStyleBackColor = false;
            btnIniciar.Click += btnIniciar_Click;
            btnIniciar.MouseEnter += btnIniciar_MouseEnter;
            btnIniciar.MouseLeave += btnIniciar_MouseLeave;
            // 
            // Inicio
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightCyan;
            ClientSize = new Size(695, 473);
            Controls.Add(lblAutonova);
            Controls.Add(lblInventario);
            Controls.Add(btnIniciar);
            Controls.Add(picInicio);
            Margin = new Padding(3, 2, 3, 2);
            Name = "Inicio";
            Text = "INICIO";
            Load += Inicio_Load;
            KeyPress += Inicio_KeyPress;
            ((System.ComponentModel.ISupportInitialize)picInicio).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lblInventario;
        private Button btnIniciar;
        private PictureBox picCar;
        private Label lblAutonova;
        private PictureBox picInicio;
    }
}
