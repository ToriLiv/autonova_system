namespace AutoNova_System.Design
{
    partial class Login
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
            picCar2 = new PictureBox();
            btnLogin = new Button();
            label1 = new Label();
            txtUsuario = new TextBox();
            txtPassword = new TextBox();
            label4 = new Label();
            picCar1 = new PictureBox();
            linkRegresar = new LinkLabel();
            label5 = new Label();
            label6 = new Label();
            label3 = new Label();
            label7 = new Label();
            tableLayoutPanel1 = new TableLayoutPanel();
            tableLayoutPanel2 = new TableLayoutPanel();
            panel3 = new Panel();
            panel2 = new Panel();
            ((System.ComponentModel.ISupportInitialize)picCar2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picCar1).BeginInit();
            tableLayoutPanel1.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            panel3.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // picCar2
            // 
            picCar2.Anchor = AnchorStyles.None;
            picCar2.Image = Properties.Resources.logo;
            picCar2.Location = new Point(84, 74);
            picCar2.Margin = new Padding(3, 2, 3, 2);
            picCar2.Name = "picCar2";
            picCar2.Size = new Size(316, 110);
            picCar2.SizeMode = PictureBoxSizeMode.CenterImage;
            picCar2.TabIndex = 3;
            picCar2.TabStop = false;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.Indigo;
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.Font = new Font("Nirmala UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogin.ForeColor = SystemColors.ButtonHighlight;
            btnLogin.Location = new Point(3, 366);
            btnLogin.Margin = new Padding(3, 2, 3, 2);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(155, 42);
            btnLogin.TabIndex = 9;
            btnLogin.Text = "ACCEDER";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += button1_Click;
            btnLogin.KeyPress += btnLogin_KeyPress;
            btnLogin.MouseEnter += button1_MouseEnter;
            btnLogin.MouseLeave += button1_MouseLeave;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.DarkCyan;
            label1.Location = new Point(157, 24);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(242, 15);
            label1.TabIndex = 6;
            label1.Text = "_______________________________________________";
            // 
            // txtUsuario
            // 
            txtUsuario.BackColor = Color.LightCyan;
            txtUsuario.BorderStyle = BorderStyle.None;
            txtUsuario.Font = new Font("Yu Gothic UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtUsuario.ForeColor = Color.DarkSlateGray;
            txtUsuario.Location = new Point(159, 14);
            txtUsuario.Margin = new Padding(4, 3, 4, 3);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(235, 22);
            txtUsuario.TabIndex = 10;
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.LightCyan;
            txtPassword.BorderStyle = BorderStyle.None;
            txtPassword.Font = new Font("Yu Gothic UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtPassword.ForeColor = Color.DarkSlateGray;
            txtPassword.Location = new Point(159, 14);
            txtPassword.Margin = new Padding(4, 3, 4, 3);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.Size = new Size(235, 20);
            txtPassword.TabIndex = 11;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Gill Sans MT", 48F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.LightSteelBlue;
            label4.Location = new Point(3, 93);
            label4.Name = "label4";
            label4.Size = new Size(259, 86);
            label4.TabIndex = 15;
            label4.Text = "LOGIN";
            // 
            // picCar1
            // 
            picCar1.Anchor = AnchorStyles.None;
            picCar1.Image = Properties.Resources.carsa;
            picCar1.Location = new Point(146, 202);
            picCar1.Margin = new Padding(3, 2, 3, 2);
            picCar1.Name = "picCar1";
            picCar1.Size = new Size(262, 200);
            picCar1.SizeMode = PictureBoxSizeMode.CenterImage;
            picCar1.TabIndex = 0;
            picCar1.TabStop = false;
            // 
            // linkRegresar
            // 
            linkRegresar.AutoSize = true;
            linkRegresar.Font = new Font("Times New Roman", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            linkRegresar.LinkColor = Color.MidnightBlue;
            linkRegresar.Location = new Point(3, 425);
            linkRegresar.Name = "linkRegresar";
            linkRegresar.Size = new Size(117, 22);
            linkRegresar.TabIndex = 13;
            linkRegresar.TabStop = true;
            linkRegresar.Text = "REGRESAR";
            linkRegresar.LinkClicked += linkRegresar_LinkClicked;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Times New Roman", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.DarkCyan;
            label5.Location = new Point(15, 26);
            label5.Name = "label5";
            label5.Size = new Size(101, 22);
            label5.TabIndex = 14;
            label5.Text = "USUARIO:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Times New Roman", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.DarkCyan;
            label6.Location = new Point(15, 24);
            label6.Name = "label6";
            label6.Size = new Size(123, 22);
            label6.TabIndex = 15;
            label6.Text = "PASSWORD:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.DarkCyan;
            label3.Location = new Point(157, 24);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(247, 15);
            label3.TabIndex = 6;
            label3.Text = "________________________________________________";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Gill Sans MT", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.SlateBlue;
            label7.Location = new Point(3, 0);
            label7.Name = "label7";
            label7.Size = new Size(225, 45);
            label7.TabIndex = 16;
            label7.Text = "AUTONOVA";
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.BackColor = Color.Indigo;
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(label4, 0, 1);
            tableLayoutPanel1.Controls.Add(picCar1, 0, 2);
            tableLayoutPanel1.Location = new Point(-2, -3);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 4;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 18.42206F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 17.1161671F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 48.59782F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 15.8639488F));
            tableLayoutPanel1.Size = new Size(554, 508);
            tableLayoutPanel1.TabIndex = 17;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 1;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.Controls.Add(btnLogin, 0, 4);
            tableLayoutPanel2.Controls.Add(linkRegresar, 0, 5);
            tableLayoutPanel2.Controls.Add(panel3, 0, 3);
            tableLayoutPanel2.Controls.Add(panel2, 0, 2);
            tableLayoutPanel2.Controls.Add(label7, 0, 0);
            tableLayoutPanel2.Controls.Add(picCar2, 0, 1);
            tableLayoutPanel2.Location = new Point(558, 24);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 6;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 14.4514923F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 26.5473862F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 17.5945816F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 19.5553646F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 13.1107063F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 8.74047F));
            tableLayoutPanel2.Size = new Size(484, 468);
            tableLayoutPanel2.TabIndex = 18;
            // 
            // panel3
            // 
            panel3.Controls.Add(txtPassword);
            panel3.Controls.Add(label3);
            panel3.Controls.Add(label6);
            panel3.Location = new Point(3, 276);
            panel3.Name = "panel3";
            panel3.Size = new Size(449, 49);
            panel3.TabIndex = 18;
            // 
            // panel2
            // 
            panel2.Controls.Add(label5);
            panel2.Controls.Add(txtUsuario);
            panel2.Controls.Add(label1);
            panel2.Location = new Point(3, 194);
            panel2.Name = "panel2";
            panel2.Size = new Size(449, 49);
            panel2.TabIndex = 17;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightCyan;
            ClientSize = new Size(1037, 504);
            Controls.Add(tableLayoutPanel2);
            Controls.Add(tableLayoutPanel1);
            Cursor = Cursors.Hand;
            Font = new Font("Segoe UI", 9F);
            Margin = new Padding(3, 2, 3, 2);
            Name = "Login";
            Text = "Login ";
            Load += Login_Load;
            ((System.ComponentModel.ISupportInitialize)picCar2).EndInit();
            ((System.ComponentModel.ISupportInitialize)picCar1).EndInit();
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private PictureBox picCar2;
        private Button btnLogin;
        private Label label1;
        private TextBox txtUsuario;
        private TextBox txtPassword;
        private PictureBox picCar1;
        private LinkLabel linkRegresar;
        private Label label5;
        private Label label6;
        private Label label3;
        private Label label7;
        private Label label4;
        private TableLayoutPanel tableLayoutPanel1;
        private TableLayoutPanel tableLayoutPanel2;
        private Panel panel2;
        private Panel panel3;
    }
}