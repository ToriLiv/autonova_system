using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AutoNova_System.Modelos;
using AutoNova_System.Operaciones;
using Microsoft.EntityFrameworkCore;

//:)
namespace AutoNova_System.Design
{
    public partial class Login : Form
    {

        //instancia a la base de datos
        BdAutoNovaContext context = new BdAutoNovaContext();


        public Login()
        {
            InitializeComponent();
            this.AutoScaleMode = AutoScaleMode.None;//desactiva escalado automatico
            this.StartPosition = FormStartPosition.CenterScreen;
            //Desactivar el botón de maximizar
            this.MaximizeBox = false;
            //Fijar el tamaño del formulario para que no sea redimensionable
            this.FormBorderStyle = FormBorderStyle.FixedSingle;

            //centrar los logos
            picCar1.Anchor = AnchorStyles.None;//nos apoyamos de esto para que no se desconfigure en otras computadoras
            picCar2.Anchor = AnchorStyles.None;
        }

        //.............regresar a la pagina de inicio.............
        private void linkRegresar_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Inicio inicio = new Inicio();
            inicio.Show();
            this.Hide();
        }


        //****************** validacion para comprobar si el usuario esta activo o no ***************
        public bool Validacion(string username, string password, out string rol, out bool isActive, out int userId)
        {
            using (var context = new BdAutoNovaContext())
            {
                var usuario = context.Usuarios //consulta para acceder a las tablas necesarias
                    .Include(u => u.RolUsuarios)//incluye los roles de usuario
                    .ThenInclude(ru => ru.IdRolNavigation)
                    .FirstOrDefault(u => u.NombreUsuario == username && u.Passwords == password);//valida nombre de usuario y contraseña

                if (usuario != null)
                {
                    userId = usuario.IdUsuario;
                    isActive = usuario.EstadoUsuario;//estado del usuario si esta activo o no
                    var rolActivo = usuario.RolUsuarios.FirstOrDefault(r => r.IdRolNavigation.EstadoRol);

                    if (rolActivo == null)//no deja ingresar si el usuario no esta activo
                    {
                        rol = "Sin rol activo";
                        return false;
                    }

                    rol = rolActivo.IdRolNavigation.NombreRol;//asigna el nombre de rol
                    return true;
                }
                else  //si no se encuentra el usuario
                {
                    rol = null;
                    isActive = false;
                    userId = 0;
                    return false;
                }
            }
        }

        //*********************VALIDACION PARA INICIAR SESION*********************
        private void button1_Click(object sender, EventArgs e)//boton login
        {
            string User = txtUsuario.Text.Trim();
            string Password = txtPassword.Text.Trim();

            if (string.IsNullOrWhiteSpace(User) || string.IsNullOrWhiteSpace(Password))//verifica si estan vacios
            {
                MessageBox.Show("Por favor, rellene todos los campos", "Campos obligatorios",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            //variables necesarias para la comprobacion
            string Rol;
            bool isActive;
            int userId;
            bool check = Validacion(User, Password, out Rol, out isActive, out userId);

            if (check)
            {
                if (!isActive)//si el usuario no esta activo
                {
                    MessageBox.Show("El usuario está inactivo y no puede iniciar sesión.",
                        "Usuario Inactivo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (Rol == "Sin rol activo")//si el usuario no tiene rol activo
                {
                    MessageBox.Show("No tiene un rol activo asignado para iniciar sesión.",
                        "Rol Inactivo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                //iniciar sesion manda a llamar el metodo de la clase seision usuario
                SesionUsuario.IniciarSesion(userId, User, Rol);   //Manda llamar la clase estatica

                //abrir pantallas principales
                if (Rol == "ADMINISTRADOR") //ABRE PANTALLA NIVEL USUARIO ADMINISTRADOR
                {
                    MessageBox.Show($"BIENVENIDO AL SISTEMA: {SesionUsuario.NombreUsuario}", "Sesión iniciada", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    PrincipalAdministrador principalAdministrador = new PrincipalAdministrador();
                    principalAdministrador.Show();
                    this.Hide();
                }

                if (Rol == "GERENTE") //ABRE PANTALLA NIVEL USUARIO GERENTE
                {
                    MessageBox.Show($"BIENVENIDO AL SISTEMA: {SesionUsuario.NombreUsuario}", "Sesión iniciada", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    PrincipalGerente principalGerente = new PrincipalGerente();
                    principalGerente.Show();
                    this.Hide();
                }

                if (Rol == "VENDEDOR")  //ABRE PANTALLA NIVEL USUARIO VENDEDOR
                {
                    MessageBox.Show($"BIENVENIDO AL SISTEMA: {SesionUsuario.NombreUsuario}", "Sesión iniciada", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    PrincipalVendedor principalVendedor = new PrincipalVendedor();
                    principalVendedor.Show();
                    this.Hide();
                }

            }
            else
            {
                MessageBox.Show("Usuario o Password inválidos", "Error de Autenticación", MessageBoxButtons.OK, MessageBoxIcon.Error);
            } //credenciales incorrectas

            txtUsuario.Clear();
            txtPassword.Clear();



        }

        //....................cambiar color del boton...............
        private void button1_MouseEnter(object sender, EventArgs e)
        {
            btnLogin.BackColor = Color.SlateBlue;
        }

        private void button1_MouseLeave(object sender, EventArgs e)
        {
            btnLogin.BackColor = Color.Indigo;
        }

        //no funciona*
        private void btnLogin_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnLogin.PerformClick();
            }
        }

        //..............evento load
        private void Login_Load(object sender, EventArgs e)
        {
            this.SuspendLayout();//maneja el glitch
            this.ResumeLayout(false);

            foreach (Control control in this.Controls)  //evitar que se desconfiguren los controles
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