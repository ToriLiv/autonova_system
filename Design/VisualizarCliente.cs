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
namespace AutoNova_System.Design
{
    public partial class VisualizarCliente : Form
    {
        //evento para seleccionar el dui
        public event Action<string> DuiSeleccionadoEvent;

        public VisualizarCliente()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            //Desactivar el botón de maximizar
            this.MaximizeBox = false;
            //Fijar el tamaño del formulario para que no sea redimensionable
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
        }

        //INSTANCIAS Y LISTAS
        BdAutoNovaContext context = new BdAutoNovaContext();//instancia de la base de datos
        OperacionCliente operacioncliente = new OperacionCliente();//operaciones
        private List<Cliente> clientes;//lista que carga los clientes

        //----------------------------------------------------OPERACIONES----------------------------------------------------------------->

        public void cargarCliente()//metodo para cargar y mostrar los datos de los clientes en el datagridview
        {
            dataCliente.DataSource = operacioncliente.CargarCliente();
            dataCliente.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dataCliente.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataCliente.Columns["Facturas"].Visible = false;
            dataCliente.Columns["NombreCliente"].HeaderText = "Nombre";
            dataCliente.Columns["IdCliente"].HeaderText = "ID";
            dataCliente.Columns["ApellidoCliente"].HeaderText = "Apellido";
            dataCliente.Columns["DuiCliente"].HeaderText = "DUI";
            dataCliente.Columns["CorreCliente"].HeaderText = "Correo";
            dataCliente.Columns["TelefonoCliente"].HeaderText = "Telefono";
            dataCliente.Columns["DireccionCliente"].HeaderText = "Direccion";
        }

        private void VisualizarCliente_Load(object sender, EventArgs e)
        {
            this.SuspendLayout();
            cargarCliente();
            clientes = operacioncliente.CargarCliente();
            dataCliente.ClearSelection();

            //data grid view estilo
            dataCliente.EnableHeadersVisualStyles = false;
            dataCliente.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.SlateBlue;
            dataCliente.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            dataCliente.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.DarkCyan;
            dataCliente.RowHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.DarkCyan;
            dataCliente.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.SlateBlue;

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


        //----------------------------------------------------FILTRAR----------------------------------------------------------------->
        private List<Cliente> filtrados = new List<Cliente>();//lista de clientes filtrados

        private void FiltrarClientes(string filtro)
        {
            filtro = txtFiltrar.Text.ToLower();
            clientes = context.Clientes.ToList();

            if (!string.IsNullOrWhiteSpace(filtro))
            {
                filtrados = clientes.Where(cliente =>
                    cliente.NombreCliente.ToLower().Contains(filtro) ||  //se cuenta con todos los filtros
                    cliente.DireccionCliente.ToLower().Contains(filtro) ||
                    cliente.DuiCliente.ToLower().Contains(filtro) ||
                    cliente.TelefonoCliente.ToLower().Contains(filtro) ||
                    cliente.CorreCliente.ToLower().Contains(filtro) ||
                    cliente.ApellidoCliente.ToLower().Contains(filtro))
                    .ToList();

                if (filtrados.Any())
                {
                    dataCliente.DataSource = filtrados;
                }
                else
                {

                    dataCliente.DataSource = new List<Cliente>();
                }
            }
            else
            {

                dataCliente.DataSource = clientes;//si no hay filtros cargamos los clientes normalmente
            }
        }

        private void txtFiltrar_TextChanged(object sender, EventArgs e)
        {
            FiltrarClientes(txtFiltrar.Text);
        }

        //---------------------------------------------ACTUALIZAR------------------------------------------------->
        private void btnActualizar_Click(object sender, EventArgs e)
        {
            clientes = context.Clientes.ToList();
            dataCliente.DataSource = null;
            dataCliente.DataSource = clientes;
            dataCliente.AutoGenerateColumns = true;
            cargarCliente();
        }

        
        //......................regresar al formulario de facturacion...................
        private void btnRegresar_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        //.................................SELECCIONAR EN EL DATA GRID........................
        private void dataCliente_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                //obtiene el dui
                string DuiSeleccionado = dataCliente.Rows[e.RowIndex].Cells["DuiCliente"].Value?.ToString();

                //manda el dui a facturacion
                DuiSeleccionadoEvent?.Invoke(DuiSeleccionado);

                //cierra el formulario despues de la consulta
                this.Close();
            }
        }
    }
}
