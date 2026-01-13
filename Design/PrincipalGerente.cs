using AutoNova_System.Modelos;
using AutoNova_System.Operaciones;
using FontAwesome.Sharp;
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
    public partial class PrincipalGerente : Form
    {
        private IconButton currentBtn;
        private Panel leftBorderBtn;

        public PrincipalGerente()
        {
            InitializeComponent();
            //........cargar el nombre de usuario..........
            lblUsuario.Text = $"Usuario: {SesionUsuario.NombreUsuario}";

            dataVehiculo.ColumnHeadersDefaultCellStyle.Font = new Font("Times New Roman", 10, FontStyle.Bold);
            this.StartPosition = FormStartPosition.CenterScreen;
            //Desactivar el botón de maximizar
            this.MaximizeBox = false;
            //Fijar el tamaño del formulario para que no sea redimensionable
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            leftBorderBtn = new Panel();
            leftBorderBtn.Size = new Size(7, 68);
            panelMenu.Controls.Add(leftBorderBtn);
        }


        //------------------------------------------------------> BOTONES DESIGN<------------------------------------
        private void ActivateButton(object senderBtn, System.Drawing.Color color)
        {
            if (currentBtn != null)
            {
                DisableButton();
                currentBtn = (IconButton)senderBtn;
                currentBtn.BackColor = System.Drawing.Color.FromArgb(70, 130, 180);
                currentBtn.ForeColor = color;
                currentBtn.TextAlign = ContentAlignment.MiddleCenter;
                currentBtn.IconColor = color;
                currentBtn.TextImageRelation = TextImageRelation.TextBeforeImage;
                currentBtn.ImageAlign = ContentAlignment.MiddleRight;
                //left border button
                leftBorderBtn.BackColor = color;
                leftBorderBtn.Location = new Point(0, currentBtn.Location.Y);
                leftBorderBtn.Visible = true;
                leftBorderBtn.BringToFront();
            }
        }
        private void DisableButton()
        {
            if (currentBtn != null)
            {
                currentBtn.BackColor = System.Drawing.Color.FromArgb(75, 0, 130);
                currentBtn.ForeColor = SystemColors.ButtonHighlight;
                currentBtn.TextAlign = ContentAlignment.MiddleLeft;
                currentBtn.IconColor = SystemColors.ButtonHighlight;
                currentBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
                currentBtn.ImageAlign = ContentAlignment.MiddleLeft;
            }
        }

        //---------------------------------------------------------> ABRIR LOS DIFERENTES FORMULARIOS<--------------------------------------------
        private void iconButton4_Click(object sender, EventArgs e)//Gestion clientes
        {
            ActivateButton(sender, System.Drawing.Color.FromArgb(70, 130, 180));
            GestionCliente gestionCliente = new GestionCliente(TipoPantallaPrincipal.PrincipalGerente, this);
            gestionCliente.Show();
            this.Hide();
        }

        private void btnUsuario_Click(object sender, EventArgs e)//gestion usuarios
        {
            ActivateButton(sender, System.Drawing.Color.FromArgb(70, 130, 180));
            Facturacion facturacion = new Facturacion(Primary.PrincipalGerente, this);
            facturacion.Show();
            this.Hide();
        }

        private void btnReporte_Click(object sender, EventArgs e)//reportes
        {
            ActivateButton(sender, System.Drawing.Color.FromArgb(70, 130, 180));
            ReporteVenta reporte = new ReporteVenta(Screen.PrincipalGerente, this);
            reporte.Show();
            this.Hide();
        }

        private void btnCerrar_Click(object sender, EventArgs e)//cerrar la pantalla
        {
            MessageBox.Show("Ha cerrado sesión.", "Sesión cerrada", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ActivateButton(sender, System.Drawing.Color.FromArgb(70, 130, 180));
            Inicio inicio = new Inicio();
            inicio.Show();
            this.Hide();
        }

        //------------------------------------------------------------------VEHICULOS----------------------------------------------------------->

        BdAutoNovaContext context = new BdAutoNovaContext();//CONTEXTO BASE DE DATOS

        //INSTANCIAS OPERACIONES
        OperacionProveedor operaciones_p = new OperacionProveedor();
        OperacionVehiculo operaciones_v = new OperacionVehiculo();


        //LISTAS DE LOS VEHICULOS
        private List<VehiculoconProveedor> vehiculos;
        private List<Proveedor> proveedores;

        private void PrincipalGerente_Load(object sender, EventArgs e)
        {

            this.SuspendLayout();
            timer1.Start();//fecha y hora
            cargarVehiculos();//cargar los vehiculos
            vehiculos = operaciones_v.CargarVehiculo();
            //estilos para el data
            dataVehiculo.EnableHeadersVisualStyles = false;
            dataVehiculo.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.SlateBlue;
            dataVehiculo.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            dataVehiculo.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.DarkCyan;
            dataVehiculo.RowHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.DarkCyan;
            dataVehiculo.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.SlateBlue;
            dataVehiculo.Columns["VIN"].Width = 150;
            //ocultar id
            dataVehiculo.Columns["IdVehiculo"].Visible = false;
            this.ResumeLayout(false);//maneja el glitch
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

        //METODOS
        public void cargarVehiculos()
        {
            dataVehiculo.DataSource = operaciones_v.CargarVehiculo();
            dataVehiculo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dataVehiculo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataVehiculo.Columns["Precio"].DefaultCellStyle.FormatProvider = new CultureInfo("en-US");
            dataVehiculo.Columns["Precio"].DefaultCellStyle.Format = "C2";
        }

        //----------------------------------------------------FILTRAR----------------------------------------------------------------->
        private List<VehiculoconProveedor> FiltrarVehiculos(string textoFiltro)
        {
            List<VehiculoconProveedor> vehiculosFiltrados = new List<VehiculoconProveedor>();  //lista para los vehiculos filtrados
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

        //---------------------------ACTUALIZAR---------------------------------->
        private void btnActualizar_Click(object sender, EventArgs e)
        {
            dataVehiculo.DataSource = null;
            dataVehiculo.DataSource = vehiculos;
            dataVehiculo.AutoGenerateColumns = true;
        }


        //.................Evento fecha y hora..............
        private void timer1_Tick(object sender, EventArgs e)
        {
            lblDateTime.Text = DateTime.Now.ToString("dd-MMM-yyyy  hh:mm:ss tt");
        }
    }
}

//:)