using AutoNova_System.Modelos;
using AutoNova_System.Operaciones;
using AutoNova_System.Validaciones;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

//:)
namespace AutoNova_System.Design
{
    public partial class VisualizarVehiculo : Form
    {
        //Evento para la seleccion del vin
        public event Action<string> VinSeleccionadoEvent;

        public VisualizarVehiculo()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            //Desactivar el botón de maximizar
            this.MaximizeBox = false;
            //Fijar el tamaño del formulario para que no sea redimensionable
            this.FormBorderStyle = FormBorderStyle.FixedSingle;

        }

        //...............EVENTO LOAD............
        private void VisualizarVehiculo_Load(object sender, EventArgs e)
        {
            this.SuspendLayout();
            cargarVehiculos();
            vehiculos = operaciones_v.CargarVehiculo();

            //ESTILOS DATA
            dataVehiculo.EnableHeadersVisualStyles = false;
            dataVehiculo.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.SlateBlue;
            dataVehiculo.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            dataVehiculo.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.DarkCyan;
            dataVehiculo.RowHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.DarkCyan;
            dataVehiculo.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.SlateBlue;
            dataVehiculo.Columns["VIN"].Width = 110;
            dataVehiculo.Columns["Year"].Width = 40;
            dataVehiculo.Columns["Transmision"].Width = 90;
            dataVehiculo.Columns["Estado"].Width = 80;
            //ocultar id
            dataVehiculo.Columns["IdVehiculo"].Visible = false;
            dataVehiculo.DefaultCellStyle.Font = new Font("Times New Roman", 9);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        //INSTANCIA DE LA BASE DE DATOS
        BdAutoNovaContext context = new BdAutoNovaContext();

        //INSTANCIAS DE OPERACIONES
        OperacionProveedor operaciones_p = new OperacionProveedor();
        OperacionVehiculo operaciones_v = new OperacionVehiculo();

        //LISTAS
        private List<VehiculoconProveedor> vehiculos;
        private List<Proveedor> proveedores;

        //METODOS
        public void cargarVehiculos()
        {
            dataVehiculo.DataSource = operaciones_v.CargarVehiculo();
            dataVehiculo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dataVehiculo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataVehiculo.Columns["Precio"].DefaultCellStyle.FormatProvider = new CultureInfo("en-US");
            dataVehiculo.Columns["Precio"].DefaultCellStyle.Format = "C2";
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


        //----------------------------------------------------FILTRAR-----------------------------------------------------------------
        private List<VehiculoconProveedor> FiltrarVehiculos(string textoFiltro)
        {
            List<VehiculoconProveedor> vehiculosFiltrados = new List<VehiculoconProveedor>();//creacion de la lista para filtrados
            try
            {

                var vehiculos = context.Vehiculos
                    .Include(v => v.IdProveedorNavigation)
                    .Include(v => v.IdMarcaNavigation)
                    .Include(v => v.IdModeloNavigation)
                    .Include(v => v.IdTipoNavigation)
                    .Include(v => v.IdTransmisionNavigation)
                    .ToList();

                string textoFiltroLower = textoFiltro.ToLower();

                var vehiculosFiltradosTemp = vehiculos.Where(v =>
                    v.Color.ToLower().Contains(textoFiltroLower) ||
                    v.Year.ToString().Contains(textoFiltroLower) ||
                    v.IdVehiculo.ToString().Contains(textoFiltroLower) ||
                    v.Precio.ToString().Contains(textoFiltroLower) ||
                    v.Estado.ToString().Contains(textoFiltroLower) ||
                    v.Vin.ToString().Contains(textoFiltroLower) ||
                    v.Estado.ToLower().Contains(textoFiltroLower) ||
                    v.IdMarcaNavigation.NombreMarca.ToLower().Contains(textoFiltroLower) ||
                    v.IdModeloNavigation.NombreModelo.ToLower().Contains(textoFiltroLower) ||
                    v.IdTipoNavigation.NombreTipo.ToLower().Contains(textoFiltroLower) ||
                    v.IdTransmisionNavigation.NombreTransmision.ToLower().Contains(textoFiltroLower) ||
                    v.IdProveedorNavigation.NombreProveedor.ToLower().Contains(textoFiltroLower)
                );

                vehiculosFiltrados = vehiculosFiltradosTemp.Select(v => new VehiculoconProveedor
                {
                    Color = v.Color,
                    Precio = v.Precio,
                    Year = v.Year,
                    Estado = v.Estado,
                    Vin = v.Vin,
                    Tipo = v.IdTipoNavigation.NombreTipo,
                    Transmision = v.IdTransmisionNavigation.NombreTransmision,
                    Marca = v.IdMarcaNavigation.NombreMarca,
                    Modelo = v.IdModeloNavigation.NombreModelo,
                    Proveedor = v.IdProveedorNavigation.NombreProveedor
                }).ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al filtrar los vehículos: {ex.Message}", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return vehiculosFiltrados;
        }


        private void txtFiltrar_TextChanged(object sender, EventArgs e)
        {
            string textoFiltro = txtFiltrar.Text;
            List<VehiculoconProveedor> vehiculosFiltrados = FiltrarVehiculos(textoFiltro);

            //Actualizar el DataGridView o cualquier otro control para mostrar los resultados filtrados
            dataVehiculo.DataSource = vehiculosFiltrados;
            FiltrarVehiculos(txtFiltrar.Text);
        }

        //----------------------------------------------------REGRESAR---------------------------------------------------------------
        private void btnRegresar_Click(object sender, EventArgs e)//REGRESAR A FACTURACION
        {
            this.Hide();
        }
        //----------------------------------------------------ACTUALIZZAR---------------------------------------------------------------
        private void btnActualizar_Click(object sender, EventArgs e)
        {
            dataVehiculo.DataSource = null;
            dataVehiculo.DataSource = vehiculos;
            dataVehiculo.AutoGenerateColumns = true;
        }
   
        //.............................SELECCION DEL VIN............EVENTO....................
        private void dataVehiculo_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                //obtiene el vin
                string vinSeleccionado = dataVehiculo.Rows[e.RowIndex].Cells["Vin"].Value?.ToString();

                //pasa el vin a facturacion
                VinSeleccionadoEvent?.Invoke(vinSeleccionado);

                //cierra el formulario despues de hacer la consulta
                this.Close();
            }
        }
    }
}


//:)