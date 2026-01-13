using AutoNova_System.Modelos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AutoNova_System.Operaciones;
using AutoNova_System.Validaciones;
using Microsoft.EntityFrameworkCore;

//:)
namespace AutoNova_System.Design
{
    //determinar la pantalla principal donde se navega
    public enum PantallaPrincipal
    {
        PrincipalAdministrador
    }
    public partial class AgregarProveedor : Form
    {
        //Instancias y listas
        BdAutoNovaContext context = new BdAutoNovaContext();//instancia base de datos
        OperacionProveedor operacionproveedor = new OperacionProveedor();//instancia de las operaciones
        private List<Proveedor> proveedores; //lista que guarda los proveedores
        ValidarProveedor validaciones = new ValidarProveedor(); //validaciones
        //llamar a la pantalla
        private PantallaPrincipal pantallaOrigen;
        private Form formPadre;
        //constructor que recibe el origen y el formulario padre
        public AgregarProveedor(PantallaPrincipal origen, Form padre)//parametros
        {
            pantallaOrigen = origen;
            formPadre = padre;
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            //desactivar el botón de maximizar
            this.MaximizeBox = false;
            //fijar el tamaño del formulario para que no sea redimensionable
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
        }
        //metodo para volver a esla pantalla principal
        private void VolverAPantallaPrincipal()//metodo para regresar a la pantalla de administrador
        {
            switch (pantallaOrigen)
            {
                case PantallaPrincipal.PrincipalAdministrador:
                    PrincipalAdministrador principalAdministrador = new PrincipalAdministrador();
                    principalAdministrador.Show();
                    break;
            }
            this.Close();
        }
        //***************************************************************************************************************
        //metodo que se ejecuta al cargar el formulario
        private void AgregarProveedor_Load(object sender, EventArgs e)
        {
            this.SuspendLayout();
            cargarProveedor();//cargar priveedores al inicializar
            dataProveedor.ClearSelection();//limpiar seleccion del data grid view
            //personalizacion del estilo del datagridview
            dataProveedor.EnableHeadersVisualStyles = false;
            dataProveedor.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.SlateBlue;
            dataProveedor.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            dataProveedor.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.DarkCyan;
            dataProveedor.RowHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.DarkCyan;
            dataProveedor.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.SlateBlue;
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

        //========================================metodo para cargar los proveedores al data==================================
        public void cargarProveedor()
        {
            proveedores = operacionproveedor.CargarProveedor();//obtener los proveedores
            dataProveedor.DataSource = operacionproveedor.CargarProveedor();//asignar los proveedores al data
            dataProveedor.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dataProveedor.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataProveedor.Columns["Vehiculos"].Visible = false;//ocultar columna
            dataProveedor.Columns["IdProveedor"].HeaderText = "ID";//cambiar nombres de columnas
            dataProveedor.Columns["NombreProveedor"].HeaderText = "Nombre";
            dataProveedor.Columns["EstadoProveedor"].HeaderText = "Estado";
        }
        //----------------------------------------------------AGREGAR------------------------------------------------------->
        private void btnAgregar_Click(object sender, EventArgs e)//metodo para agregar proveedor
        {
            if (validaciones.CamposVacios(txtNombreProveedor))//verificar campos vacios
            {
                if (!validaciones.ValidarSoloLetras(txtNombreProveedor))
                {
                    return;//validacion
                }
                //CONFIRMACION
                DialogResult resultado = MessageBox.Show("Esta seguro que desea agregar este proveedor?", "Confirmacion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (resultado == DialogResult.Yes)
                {
                    //AGREGAR PROVEEDORES
                    Proveedor nuevo_proveedor = new Proveedor //crear nuevo proveedor
                    {
                        NombreProveedor = txtNombreProveedor.Text
                    };
                    operacionproveedor.Agregar(nuevo_proveedor); //llama al metodo para agregar
                    MessageBox.Show("Proveedor agregado con éxito.", "Exito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cargarProveedor();//recargar lista de proveedores
                }
                else
                {
                    MessageBox.Show("Operacion cancelada", "Cancelado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        //----------------------------------------------------FINALIZAR------------------------------------------------------->
        private void btnFinalizar_Click(object sender, EventArgs e)//finalizar y volver a la pantalla principal
        {
            VolverAPantallaPrincipal();
        }
        //-------------------------------------------------data grid view proveedor
        private void dataProveedor_SelectionChanged(object sender, EventArgs e)//evento que se ejecuta cuando se cambia de seleccion
        {
            if (dataProveedor.SelectedRows.Count > 0)
            {
                DataGridViewRow filaSeleccionada = dataProveedor.SelectedRows[0];
                txtIdProveedor.Text = filaSeleccionada.Cells["IdProveedor"].Value.ToString();
                txtNombreProveedor.Text = filaSeleccionada.Cells["NombreProveedor"].Value.ToString();
            }
            else
            {
                dataProveedor.ClearSelection();
                txtNombreProveedor.Clear();
                txtIdProveedor.Clear();
            }
        }
        //----------------------------------------------------MODIFICAR------------------------------------------------------->
        private void btnModificar_Click(object sender, EventArgs e)//modificar proveedor seleccionado
        {
            if (validaciones.CamposVacios(txtNombreProveedor))//validaciones
            {
                if (!validaciones.ValidarSoloLetras(txtNombreProveedor))
                {
                    return;//validacion
                }
                //CONFIRMACION
                DialogResult resultado = MessageBox.Show("Esta seguro que desea modificar este proveedor?", "Confirmacion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (resultado == DialogResult.Yes)
                {
                    //MODIFICAR PROVEEDORES
                    Proveedor modificado_proveedor = new Proveedor
                    {
                        IdProveedor = int.Parse(txtIdProveedor.Text),
                        NombreProveedor = txtNombreProveedor.Text
                    };
                    operacionproveedor.Modificar(modificado_proveedor); //llama al metodo para modificar
                    MessageBox.Show("Proveedor modificado con éxito.", "Exito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cargarProveedor();//recargar lista de proveedores
                }
                else
                {
                    MessageBox.Show("Operacion cancelada", "Cancelado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
        }
        //--------------------------------------------------FILTRAR----------------------------------------------------->
        private List<Proveedor> filtrados = new List<Proveedor>();//lista proveedores filtrados
        private void FiltrarProveedores(string filtro)//filtrar proveedores segun el texto
        {
            filtro = txtFiltrar.Text.ToLower();
            proveedores = context.Proveedors.ToList();//obtener proveedores

            if (!string.IsNullOrWhiteSpace(filtro))
            {
                filtrados = proveedores.Where(proveedor =>
                proveedor.NombreProveedor.ToLower().Contains(filtro))
                .ToList();
                if (filtrados.Any())
                {
                    dataProveedor.DataSource = filtrados;//proveedores filtrados
                }
                else
                {
                    dataProveedor.DataSource = new List<Proveedor>();//si no se encuentra el proveedor
                }
            }
            else
            {
                dataProveedor.DataSource = proveedores;//mostrar todos los proveedores
            }
        }

        private void txtFiltrar_TextChanged(object sender, EventArgs e)//evento cuando cambia el texto
        {
            FiltrarProveedores(txtFiltrar.Text);
        }

        //-------------------------------------------------ACTUALIZAR------------------------------------------------>
        private void btnActualizar_Click(object sender, EventArgs e)//actualizar data grid view
        {
            dataProveedor.DataSource = proveedores;
            dataProveedor.AutoGenerateColumns = true;
        }
        //----------------------------------------------------ESTADO--------------------------------------------------->

        private void dataProveedor_CellValueChanged(object sender, DataGridViewCellEventArgs e)//cambio del valor de la celda de estado
        {
            if (e.ColumnIndex == dataProveedor.Columns["EstadoProveedor"].Index && e.RowIndex >= 0)
            {
                bool nuevoEstado = (bool)dataProveedor[e.ColumnIndex, e.RowIndex].Value; 
                int idProveedor = (int)dataProveedor.Rows[e.RowIndex].Cells["IdProveedor"].Value;
                ActualizarEstadoProveedor(idProveedor, nuevoEstado);
            }
        
        }

        //--------------------------------------------actualiza el estado---------------------------------------------->
        private void ActualizarEstadoProveedor(int idProveedor, bool nuevoEstado)//actualizar estado del proveedor
        {
            try
            {
                using (var context = new BdAutoNovaContext())
                {
                    var proveedor = context.Proveedors.Find(idProveedor);//busca proveedor por id
                    if (proveedor != null)
                    {
                        proveedor.EstadoProveedor = nuevoEstado;
                        context.SaveChanges();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al actualizar el estado del proveedor: {ex.Message}");
            }
        }

        //...............................lee el estado en el data grid view
        private void dataProveedor_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
         
            if (dataProveedor.IsCurrentCellDirty)
            {
               
                dataProveedor.CommitEdit(DataGridViewDataErrorContexts.Commit);//cambia el estado en el data
            }
        }
    }

}
//:)