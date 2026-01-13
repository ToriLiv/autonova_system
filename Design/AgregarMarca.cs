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
    //gestiona las pantallas de origen
    public enum Prim
    {
        PrincipalAdministrador //indica la pantalla principal del administrador
    }
    public partial class AgregarMarca : Form
    {
        //instancia del contexto de la base de datos
        BdAutoNovaContext context = new BdAutoNovaContext();
        //instancia de la clase con las operaciones de marcas
        OperacionMarca operacionmarca = new OperacionMarca();
        private List<Marca> marcas; //lista para ir guardando las marcas
        ValidarMarca validaciones = new ValidarMarca(); //validaciones
        //variables para la pantalla origen y formulario padre
        private Prim pantallaOrigen;
        private Form formPadre;

        //.......................constructor del formulario.................
        public AgregarMarca(Prim origen, Form padre)//parametros pantalla origen y formulario padre
        {
            pantallaOrigen = origen; //asigna pantalla origen
            formPadre = padre;//asigna formulario padre
            InitializeComponent(); //inicializa los componentes del formulario
            this.StartPosition = FormStartPosition.CenterScreen;//formulario al centro
            //desactivar el botón de maximizar
            this.MaximizeBox = false;
            //fijar el tamaño del formulario para que no sea redimensionable
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
        }

        //metodo para volver a esta pantalla dependiendo de la pantalla origen
        private void VolverAPantallaPrincipal()
        {
            switch (pantallaOrigen)
            {
                case Prim.PrincipalAdministrador:
                    PrincipalAdministrador principalAdministrador = new PrincipalAdministrador();
                    principalAdministrador.Show();//muestra la pantalla principal administrador
                    break;
            }
            this.Close();//cierra formulario actual
        }

        //-----------------------------------metodo para cargar las marcas en el data grid view----------------------------->
        public void cargarMarca()
        {
            marcas = operacionmarca.CargarMarca();//carga las marcas de la base de datos
            dataMarcas.DataSource = operacionmarca.CargarMarca();//asigna las marcas al data grid view
            //ajustes de visualizacion del data grid view
            dataMarcas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dataMarcas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataMarcas.Columns["Vehiculos"].Visible = false; //oculta columna vehiculos
            //cambia nombres a las columnas
            dataMarcas.Columns["IdMarca"].HeaderText = "ID";
            dataMarcas.Columns["NombreMarca"].HeaderText = "Nombre";
            dataMarcas.Columns["EstadoMarca"].HeaderText = "Estado";
        }
        //ajustes para el data grid view

        //--------------------------------------------------AGREGAR MARCA------------------------------------------------------>
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (validaciones.CamposVacios(txtNombreMarca))//varifica que el campo no este vacio
            {
                if (!validaciones.ValidarSoloLetras(txtNombreMarca))
                {
                    return;//validacion del nombre solo letras retorna si no es valido
                }
                //CONFIRMACION para agregar marca
                DialogResult resultado = MessageBox.Show("Esta seguro que desea agregar esta marca?", "Confirmacion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (resultado == DialogResult.Yes)//si el usuario confirma
                {
                    //AGREGAR MARCAS
                    Marca nuevo_marca = new Marca //crea nueva marca y la agrega a la base de datos
                    {
                        NombreMarca = txtNombreMarca.Text //asigna el nombre de la marca desde el texbox
                    };
                    operacionmarca.Agregar(nuevo_marca);//manda a llamar al metodo de la clase
                    MessageBox.Show("Marca agregada con éxito.", "Exito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cargarMarca();//vuelve a cargar marcas
                }
                else
                {
                    MessageBox.Show("Operacion cancelada", "Cancelado", MessageBoxButtons.OK, MessageBoxIcon.Error);//en el caso que se cancele una operacion
                }
            }
        }

        //----------------------------------------------------FINALIZAR------------------------------------------------------->
        private void btnFinalizar_Click(object sender, EventArgs e)//metodo para finalizar
        {
            VolverAPantallaPrincipal();//metodo para volver a la pantalla principal
        }

        //------------------------------------------------data grid view Marca
        private void dataMarcas_SelectionChanged(object sender, EventArgs e)//maneja la seleccion de una fila en el data
        {
            if (dataMarcas.SelectedRows.Count > 0)//si se selecciona una fila
            {
                DataGridViewRow filaSeleccionada = dataMarcas.SelectedRows[0];
                //rellena los campos de texto con los datos de la fila seleccionada
                txtIdMarca.Text = filaSeleccionada.Cells["IdMarca"].Value.ToString();
                txtNombreMarca.Text = filaSeleccionada.Cells["NombreMarca"].Value.ToString();
            }
            else
            {
                dataMarcas.ClearSelection();//si no hay fila seleccionada limpia los campos
                txtNombreMarca.Clear();
                txtIdMarca.Clear();
            }
        }

        //----------------------------------------------------MODIFICAR------------------------------------------------------->

        //modificacion de marcas
        private void btnModificar_Click(object sender, EventArgs e)//modifica marcas ya existentes
        {
            if (validaciones.CamposVacios(txtNombreMarca))
            {
                if (!validaciones.ValidarSoloLetras(txtNombreMarca))
                {
                    return;//validacion
                }
                //CONFIRMACION
                DialogResult resultado = MessageBox.Show("Esta seguro que desea modificar esta marca?", "Confirmacion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (resultado == DialogResult.Yes)//si el usuario confirma
                {
                    //MODIFICAR MARCAS
                    Marca modificado_marca = new Marca //crea objeto de marca con datos modificados
                    {
                        IdMarca = int.Parse(txtIdMarca.Text),//convertir el id
                        NombreMarca = txtNombreMarca.Text
                    };
                    operacionmarca.Modificar(modificado_marca);//manda a llamar el metodo para editar
                    MessageBox.Show("Marca modificada con éxito.", "Exito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cargarMarca();
                }
                else
                {
                    MessageBox.Show("Operacion cancelada", "Cancelado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        //----------------------------------------------------FILTRAR----------------------------------------------------------------->
        private List<Marca> filtrados = new List<Marca>(); //................lista para los filtrados............
        private void FiltrarMarca(string filtro)
        {
            filtro = txtFiltrar.Text.ToLower();//texto minusculas
            marcas = context.Marcas.ToList();//obtiene marcas de la base
            if (!string.IsNullOrWhiteSpace(filtro))//filtro ingresados
            {
                filtrados = marcas.Where(marca =>
                marca.NombreMarca.ToLower().Contains(filtro))//filtra marcas por nombre
                .ToList();
                if (filtrados.Any())//si hay resultados
                {
                    dataMarcas.DataSource = filtrados;
                }
                else
                {
                    dataMarcas.DataSource = new List<Marca>();//asigna resultados al data
                }
            }
            else
            {
                dataMarcas.DataSource = marcas;//si no hay resultados
            }
        }
        private void txtFiltrar_TextChanged(object sender, EventArgs e)
        {
            FiltrarMarca(txtFiltrar.Text);//llama al metodo cuando el texto cambia
        }
        //filtrado por nombre de marca

        //----------------------------------------------------ACTUALIZAR--------------------------------------------------------->
        private void btnActualizar_Click(object sender, EventArgs e)
        {
            dataMarcas.DataSource = marcas;//asigna marcas al data
            dataMarcas.AutoGenerateColumns = true;//autogenera las columnas
        }

        //*********************************************************************************************************************
        //evento load es decir el evento de carga del formulario
        private void AgregarMarca_Load(object sender, EventArgs e)
        {
            this.SuspendLayout();
            cargarMarca(); //carga las marcas al inicio
            dataMarcas.ClearSelection();//limpia cualquier seleccion
            //estilos del data grid
            dataMarcas.EnableHeadersVisualStyles = false;
            dataMarcas.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.SlateBlue;
            dataMarcas.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            dataMarcas.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.DarkCyan;
            dataMarcas.RowHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.DarkCyan;
            dataMarcas.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.SlateBlue;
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

        //--------------------------------------------------------ESTADO MARCA------------------------------------------------>
        private void dataMarcas_CellValueChanged(object sender, DataGridViewCellEventArgs e)//evento que maneja el estado de una marca
        {
            if (e.ColumnIndex == dataMarcas.Columns["EstadoMarca"].Index && e.RowIndex >= 0)
            {
                bool nuevoEstado = (bool)dataMarcas[e.ColumnIndex, e.RowIndex].Value;
                int idMarca = (int)dataMarcas.Rows[e.RowIndex].Cells["IdMarca"].Value;
                ActualizarEstadoMarca(idMarca, nuevoEstado);
            }
        }
        //------------------------------------------------------------------------------------------------------------------->
        //actualizar el estado de la marca
        private void ActualizarEstadoMarca(int idMarca, bool nuevoEstado)
        {
            try
            {
                using (var context = new BdAutoNovaContext())//instancia contexto de la base de datos
                {
                    var marca = context.Marcas.Find(idMarca);//buscar por id
                    if (marca != null)
                    {
                        marca.EstadoMarca = nuevoEstado;
                        context.SaveChanges();//guardar cambios en la base
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al actualizar el estado de la marca: {ex.Message}");//en caso de error precaucion
            }
        }
        //evento cuando se detecta que el estado cambio
        private void dataMarcas_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dataMarcas.IsCurrentCellDirty)//confirma el cambio
            {
                dataMarcas.CommitEdit(DataGridViewDataErrorContexts.Commit);//guarda los cambios en el data
            }
        }
    }
}
//:)
