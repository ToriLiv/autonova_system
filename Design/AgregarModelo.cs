using AutoNova_System.Design;
using AutoNova_System.Modelos;
using AutoNova_System.Operaciones;
using AutoNova_System.Validaciones;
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

    //define pantallas principales para volver
    public enum Pri
    {
        PrincipalAdministrador //pantalla principal administrador
    }
    public partial class AgregarModelo : Form
    {
        //Instancias y listas necesarias para la operacion modelos
        BdAutoNovaContext context = new BdAutoNovaContext();//instancia base de datos
        OperacionModelo operacionmodelo = new OperacionModelo();//instancia operaciones
        private List<Modelo> modelos; //lista de modelos cargados
        ValidarModelo validaciones = new ValidarModelo(); //validaciones
        //llamar a la pantalla
        private Pri pantallaOrigen;
        private Form formPadre;
        //...........constructor que recibe el origen de la pantalla y el formulario padre.............
        public AgregarModelo(Pri origen, Form padre)
        {
            InitializeComponent();
            pantallaOrigen = origen;
            formPadre = padre;
            this.StartPosition = FormStartPosition.CenterScreen;
            //desactivar el botón de maximizar
            this.MaximizeBox = false;
            //fijar el tamaño del formulario para que no sea redimensionable
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
        }
        //metodo para volver a la pantalla principal segun el origen
        private void VolverAPantallaPrincipal()
        {
            switch (pantallaOrigen)
            {
                case Pri.PrincipalAdministrador:
                    PrincipalAdministrador principalAdministrador = new PrincipalAdministrador();
                    principalAdministrador.Show();
                    break;
            }
            this.Close();//cerrar la pantalla actual
        }
        //**********************metodo para cargar los modelos del datagridview**********************
        public void cargarModelo()
        {
            modelos = operacionmodelo.CargarModelo();//carga la lista modelos
            dataModelo.DataSource = operacionmodelo.CargarModelo();//asigna la lista al datagrid view
            dataModelo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;//ajusta 
            dataModelo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataModelo.Columns["Vehiculos"].Visible = false;//oculta columna vehiculos
            dataModelo.Columns["IdModelo"].HeaderText = "ID";//cambia nombres de las columnas
            dataModelo.Columns["NombreModelo"].HeaderText = "Nombre";
            dataModelo.Columns["EstadoModelo"].HeaderText = "Estado";
        }

        //----------------------------------------------------------AGREGAR---------------------------------------------------------->
        private void btnAgregar_Click(object sender, EventArgs e)//agregar un nuemo modelo
        {
            if (validaciones.CamposVacios(txtNombreModelo))//validacion
            {
                //CONFIRMACION
                DialogResult resultado = MessageBox.Show("Esta seguro que desea agregar este modelo?", "Confirmacion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (resultado == DialogResult.Yes)
                {
                    //AGREGAR MODELOS
                    Modelo nuevo_modelo = new Modelo //se agrega a la base de datos
                    {
                        NombreModelo = txtNombreModelo.Text
                    };
                    operacionmodelo.Agregar(nuevo_modelo); //llama al metodo para agregar
                    MessageBox.Show("Marca agregada con éxito.", "Exito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cargarModelo();//recarga los modelos
                }
                else
                {
                    MessageBox.Show("Operacion cancelada", "Cancelado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        //----------------------------------------------------------FINALIZAR-------------------------------------------------->
        private void btnFinalizar_Click(object sender, EventArgs e)
        {
            VolverAPantallaPrincipal();
        }
        //-------------------------------------------------data grid view Modelo--------------------------------------------->
        private void dataModelo_SelectionChanged(object sender, EventArgs e)//metodo que maneja la seleccion del datagridview
        {
            if (dataModelo.SelectedRows.Count > 0)
            {
                DataGridViewRow filaSeleccionada = dataModelo.SelectedRows[0];
                txtIdModelo.Text = filaSeleccionada.Cells["IdModelo"].Value.ToString();
                txtNombreModelo.Text = filaSeleccionada.Cells["NombreModelo"].Value.ToString();
            }
            else
            {
                dataModelo.ClearSelection();//limpia la seleccion si no hay fila seleccionada
                txtNombreModelo.Clear();//limpia campos de texto
                txtIdModelo.Clear();
            }
        }

        //----------------------------------------------------------EDITAR---------------------------------------------------->
        private void btnModificar_Click(object sender, EventArgs e)//metodo para modificar un modelo
        {
            if (validaciones.CamposVacios(txtNombreModelo))//validacion
            {
                //CONFIRMACION
                DialogResult resultado = MessageBox.Show("Esta seguro que desea modificar esta modelo?", "Confirmacion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (resultado == DialogResult.Yes)
                {
                    //MODIFICAR MODELOS
                    Modelo modificado_modelo = new Modelo
                    {
                        IdModelo = int.Parse(txtIdModelo.Text),
                        NombreModelo = txtNombreModelo.Text
                    };
                    operacionmodelo.Modificar(modificado_modelo); //llama al metodo para editar
                    MessageBox.Show("Modelo modificado con éxito.", "Exito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cargarModelo();//recarga modelos
                }
                else
                {
                    MessageBox.Show("Operacion cancelada", "Cancelado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
        }

        //----------------------------------------------------FILTRAR----------------------------------------------------------------->
       
        private List<Modelo> filtrados = new List<Modelo>();//lista para modelos filtrados
        //metodo que filtra los modelos segun el textio ingresado
        private void FiltrarModelo(string filtro)
        {
            filtro = txtFiltrar.Text.ToLower();//filtro a minusculas
            modelos = context.Modelos.ToList();//obtiene los modelos
            if (!string.IsNullOrWhiteSpace(filtro))
            {
                filtrados = modelos.Where(modelo => //filtra los modelos por nombre
                modelo.NombreModelo.ToLower().Contains(filtro))
                .ToList();
                //asigna los modelos filtrados en el datagridview
                if (filtrados.Any())
                {
                    dataModelo.DataSource = filtrados;
                }
                else
                {
                    dataModelo.DataSource = new List<Modelo>();//si no hay resultados
                }
            }
            else
            {
                dataModelo.DataSource = modelos;//si no hay filtros
            }
        }

        //metodo cuando cambia el texto
        private void txtFiltrar_TextChanged(object sender, EventArgs e)
        {
            FiltrarModelo(txtFiltrar.Text);  //filtra por nombres de modelos
        }

        //----------------------------------------------------------ACTUALIZAR---------------------------------------------------->
        private void btnActualizar_Click(object sender, EventArgs e)
        {
            dataModelo.DataSource = modelos;
            dataModelo.AutoGenerateColumns = true;
        }

        //EVENTO LOAD----------------------------------------------------------------------------------------------------------->
        private void AgregarModelo_Load(object sender, EventArgs e)//evento cuando el formulario se carga
        {
            this.SuspendLayout();
            cargarModelo();//carga los modelos al inicio
            dataModelo.ClearSelection();//limpia cualquier seleccion
            //estilos para el datagridview
            dataModelo.EnableHeadersVisualStyles = false;
            dataModelo.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.SlateBlue;
            dataModelo.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            dataModelo.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.DarkCyan;
            dataModelo.RowHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.DarkCyan;
            dataModelo.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.SlateBlue;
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

        //----------------------------------------------------------ESTADO MODELO--------------------------------------------->
        private void dataModelo_CellValueChanged(object sender, DataGridViewCellEventArgs e)//evento cuando se cambia el estado del modelo
        {
            if (e.ColumnIndex == dataModelo.Columns["EstadoModelo"].Index && e.RowIndex >= 0)
            {
                bool nuevoEstado = (bool)dataModelo[e.ColumnIndex, e.RowIndex].Value;
                int idModelo = (int)dataModelo.Rows[e.RowIndex].Cells["IdModelo"].Value;
                ActualizarEstadoModelo(idModelo, nuevoEstado);//actualiza el estado del modelo
            }
        }

        //------------------------------------------------Actualiza el estado del modelo-------------------------------------->
        private void ActualizarEstadoModelo(int idModelo, bool nuevoEstado)//actualiza estado en la base de datos
        {
            try
            {
                using (var context = new BdAutoNovaContext())
                {
                    var modelo = context.Modelos.Find(idModelo);//busca modelo por id
                    if (modelo != null)
                    {
                        modelo.EstadoModelo = nuevoEstado;
                        context.SaveChanges();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al actualizar el estado del proveedor: {ex.Message}");//excepcion
            }
        }
        private void dataModelo_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dataModelo.IsCurrentCellDirty)
            {
                dataModelo.CommitEdit(DataGridViewDataErrorContexts.Commit);//cambia el estado en el data
            }
        }
    }
}
//:)