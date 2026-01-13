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
using System.Windows.Media;
using AutoNova_System.Modelos;
using AutoNova_System.Operaciones;
using FontAwesome.Sharp;
using Microsoft.EntityFrameworkCore;

//:)
namespace AutoNova_System.Design
{
    public partial class PrincipalAdministrador : Form
    {
        private IconButton currentBtn;//botones
        private Panel leftBorderBtn;
        public PrincipalAdministrador()
        {
            InitializeComponent();

            //..................cargar el nombre de usuario..............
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

        //------------------------------------------------------> BOTONES DESIGN<--------------------------------------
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



        //-----------------------------------------> ABRIR LOS DIFERENTES FORMULARIOS----------------------------->


        private void btnVehiculo_Click(object sender, EventArgs e)  //gestion vehiculos
        {
            ActivateButton(sender, System.Drawing.Color.FromArgb(70, 130, 180));
            GestionVehiculo gestionVehiculo = new GestionVehiculo(Principal.PrincipalAdministrador, this);
            gestionVehiculo.Show();
            this.Hide();
        }

        private void btnCliente_Click(object sender, EventArgs e) //gestion clientes
        {
            ActivateButton(sender, System.Drawing.Color.FromArgb(70, 130, 180));
            GestionCliente gestionCliente = new GestionCliente(TipoPantallaPrincipal.PrincipalAdministrador, this);
            gestionCliente.Show();
            this.Hide();
        }

        private void btnUsuario_Click(object sender, EventArgs e) //gestion usuario
        {
            ActivateButton(sender, System.Drawing.Color.FromArgb(70, 130, 180));
            GestionUsuario gestionUsuario = new GestionUsuario(ScreenPrincipal.PrincipalAdministrador, this);
            gestionUsuario.Show();
            this.Hide();
        }

        private void btnReporte_Click(object sender, EventArgs e) //reportes
        {
            ActivateButton(sender, System.Drawing.Color.FromArgb(70, 130, 180));
            ReporteVenta reporte = new ReporteVenta(Screen.PrincipalAdministrador, this);
            reporte.Show();
            this.Hide();
        }

        private void btnCerrar_Click(object sender, EventArgs e) //cerrar pantalla
        {
            MessageBox.Show("Ha cerrado sesión.", "Sesión cerrada", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ActivateButton(sender, System.Drawing.Color.FromArgb(70, 130, 180));
            Inicio inicio = new Inicio();
            inicio.Show();
            this.Hide();
        }

        private void btnProveedor_Click(object sender, EventArgs e) //gestion proveedoes
        {
            ActivateButton(sender, System.Drawing.Color.FromArgb(70, 130, 180));
            AgregarProveedor proveedor = new AgregarProveedor(PantallaPrincipal.PrincipalAdministrador, this);
            proveedor.Show();
            this.Hide();
        }

        private void btnVenta_Click(object sender, EventArgs e) //facturacion
        {
            ActivateButton(sender, System.Drawing.Color.FromArgb(70, 130, 180));
            Facturacion facturacion = new Facturacion(Primary.PrincipalAdministrador, this);
            facturacion.Show();
            this.Hide();
        }

        private void btnMarca_Click(object sender, EventArgs e) //gestion marca
        {
            ActivateButton(sender, System.Drawing.Color.FromArgb(70, 130, 180));
            AgregarMarca agregarmarca = new AgregarMarca(Prim.PrincipalAdministrador, this);
            agregarmarca.Show();
            this.Hide();
        }

        private void btnModelo_Click(object sender, EventArgs e) //gestion modelo
        {
            ActivateButton(sender, System.Drawing.Color.FromArgb(70, 130, 180));
            AgregarModelo agregarmodelo = new AgregarModelo(Pri.PrincipalAdministrador, this);
            agregarmodelo.Show();
            this.Hide();
        }

        //------------------------------------------------------------------VEHICULOS----------------------------------------------------------->

        BdAutoNovaContext context = new BdAutoNovaContext(); //instancia base de datos

        //INSTANCIAS OPERACIONES
        OperacionProveedor operaciones_p = new OperacionProveedor();
        OperacionVehiculo operaciones_v = new OperacionVehiculo();


        //LISTAS PARA CARGAR LOS VEHICULOS
        private List<VehiculoconProveedor> vehiculos;
        private List<Proveedor> proveedores;

        private void PrincipalAdministrador_Load(object sender, EventArgs e)
        {
            this.SuspendLayout();//manejar el glitch
            timer1.Start();//reloj y fecha
            cargarVehiculos();//CARGAR VEHICULOS
            vehiculos = operaciones_v.CargarVehiculo();

            //Estilos data grid
            dataVehiculo.EnableHeadersVisualStyles = false;
            dataVehiculo.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.SlateBlue;
            dataVehiculo.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            dataVehiculo.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.DarkCyan;
            dataVehiculo.RowHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.DarkCyan;
            dataVehiculo.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.SlateBlue;
            dataVehiculo.Columns["VIN"].Width = 150;
            //ocultar id
            dataVehiculo.Columns["IdVehiculo"].Visible = false;
            this.ResumeLayout(false);
            this.PerformLayout();//maneja el glitch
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


        //=========================================================METODOS====================================================
        public void cargarVehiculos()
        {
            dataVehiculo.DataSource = operaciones_v.CargarVehiculo();
            dataVehiculo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dataVehiculo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataVehiculo.Columns["Precio"].DefaultCellStyle.FormatProvider = new CultureInfo("en-US");
            dataVehiculo.Columns["Precio"].DefaultCellStyle.Format = "C2";
            dataVehiculo.Columns["Year"].HeaderText = "Año";

        }
        //----------------------------------------------------FILTRAR-----------------------------------------------------------------


        private List<VehiculoconProveedor> FiltrarVehiculos(string textoFiltro)
        {
            List<VehiculoconProveedor> vehiculosFiltrados = new List<VehiculoconProveedor>(); //lista para los vehiculos filtrados
            try
            {

                var vehiculos = context.Vehiculos   //FORANEAS
                    .Include(v => v.IdProveedorNavigation)
                    .Include(v => v.IdMarcaNavigation)
                    .Include(v => v.IdModeloNavigation)
                    .Include(v => v.IdTipoNavigation)
                    .Include(v => v.IdTransmisionNavigation)
                    .ToList();

                string textoFiltroLower = textoFiltro.ToLower();

                var vehiculosFiltradosTemp = vehiculos.Where(v =>
                    v.Color.ToLower().Contains(textoFiltroLower) ||   //FILTRA TODOS LOS CAMPOS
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
                    //DEVUELVE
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

        //----------------------------------------------------ACTUALIZAR--------------------------------------------------------->

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            dataVehiculo.DataSource = null;
            dataVehiculo.DataSource = vehiculos;
            dataVehiculo.AutoGenerateColumns = true;
        }


        //..........evento reloj y fecha............
        private void timer1_Tick(object sender, EventArgs e)
        {
            lblDateTime.Text = DateTime.Now.ToString("dd-MMM-yyyy  hh:mm:ss tt");
        }
    }
}

//:)