using AutoNova_System.Design;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

//:)
namespace AutoNova_System
{
    public partial class Inicio : Form
    {
        public Inicio()
        {
            InitializeComponent();//inicializar
            this.AutoScaleMode = AutoScaleMode.None;//desactiva escalado automatico
            this.StartPosition = FormStartPosition.CenterScreen;
            //Desactivar el botón de maximizar
            this.MaximizeBox = false;
            //Fijar el tamaño del formulario para que no sea redimensionable
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
        }

        //----------------------------------------------------EVENTOS----------------------------------------------------------------->

        //************* mostrar el login ****************
        private void btnIniciar_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Hide();
        }


        //..............................................cambiar color de boton HOVER......................................................
        private void btnIniciar_MouseEnter(object sender, EventArgs e)
        {
            btnIniciar.BackColor = Color.SlateBlue;
        }

        private void btnIniciar_MouseLeave(object sender, EventArgs e)
        {
            btnIniciar.BackColor = Color.Indigo;
        }

        //...........................................para poder ingresar con el enter.....................................................
        private void Inicio_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnIniciar.PerformClick();
            }
        }

        //evento load..............
        private void Inicio_Load(object sender, EventArgs e)
        {
            this.SuspendLayout();
            this.ResumeLayout(false);//maneja el glitch

            foreach (Control control in this.Controls) //evitar que se desconfiguren los controles
            {
                control.Anchor = AnchorStyles.None;
                control.Location = control.Location;

                if (control is Panel || control is GroupBox)
                {
                    foreach (Control innerControl in control.Controls)
                    {
                        innerControl.Anchor = AnchorStyles.None;
                        innerControl.Location = innerControl.Location;
                    }
                }
            }

        }

        //............para cerrar el formulario............
        private void picInicio_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        //------------------------------------------manejar el glitch en los formularios------------------------------------->
        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams handleParams = base.CreateParams;
                handleParams.ExStyle |= 0x02000000;
                return handleParams;
            }
        }
        //------------------------------------------manejar el glitch en los formularios------------------------------------->
    }
}

//:)