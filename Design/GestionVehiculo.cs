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
using AutoNova_System.Modelos;
using AutoNova_System.Validaciones;
using Microsoft.EntityFrameworkCore;
using AutoNova_System.Reportes;
using System.Globalization;

//:)
namespace AutoNova_System.Design
{
    public enum Principal //identificar las pantallas
    {
        PrincipalAdministrador
    }
    public partial class GestionVehiculo : Form
    {
        private Principal pantallaOrigen; //almacena pantalla principal
        private Form formPadre; //almacena formulario padre

        public GestionVehiculo(Principal origen, Form padre)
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

        //INSTANCIAS de clases para manejar operaciones y validaciones
        OperacionProveedor operaciones_p = new OperacionProveedor();
        OperacionMarca operaciones_m = new OperacionMarca();
        OperacionVehiculo operaciones_v = new OperacionVehiculo();
        OperacionModelo operaciones_mo = new OperacionModelo();
        ValidaVehiculo validaciones = new ValidaVehiculo();

        //LISTAS para almacenar los vehiculos tambien otras listas para almacenar otras entidades
        private List<VehiculoconProveedor> vehiculos;
        private List<Proveedor> proveedores;
        private List<Marca> marcas;
        private List<Modelo> modelos;

        //-------------------------NAVEGACION PARA REGRESAR A LA PRINCIPAL CORRECTA----------------------->
        private void VolverAPantallaPrincipal()
        {
            switch (pantallaOrigen)
            {
                case Principal.PrincipalAdministrador:
                    PrincipalAdministrador principalAdministrador = new PrincipalAdministrador();
                    principalAdministrador.Show();
                    break;
            }
            this.Close();//cierra este formulario
        }

        //----------------------------------------CARGAR VEHICULOS--------------------------------------->
        public void cargarVehiculos()//metodo para cargar los vehiculos en el data y ajustar las vistas
        {
                dataVehiculo.DataSource = operaciones_v.CargarVehiculo();
                dataVehiculo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                dataVehiculo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dataVehiculo.Columns["Precio"].DefaultCellStyle.FormatProvider = new CultureInfo("en-US");
                dataVehiculo.Columns["Precio"].DefaultCellStyle.Format = "C2";         
        }

        //--------------------------------------CARGAR PROVEEODRES ACTIVOS------------------------------->
        public void cargarProveedores() //metodo para cargar proveedores activos en el combo
        {
            var proveedoresActivos = operaciones_v.CargarProveedoresActivos();
            cmbProveedor.DataSource = proveedoresActivos;
            cmbProveedor.DisplayMember = "NombreProveedor";
            cmbProveedor.ValueMember = "IdProveedor";
        }
        //--------------------------------------CARGAR MARCAS ACTIVAS------------------------------------>
        public void cargarMarcas()//metodo para cargar marcas activas en el combo
        {
            var marcasActivos = operaciones_v.CargarMarcasActivos();
            cmbMarca.DataSource = marcasActivos;
            cmbMarca.DisplayMember = "NombreMarca";
            cmbMarca.ValueMember = "IdMarca";
        }

