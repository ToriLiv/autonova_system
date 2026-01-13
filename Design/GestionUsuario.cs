using Microsoft.Data.SqlClient;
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
using AutoNova_System.Validaciones;
using System.Diagnostics.Eventing.Reader;

//:)
namespace AutoNova_System.Design
{
    public enum ScreenPrincipal
    {
        PrincipalAdministrador,
    }

    public partial class GestionUsuario : Form
    {
        BdAutoNovaContext context = new BdAutoNovaContext();//contexto de la base de datos
        //instancias de operaciones y validaciones
        OperacionUsuario operacionusuario = new OperacionUsuario();
        ValidarUsuario validarusuario = new ValidarUsuario();

        //listas para manejar usuarios encontrados y catgados
        private List<Usuario> usuarios;

        private ScreenPrincipal pantallaOrigen;
        private Form formPadre;

        public GestionUsuario(ScreenPrincipal origen, Form padre)
        {
            InitializeComponent();
            pantallaOrigen = origen;
            formPadre = padre;
            this.StartPosition = FormStartPosition.CenterScreen;
            //Desactivar el botón de maximizar
            this.MaximizeBox = false;
            //Fijar el tamaño del formulario para que no sea redimensionable
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
        }

        private void GestionUsuario_Load(object sender, EventArgs e)
        {
            this.SuspendLayout();
            CargarRoles();//cargar roles y usuarios al iniciar el formulario
            cargarUsuario();

            //Estilos para el datagridview
            dataUsuario.EnableHeadersVisualStyles = false;
            dataUsuario.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.SlateBlue;
            dataUsuario.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            dataUsuario.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.DarkCyan;
            dataUsuario.RowHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.DarkCyan;
            dataUsuario.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.SlateBlue;
            this.ResumeLayout(false);
            this.PerformLayout();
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


        //--------------------------------NAVEGACION PARA REGRESAR A LA PRINCIPAL CORRECTA-------------------------->
        private void VolverAPantallaPrincipal()//metodo para navegar a la pantalla principal
        {
            switch (pantallaOrigen)
            {
                case ScreenPrincipal.PrincipalAdministrador:
                    PrincipalAdministrador principalAdministrador = new PrincipalAdministrador();
                    principalAdministrador.Show();
                    break;
            }
            this.Close();
        }
        //----------------------------------------------------COMBO BOX ROLES----------------------------------------->
        private void CargarRoles()//cargar roles en el combobox desde la base de datos
        {
            using (var context = new BdAutoNovaContext())
            {
                try
                {
                    var roles = context.Rols.ToList();
                    //configuracion del combobox
                    cmbRol.DataSource = roles;
                    cmbRol.DisplayMember = "NombreRol";
                    cmbRol.ValueMember = "IdRol";


                    if (cmbRol.Items.Count > 0)
                    {
                        cmbRol.SelectedIndex = 0;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al cargar roles: {ex.Message}");
                }
            }
        }
        //----------------------------------------------------CARGAR USUARIO------------------------------------------>

        public void cargarUsuario()//cargar usuarios en el data grid view
        {
            dataUsuario.DataSource = operacionusuario.CargarUsuario();
            dataUsuario.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dataUsuario.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataUsuario.Columns["IdUsuario"].HeaderText = "ID";
            dataUsuario.Columns["NombreUsuario"].HeaderText = "Nombre";
            dataUsuario.Columns["NombreRol"].HeaderText = "Rol";
            dataUsuario.Columns["EstadoUsuario"].HeaderText = "Estado";
        }
        //----------------------------------------------------AGREGAR-------------------------------------------------->
        private void btnAgregar_Click(object sender, EventArgs e)//evento para agregar un usuario
        {
            if (validarusuario.CamposVacios(txtUsuario, txtPassword))//validacion
            {
                if (!validarusuario.ValidarSoloLetras(txtUsuario))
                {
                    return;
                }
                //CONFIRMACION
                DialogResult resultado = MessageBox.Show("Esta seguro que desea agregar este usuario?", "Confirmacion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (resultado == DialogResult.Yes)
                {
                    string nombreUsuario = txtUsuario.Text;
                    string password = txtPassword.Text;
                    if (cmbRol.SelectedItem is Rol rolSeleccionado)
                    {
                        Usuario nuevoUsuario = new Usuario
                        {
                            NombreUsuario = nombreUsuario,
                            Passwords = password
                        };
                        operacionusuario.Agregar(nuevoUsuario, rolSeleccionado.IdRol);

                        //limpia campos
                        txtUsuario.Clear();
                        txtPassword.Clear();
                        cmbRol.SelectedIndex = -1;

                        MessageBox.Show("Usuario agregado correctamente.", "Exito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        cargarUsuario();//recarga usuarios
                    }
                }
                else
                {
                    MessageBox.Show("Operacion cancelada", "Cancelado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        //----------------------------------------------------EDITAR------------------------------------------------->
        private void btnEditar_Click(object sender, EventArgs e)//evento para editar usaurios
        {
            if (validarusuario.CamposVacios(txtUsuario, txtPassword))
            {
                if (!validarusuario.ValidarSoloLetras(txtUsuario))
                {
                    return;
                }
                //CONFIRMACION
                DialogResult resultado = MessageBox.Show("Esta seguro que desea modificar este usuario?", "Confirmacion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (resultado == DialogResult.Yes)
                {

                    if (dataUsuario.SelectedRows.Count > 0)
                    {
                        int idUsuario = Convert.ToInt32(txtIdUsuario.Text);
                        string nombreUsuario = txtUsuario.Text;
                        string password = txtPassword.Text;

                        int idRolSeleccionado = ((Rol)cmbRol.SelectedItem).IdRol;

                        Usuario usuarioActualizado = new Usuario
                        {
                            IdUsuario = idUsuario,
                            NombreUsuario = nombreUsuario,
                            Passwords = password
                        };
                        operacionusuario.Editar(usuarioActualizado, idRolSeleccionado);
                        cargarUsuario();

                        MessageBox.Show("Usuario actualizado correctamente.", "Exito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    MessageBox.Show("Operacion cancelada", "Cancelado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        //----------------------------------------------------FINALIZAR------------------------------------------------------->
        private void btnFinalizar_Click(object sender, EventArgs e)//evento para finalizar y volver a la pantalla principal
        {
            VolverAPantallaPrincipal();
        }
        //----------------------------------------------------DATA GRID VIEW---------------------------------------------------->
        private void dataUsuario_SelectionChanged(object sender, EventArgs e)//evento seleccion de usuario
        {
            if (dataUsuario.SelectedRows.Count > 0)
            {
                DataGridViewRow filaSeleccionada = dataUsuario.SelectedRows[0];
                txtIdUsuario.Text = filaSeleccionada.Cells["IdUsuario"].Value.ToString();
                txtUsuario.Text = filaSeleccionada.Cells["NombreUsuario"].Value.ToString();
                cmbRol.SelectedItem = filaSeleccionada.Cells["NombreRol"].Value.ToString();
                int idUsuarioSeleccionado = Convert.ToInt32(filaSeleccionada.Cells["IdUsuario"].Value); //permite modificar usuarios
            }
        }
        //----------------------------------------------------ACTUALIZAR------------------------------------------------------>
        private void btnActualizar_Click(object sender, EventArgs e)//recargar lista de usuarios
        {
            usuarios = context.Usuarios.ToList();
            dataUsuario.DataSource = null;
            dataUsuario.DataSource = usuarios;
            dataUsuario.AutoGenerateColumns = true;
            cargarUsuario();
        }
        //----------------------------------------------------PASSWORD VISIBLE------------------------------------------>
        private void PasswordVisible_Click(object sender, EventArgs e)
        {
            if (txtPassword.PasswordChar == '*')  //si la contraseña no se ve
            {
                txtPassword.PasswordChar = '\0';   //muestra el texto
            }
            else
            {
                txtPassword.PasswordChar = '*';    //ocultar el texto
            }
        }

        //----------------------------------------------------FILTRADO-------------------------------------------------->
        public List<object> FiltrarUsuarios(string filtro)//metodo de filtrado de usuarios
        {
            List<object> usuarios_filtrados = new List<object>();//consulta une las 3 tablas usuario, rol y rolusuario
            using (var context = new BdAutoNovaContext())
            {
                usuarios_filtrados = (from rolUsuario in context.RolUsuarios
                                      join usuario in context.Usuarios
                                      on rolUsuario.IdUsuario equals usuario.IdUsuario
                                      join rol in context.Rols
                                      on rolUsuario.IdRol equals rol.IdRol
                                      where usuario.NombreUsuario.ToLower().Contains(filtro.ToLower()) ||
                                            rol.NombreRol.ToLower().Contains(filtro.ToLower())
                                      select new
                                      {
                                       usuario.IdUsuario,
                                       usuario.NombreUsuario,
                                       NombreRol = rol.NombreRol
                                      }).ToList<object>();

                if (usuarios_filtrados.Any())
                {
                    dataUsuario.DataSource = usuarios_filtrados;
                }
                else
                {
                    dataUsuario.DataSource = new List<object>();

                }
            }
            return usuarios_filtrados; //devuelve los usuarios filtrados
        }
        private void txtFiltrar_TextChanged(object sender, EventArgs e)
        {
            string filtro = txtFiltrar.Text;
            if (string.IsNullOrWhiteSpace(filtro))
            {
                CargarTodosLosUsuarios();
            }
            else
            {
                var resultadosFiltrados = FiltrarUsuarios(filtro);
                if (!resultadosFiltrados.Any())
                {
                    dataUsuario.DataSource = new List<Usuario>();
                    cargarUsuario();
                }
                else
                {
                    dataUsuario.DataSource = resultadosFiltrados;
                }
            }
        }

        //---------------------------------CARGAR USUARIOS------------------------------------>
        private void CargarTodosLosUsuarios()//metodo para el filtrado, filtrado complejo
        {
            using (var context = new BdAutoNovaContext())
            {
                var todosLosUsuarios = (from rolUsuario in context.RolUsuarios
                                        join usuario in context.Usuarios
                                        on rolUsuario.IdUsuario equals usuario.IdUsuario
                                        join rol in context.Rols
                                        on rolUsuario.IdRol equals rol.IdRol
                                        select new
                                        {
                                        usuario.IdUsuario,
                                        usuario.NombreUsuario,
                                        NombreRol = rol.NombreRol
                                        }).ToList<object>();
                dataUsuario.DataSource = todosLosUsuarios;
            }
            cargarUsuario();    
        }
        //-------------------------------------ESTADO DEL USURIO-------------------------------->
        private void dataUsuario_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dataUsuario.Columns["EstadoUsuario"].Index && e.RowIndex >= 0)
            {
                bool nuevoEstado = (bool)dataUsuario[e.ColumnIndex, e.RowIndex].Value;
                int idUsuario = (int)dataUsuario.Rows[e.RowIndex].Cells["IdUsuario"].Value;
                ActualizarEstadoUsuario(idUsuario, nuevoEstado);
            }
        }


        //----------------------------ACTUALIZAR ESTADO DEL USUARIO----------------------------->
        private void ActualizarEstadoUsuario(int idUsuario, bool nuevoEstado)
        {
            try
            {
                using (var context = new BdAutoNovaContext())
                {
                    var usuario = context.Usuarios.Find(idUsuario);
                    if (usuario != null)
                    {
                        usuario.EstadoUsuario = nuevoEstado;
                        context.SaveChanges();
                    }
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show($"Error al actualizar el estado del usuario: {ex.Message}");
            }
        }

        private void dataUsuario_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dataUsuario.IsCurrentCellDirty)
            {
                dataUsuario.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }
    }
}

//:)