        //--------------------------------------CARGAR MODELOS ACTIVOS----------------------------------->
        public void cargarModelos() //metodo para cargar modelos activos en el combo
        {
            var modelosActivos = operaciones_v.CargarModelosActivos();
            cmbModelo.DataSource = modelosActivos;
            cmbModelo.DisplayMember = "NombreModelo";
            cmbModelo.ValueMember = "IdModelo";
        }
        //MANDA A LLAMAR LOS METODOS
        private void GestionVehiculo_Load(object sender, EventArgs e)//evento para cargar el formulario inicializa
        {
            this.SuspendLayout();
            cargarProveedores();
            cargarMarcas();
            cargarVehiculos();
            cargarModelos();
            CargarTipo();
            CargarTransmision();
            vehiculos = operaciones_v.CargarVehiculo();
            var proveedores = operaciones_v.CargarProveedoresActivos();
            var marcas = operaciones_v.CargarMarcasActivos();
            var modelos = operaciones_v.CargarModelosActivos();

            //maximo de caracteres en el texbox del vin
            txtVin.MaxLength = 17;
            //data grid view estilo
            dataVehiculo.EnableHeadersVisualStyles = false;
            dataVehiculo.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.SlateBlue;
            dataVehiculo.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            dataVehiculo.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.DarkCyan;
            dataVehiculo.RowHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.DarkCyan;
            dataVehiculo.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.SlateBlue;
            dataVehiculo.Columns["IdVehiculo"].Width = 70;
            dataVehiculo.Columns["IdVehiculo"].HeaderText = "ID";
            dataVehiculo.Columns["VIN"].Width = 130;
            dataVehiculo.DefaultCellStyle.Font = new Font("Times New Roman", 9);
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

        //----------------------------------------------------TIPO---------------------------------------------->
        private void CargarTipo()//metodo para cargar tipos de vehiculo en el combo
        {
            using (var context = new BdAutoNovaContext())
            {
                var tipos = context.Tipos
                    .OrderBy(t => t.NombreTipo)
                    .ToList();
                cmbTipo.DataSource = tipos; 
                cmbTipo.DisplayMember = "NombreTipo";
                cmbTipo.ValueMember = "IdTipo";
                cmbTipo.SelectedIndex = 0;
            }
        }
        //----------------------------------------------------TRANAMISION---------------------------------------->
        private void CargarTransmision() //metodo para cargar transmision en el combo
        {
            using (var context = new BdAutoNovaContext())
            {
                var transmisiones = context.Transmisions
                    .OrderBy(t => t.NombreTransmision)
                    .ToList();
                cmbTransmision.DataSource = transmisiones;  
                cmbTransmision.DisplayMember = "NombreTransmision";
                cmbTransmision.ValueMember = "IdTransmision";
                cmbTransmision.SelectedIndex = 0;
            }
        }

        //----------------------------------------------------VIN ES UNIQUE-------------------------------------------->
        public bool VerificarVinExistente(string vin)
        {
            return context.Vehiculos.Any(v => v.Vin == vin);
        }
        //.........................................validacion para los comboboxes...................................
        private bool ValidarComboBoxes()
        {
            //Lista de ComboBoxes a validar
            ComboBox[] comboBoxes = { cmbTipo, cmbModelo, cmbMarca, cmbTransmision, cmbProveedor };
            foreach (ComboBox comboBox in comboBoxes)
            {
                //Verificar si el ComboBox está vacío o tiene el texto predeterminado
                if (string.IsNullOrEmpty(comboBox.Text) || comboBox.Text == "Selecciona una opción...")
                {
                    MessageBox.Show("Por favor, selecciona una opción en todos los campos.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return true;
                }
            }
            return false;
        }

        //----------------------------------------------------AGREGAR--------------------------------------------->
        private void btnAgregar_Click(object sender, EventArgs e)//evento para agregar vehiculos
        {
            if (ValidarComboBoxes())
            {
                return;
            }
            if (validaciones.CamposVacios(txtColor, txtVin, txtYear, txtPrecio))
            {
                string vin = txtVin.Text;
                if (!validaciones.ValidarVin(vin))
                {
                    MessageBox.Show("El VIN debe tener exactamente 17 caracteres.", "Error de Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!validaciones.ValidacionPrecio(txtPrecio))
                {
                    return;
                }
                if (!validaciones.ValidacionYear(txtYear))
                {
                    return;
                }
                if (!validaciones.ValidarSoloLetras(txtColor))
                {
                    return;
                }

                //Verificar si el VIN ya existe en la base de datos
                bool vinExiste = VerificarVinExistente(vin);
                if (vinExiste)
                {
                    MessageBox.Show("Error: Ya existe un vehículo con el mismo VIN.", "Error de Duplicación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                //Confirmación
                DialogResult resultado = MessageBox.Show("¿Está seguro que desea agregar este vehículo?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (resultado == DialogResult.Yes)
                {
                    try
                    {
                        //Agregar vehículo
                        Vehiculo nuevo_vehiculo = new Vehiculo  //crea un nuevo objeto vehiculo y lo agrega
                        {
                            Vin = txtVin.Text,
                            Color = txtColor.Text,
                            Precio = decimal.Parse(txtPrecio.Text),
                            Year = int.Parse(txtYear.Text),
                            IdProveedor = Convert.ToInt32(cmbProveedor.SelectedValue),
                            IdMarca = Convert.ToInt32(cmbMarca.SelectedValue),
                            IdModelo = Convert.ToInt32(cmbModelo.SelectedValue),
                            IdTipo = Convert.ToInt32(cmbTipo.SelectedValue),
                            IdTransmision = Convert.ToInt32(cmbTransmision.SelectedValue)
                        };

                        operaciones_v.Agregar(nuevo_vehiculo); //manda a llamar metodo para agregar
                        MessageBox.Show("Vehículo agregado con éxito.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        cargarVehiculos();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error inesperado: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Operación cancelada", "Cancelado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }

        }

        //----------------------------------------------------MODIFICAR------------------------------------------------------->

        private void btnEditar_Click(object sender, EventArgs e)//evento para editar vehiculos
        {
            if (ValidarComboBoxes())    //solo se pueden editar vehiculos en stock
            {
                return;
            }
            if (validaciones.CamposVacios(txtColor, txtVin, txtYear, txtPrecio))
            {
                string vin = txtVin.Text;
                if (!validaciones.ValidarVin(vin))
                {
                    MessageBox.Show("El VIN debe tener exactamente 17 caracteres.", "Error de Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!validaciones.ValidacionPrecio(txtPrecio))
                {
                    return;
                }
                if (!validaciones.ValidacionYear(txtYear))
                {
                    return;
                }
                if (!validaciones.ValidarSoloLetras(txtColor))
                {
                    return;
                }
                //Confirmacion
                DialogResult resultado = MessageBox.Show("¿Está seguro que desea modificar este vehículo?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (resultado == DialogResult.Yes)
                {
                    try
                    {
                        //Modificar vehículo
                        Vehiculo modificado_vehiculo = new Vehiculo
                        {
                            IdVehiculo = int.Parse(txtIdVehiculo.Text),
                            Vin = txtVin.Text,
                            Color = txtColor.Text,
                            Precio = decimal.Parse(txtPrecio.Text),
                            Year = int.Parse(txtYear.Text),
                            IdProveedor = Convert.ToInt32(cmbProveedor.SelectedValue),
                            IdMarca = Convert.ToInt32(cmbMarca.SelectedValue),
                            IdModelo = Convert.ToInt32(cmbModelo.SelectedValue),
                            IdTipo = Convert.ToInt32(cmbTipo.SelectedValue),
                            IdTransmision = Convert.ToInt32(cmbTransmision.SelectedValue)
                        };
                        operaciones_v.Modificar(modificado_vehiculo);//manda a llamar metodo para editar vehiculos
                        cargarVehiculos();
                    }
                    catch (DbUpdateException ex)
                    {
                        if (ex.InnerException != null && ex.InnerException.Message.Contains("UNIQUE"))
                        {
                            MessageBox.Show("Error: Ya existe un vehículo con el mismo VIN.", "Error de Duplicación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                        else
                        {
                            MessageBox.Show($"Error al modificar el vehículo: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error inesperado: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Operación cancelada", "Cancelado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }

        }

        //----------------------------------------------------ELIMINAR------------------------------------------------------->

        private void btnEliminar_Click(object sender, EventArgs e)//evento para eliminar vehiculo
        {
            if (!validaciones.VaciosEliminar(txtIdVehiculo))//ojo solo se peuden eliminar vehiculos en stock
            {
                DialogResult resultado = MessageBox.Show("Esta seguro que desea eliminar este vehiculo?", "Confirmacion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (resultado == DialogResult.Yes)
                {
                    int id = int.Parse(txtIdVehiculo.Text);
                    operaciones_v.Eliminar(id);
                    cargarVehiculos();
                }
                else
                {
                    MessageBox.Show("Operacion cancelada", "Cancelado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        //----------------------------------------------------FINALIZAR------------------------------------------------------->
        private void btnFinalizar_Click(object sender, EventArgs e)//regresar a la pantalla principal
        {
            VolverAPantallaPrincipal();
        }

        //----------------------------------------------------ACTUALIZAR------------------------------------------------------->
        private void btnActualizar_Click(object sender, EventArgs e)//actualizar el data
        {
            dataVehiculo.DataSource = null;  
            dataVehiculo.DataSource = vehiculos;
            dataVehiculo.AutoGenerateColumns = true;
        }

        //----------------------------------------------------FILTRAR---------------------------------------------------------->
        BdAutoNovaContext context = new BdAutoNovaContext();
        private List<VehiculoconProveedor> FiltrarVehiculos(string textoFiltro)
        {
            List<VehiculoconProveedor> vehiculosFiltrados = new List<VehiculoconProveedor>();
            try
            {
                var vehiculos = context.Vehiculos//foraneas
                    .Include(v => v.IdProveedorNavigation)
                    .Include(v => v.IdMarcaNavigation)
                    .Include(v => v.IdModeloNavigation)
                    .Include(v => v.IdTipoNavigation)
                    .Include(v => v.IdTransmisionNavigation)
                    .ToList();

                string textoFiltroLower = textoFiltro.ToLower();//filtrar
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
                    IdVehiculo = v.IdVehiculo,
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

        //-------------------------------------DATA GRID VIEW------------------------------------------->
        private void dataVehiculo_SelectionChanged(object sender, EventArgs e) //evento de seleccion en el data
        {
            if (dataVehiculo.SelectedRows.Count > 0)
            {
                DataGridViewRow filaSeleccionada = dataVehiculo.SelectedRows[0];
                txtIdVehiculo.Text = filaSeleccionada.Cells["IdVehiculo"].Value.ToString();
                txtVin.Text = filaSeleccionada.Cells["Vin"].Value.ToString();
                cmbTipo.Text = filaSeleccionada.Cells["Tipo"].Value.ToString();
                txtColor.Text = filaSeleccionada.Cells["Color"].Value.ToString();
                cmbModelo.Text = filaSeleccionada.Cells["Modelo"].Value.ToString();
                cmbMarca.Text = filaSeleccionada.Cells["Marca"].Value.ToString();
                cmbTransmision.Text = filaSeleccionada.Cells["Transmision"].Value.ToString();
                txtPrecio.Text = filaSeleccionada.Cells["Precio"].Value.ToString();
                txtYear.Text = filaSeleccionada.Cells["Year"].Value.ToString();
                cmbProveedor.Text = filaSeleccionada.Cells["Proveedor"].Value.ToString();
            }
            else
            {
                dataVehiculo.ClearSelection(); //no selecciona nada
                txtColor.Clear();
                txtPrecio.Clear();
                txtYear.Clear();
                txtVin.Clear();
            }
        }
        private void txtFiltrar_TextChanged(object sender, EventArgs e)
        {
            string textoFiltro = txtFiltrar.Text;
            List<VehiculoconProveedor> vehiculosFiltrados = FiltrarVehiculos(textoFiltro);
            //Actualizar el DataGridView o cualquier otro control para mostrar los resultados filtrados
            dataVehiculo.DataSource = vehiculosFiltrados;
            FiltrarVehiculos(txtFiltrar.Text);
        }
   
        //---------------------------------------GENERAR REPORTE--------------------------------------->
        private void reporteVehiculo_Click(object sender, EventArgs e)
        {
            DialogResult resultado = MessageBox.Show("¿Estás seguro de que deseas generar el reporte de vehiculos?", "Confirmar acción", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                Pdf_Vehiculo reportes = new Pdf_Vehiculo();//genera el reporte con algunas caracteristicas de los vehiculos
                reportes.ReporteVehiculos(dataVehiculo);
            }
            else
            {
                MessageBox.Show("El reporte no fue generado.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

        }
    }
}

//:)