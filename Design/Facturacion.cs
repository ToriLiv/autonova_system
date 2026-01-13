using AutoNova_System.Modelos;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic.ApplicationServices;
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
using AutoNova_System.Validaciones;
using AutoNova_System.Reportes;
using AutoNova_System.Operaciones;
using System.Drawing.Printing;
using System.Windows.Documents;
using iTextSharp.text;//libreria para reporte de factura
using iTextSharp.text.pdf;
using System.IO;

//:)
namespace AutoNova_System.Design
{
    public enum Primary//pantallas principales del sistema
    {
        PrincipalVendedor,
        PrincipalGerente,
        PrincipalAdministrador
    }
    public partial class Facturacion : Form
    {
        //**************************************CALCULO DE CUOTAS***********************************
        private decimal tasaInteresAnual = 5m; //5% anual
        private decimal primaPorcentaje = 0.2m;//20% de prima
        //******************************************************************************************

        private Primary pantallaOrigen;
        private Form formPadre;
        //...........constructor para inicializar el formulario......
        public Facturacion(Primary origen, Form padre)//parametros origen y formulario padre
        {
            InitializeComponent();
            pantallaOrigen = origen;
            formPadre = padre;
            this.StartPosition = FormStartPosition.CenterScreen;
            //Desactivar el botón de maximizar
            this.MaximizeBox = false;
            //Fijar el tamaño del formulario para que no sea redimensionable
            this.FormBorderStyle = FormBorderStyle.FixedSingle;

            //llenar el ComboBox con las opciones de plazo
            cmbPlazo.SelectedIndexChanged += cmbPlazo_SelectedIndexChanged; //asegurarme de disparar el evento
            cmbPlazo.Items.AddRange(new object[] { 3, 6, 12, 24, 36 }); //rangos de meses para el combobox
        }

        //instancias y listas
        BdAutoNovaContext context = new BdAutoNovaContext();
        ValidaFactura validafactura = new ValidaFactura(); //validacion
        private List<VehiculoconProveedor> vehiculos; //lista 

        //------------------------------------------NAVEGACION PARA REGRESAR A LA PRINCIPAL CORRECTA--------------------------------------->
        private void VolverAPantallaPrincipal()
        {
            switch (pantallaOrigen)
            {
                case Primary.PrincipalGerente: //pantalla principal gerente
                    PrincipalGerente principalGerente = new PrincipalGerente();
                    principalGerente.Show();
                    break;

                case Primary.PrincipalVendedor: //pantalla principal vendedor
                    PrincipalVendedor principalVendedor = new PrincipalVendedor();
                    principalVendedor.Show();
                    break;

                case Primary.PrincipalAdministrador: //pantalla principal administrador
                    PrincipalAdministrador principalAdministrador = new PrincipalAdministrador();
                    principalAdministrador.Show();
                    break;
            }
            this.Close();
        }

        //----------------------------------------------------VARIABLE PARA EL TOTAL----------------------------------------------->
        private decimal totalPrecio = 0;
        //----------------------------------------------------LLAMAR METODOS------------------------------------------------------->
        private void Facturacion_Load(object sender, EventArgs e)
        {
            this.SuspendLayout();
            ConfigurarColumnas();
            CargarVehiculosEnComboBox(); //carga los vehiculos
            CargarIdFactura(); //carga id factura
            CargarMetodoPago(); //carga metodos
            CargarClientesEnComboBox(); //carga clientes de la tabla clientes
            LimpiarCliente();
            cmbPlazo.SelectedIndex = 0;//asegura que no haya errores
            LimpiarCampos();
            //llama el evento
            cmbPlazo_SelectedIndexChanged(cmbPlazo, EventArgs.Empty);//manual
            //estilos para el data grid view
            dataFactura.EnableHeadersVisualStyles = false;
            dataFactura.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.SlateBlue;
            dataFactura.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            dataFactura.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.DarkCyan;
            dataFactura.RowHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.DarkCyan;
            dataFactura.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.SlateBlue;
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

        //----------------------------------------------------FINALIZAR------------------------------------------------------->
        private void btnFinalizar_Click(object sender, EventArgs e)
        {
            VolverAPantallaPrincipal();//regresa a la pantalla principal
        }
        //----------------------------------------------------DATA GRID VIEW--------------------------------------------------->
        private void CargarIdFactura()//carga el id de factua
        {
            var ultimoIdFactura = context.Facturas.OrderByDescending(f => f.IdFactura).FirstOrDefault()?.IdFactura ?? 0;
            txtIdFactura.Text = (ultimoIdFactura + 1).ToString(); //asigna el siguiente id
        }
        //crea el data grid view manualmente
        //metodo para las columnas del data grid
        private void ConfigurarColumnas()
        {
            dataFactura.Columns.Clear();
            dataFactura.Columns.Add("Vin", "Vin");
            dataFactura.Columns.Add("Modelo", "Modelo");
            dataFactura.Columns.Add("Marca", "Marca");
            dataFactura.Columns.Add("Color", "Color");
            dataFactura.Columns.Add("Precio", "Precio");
            dataFactura.Columns.Add("Year", "Año");
            dataFactura.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
        //----------------------------------------------------CARGAR LOS VEHICULOS--------------------------------------------->
        private void CargarVehiculosEnComboBox() //carga los vehiculos por medio del vin
        {
            try
            {
                //obtiene solo los vehiculos en stock
                var vehiculosConProveedor = context.Vehiculos
                    .Where(v => v.Estado == "En Stock")
                    .Select(v => new VehiculoconProveedor
                    {
                        IdVehiculo = v.IdVehiculo,
                        Vin = v.Vin,
                        Marca = v.IdMarcaNavigation.NombreMarca,
                        Modelo = v.IdModeloNavigation.NombreModelo,
                        Color = v.Color,
                        Precio = v.Precio,
                        Year = v.Year,
                    })
                    .OrderBy(v => v.Vin)
                    .ToList();
                if (vehiculosConProveedor.Any())
                {
                    //limpia el combobox antes de cargar de nuevo
                    cmbVehiculo.DataSource = null;
                    cmbVehiculo.Items.Clear();
                    cmbVehiculo.DisplayMember = "Vin";
                    cmbVehiculo.ValueMember = "IdVehiculo";
                    cmbVehiculo.DataSource = vehiculosConProveedor;
                }
                else
                {
                    MessageBox.Show("No hay vehículos disponibles en el inventario.", "Inventario vacío", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar el combo box: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        //------------------------------------------------------CARGAR LOS CLIENTES-------------------------------------------------------->
        private void CargarClientesEnComboBox()  //cargamos los clientes ya registrados en base al dui
        {
            try
            {
                var clientesOrdenados = context.Clientes
                    .OrderBy(c => c.DuiCliente)
                    .Select(c => new ClienteconDetalles
                    {
                        IdCliente = c.IdCliente,
                        NombreCliente = c.NombreCliente,
                        ApellidoCliente = c.ApellidoCliente,
                        DuiCliente = c.DuiCliente,
                        DireccionCliente = c.DireccionCliente,
                        CorreCliente = c.CorreCliente,
                        TelefonoCliente = c.TelefonoCliente
                    })
                    .ToList();
                if (clientesOrdenados.Any())
                {
                    cmbCliente.DataSource = clientesOrdenados;
                    cmbCliente.DisplayMember = "DuiCliente";//muestra los dui en el combobox
                    cmbCliente.ValueMember = "IdCliente";
                    cmbCliente.SelectedIndex = 0;
                }
                else
                {
                    MessageBox.Show("No hay clientes disponibles.", "Clientes no encontrados", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar el combo box de clientes: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        //----------------------------------------------------METODO PAGO------------------------------------------------------>
        private void CargarMetodoPago() //carga los metodos de pago de la base de datos
        {
            using (var context = new BdAutoNovaContext())
            {

                var metodosPago = context.MetodoPagos
               .OrderBy(mp => mp.NombreMetodoPago) //ordena por el nombre del método de pago
               .ToList();
                cmbMetodoPago.DataSource = context.MetodoPagos.ToList();
                cmbMetodoPago.DisplayMember = "NombreMetodoPago";//muestra los nombres en el combo
                cmbMetodoPago.ValueMember = "IdMetodoPago";
            }
        }
        //se carga directamente de la base de datos
        //----------------------------------------------------CONSULTA VEHICULOS------------------------------------------------------>
        private void btnVisualizar_Click(object sender, EventArgs e)//permite visualizar vehiculos en tiempo real
        {
            VisualizarVehiculo visualizarVehiculo = new VisualizarVehiculo();//para seleccionar el vin desde el data grid
            visualizarVehiculo.VinSeleccionadoEvent += VisualizarVehiculo_VinSeleccionadoEvent;
            visualizarVehiculo.Show();
        }
        //----------------------------------------------------CANCELAR LA VENTA------------------------------------------------------>
        private void iconButton7_Click(object sender, EventArgs e)//cancelar la transaccion
        {
            DialogResult result = MessageBox.Show("¿Está seguro de que desea cancelar la operación?", "Confirmar cancelación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                MessageBox.Show("Usted ha cancelado la operación", "Operación cancelada", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                VolverAPantallaPrincipal();
            }
        }
        //----------------------------------------------------MOSTRAR LOS DATOS EN EL TEXTBOX-------------------------------------------------->
        private void cmbVehiculo_SelectedIndexChanged(object sender, EventArgs e)//evento para la seleccion del combobox y autorellena
        {
            var vehiculoSeleccionado = cmbVehiculo.SelectedItem as VehiculoconProveedor;
            if (vehiculoSeleccionado != null)
            {
                txtVin.Text = vehiculoSeleccionado.Vin;
                txtModelo.Text = vehiculoSeleccionado.Modelo;
                txtMarca.Text = vehiculoSeleccionado.Marca;
                txtColor.Text = vehiculoSeleccionado.Color;
                txtPrecio.Text = vehiculoSeleccionado.Precio.ToString();
                txtYear.Text = vehiculoSeleccionado.Year.ToString();
            }
        } //autorellena los texbox con los datos correspondientes

        private void cmbCliente_SelectedIndexChanged(object sender, EventArgs e)//evento para seleccion del combox y autorellena
        {
            var clienteSeleccionado = cmbCliente.SelectedItem as ClienteconDetalles;

            if (clienteSeleccionado != null)
            {
                txtNombre.Text = clienteSeleccionado.NombreCliente;
                txtApellido.Text = clienteSeleccionado.ApellidoCliente;
                txtTelefono.Text = clienteSeleccionado.TelefonoCliente;
                txtDireccion.Text = clienteSeleccionado.DireccionCliente;
                txtDui.Text = clienteSeleccionado.DuiCliente.ToString();
                txtCorreo.Text = clienteSeleccionado.CorreCliente;
            }
        }
        //-------------------------------------------------------------------------------------------------------------------------->
        //VERIFICAR LOS DATOS
        private void VerificarDatos()
        {
            var count = context.Vehiculos.Count();
            MessageBox.Show($"Número de vehículos vendidos: {count}");
        }
        //***********************************************CALCULO CUOTASSSS****************************************************************
        //calculo de las cuotas en base a los plazos
        private void cmbPlazo_SelectedIndexChanged(object sender, EventArgs e)
        {
            //calculo cuotasss
            if ((int)cmbMetodoPago.SelectedValue != 1)//si es distinto al metodo de pago contado
            {
                string montoLimpio = txtMonto.Text.Replace("$", "").Trim();//va mostrando los calculos en los texbox
                if (decimal.TryParse(montoLimpio,
                    NumberStyles.Currency | NumberStyles.AllowDecimalPoint | NumberStyles.AllowThousands,
                    CultureInfo.GetCultureInfo("en-US"),
                    out decimal montoTotal))
                {
                    if (cmbPlazo.SelectedItem != null && int.TryParse(cmbPlazo.SelectedItem.ToString(), out int plazoMeses))
                    {
                        var (prima, saldoFinanciado, cuotaMensual) = CalcularCuotas(montoTotal, plazoMeses);
                        txtPrima.Text = prima.ToString("C2", CultureInfo.GetCultureInfo("en-US"));
                        txtSaldo.Text = saldoFinanciado.ToString("C2", CultureInfo.GetCultureInfo("en-US"));
                        txtCuota.Text = cuotaMensual.ToString("C2", CultureInfo.GetCultureInfo("en-US"));
                    }
                }
            }
        }
        //-------------------------------------------------metodo para calcular cuotas
        private (decimal Prima, decimal SaldoFinanciado, decimal CuotaMensual) CalcularCuotas(decimal montoTotal, int plazoMeses)
        {
            decimal prima = montoTotal * primaPorcentaje; //calculo prima
            decimal saldoFinanciado = montoTotal - prima; //calculo saldo financiado
            decimal tasaMensual = tasaInteresAnual / 12m / 100m; //calculo tasa mensual
            decimal factor = (decimal)Math.Pow(1 + (double)tasaMensual, plazoMeses);
            decimal cuotaMensual = saldoFinanciado * (tasaMensual * factor) / (factor - 1); //calculo para la cuota mensual
            return (prima, saldoFinanciado, cuotaMensual);//devuelve los calculos
        }
        //----------------------------------------------------AGREGAR------------------------------------------------------->
        private void AgregarVehiculo()//metodo para agregar los vehiculos al detalle de venta
        {
            try
            {
                if (string.IsNullOrEmpty(txtMarca.Text) || //todos los campos deben estar llenos
                   string.IsNullOrEmpty(txtModelo.Text) ||
                   string.IsNullOrEmpty(txtColor.Text) ||
                   string.IsNullOrEmpty(txtPrecio.Text) ||
                   string.IsNullOrEmpty(txtYear.Text))
                {
                    MessageBox.Show("Por favor, complete todos los campos", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                //variable para el precio
                if (!decimal.TryParse(txtPrecio.Text, out decimal precio))
                {
                    MessageBox.Show("Por favor, ingrese un precio válido", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                //AGREGA LOS VEHICULOS AL DATA GRID VIEW
                var vehiculoSeleccionado = (VehiculoconProveedor)cmbVehiculo.SelectedItem;
                if (vehiculoSeleccionado == null)
                {
                    MessageBox.Show("Por favor, seleccione un vehículo", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                //SE AGREGAN LAS FILAS AL DATAGRIDVIEW MANUALMETNE
                dataFactura.Rows.Add(
                    vehiculoSeleccionado.Vin,
                    vehiculoSeleccionado.Modelo,
                    vehiculoSeleccionado.Marca,
                    vehiculoSeleccionado.Color,
                    vehiculoSeleccionado.Precio,
                    vehiculoSeleccionado.Year
                );
                //.......................CALCULO DEL TOTAL....................
                totalPrecio += precio;
                txtMonto.Text = totalPrecio.ToString("C2", CultureInfo.GetCultureInfo("en-US"));
                //**********************************************************************************

                //En el caso del financiamiento 
                if (cmbPlazo.SelectedItem is int plazoMeses)
                {
                    var (prima, saldoFinanciado, cuotaMensual) = CalcularCuotas(totalPrecio, plazoMeses);
                    txtPrima.Text = prima.ToString("C2", CultureInfo.GetCultureInfo("en-US"));
                    txtSaldo.Text = saldoFinanciado.ToString("C2", CultureInfo.GetCultureInfo("en-US"));
                    txtCuota.Text = cuotaMensual.ToString("C2", CultureInfo.GetCultureInfo("en-US"));
                }
                //***********************************************************************************

                //va actualizado
                var listaVehiculos = (List<VehiculoconProveedor>)cmbVehiculo.DataSource;
                listaVehiculos.Remove(vehiculoSeleccionado);
                cmbVehiculo.DataSource = null;
                cmbVehiculo.DataSource = listaVehiculos;
                cmbVehiculo.DisplayMember = "Vin";
                cmbVehiculo.ValueMember = "IdVehiculo";

                //mensajes
                MessageBox.Show("Vehículo agregado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al agregar el vehículo: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        //----------------------------------------------------ELIMINAR------------------------------------------------------->
        private void EliminarVehiculo()//metodo para eliminar vehiculo del datagridview
        {
            try
            {
                //se necesita seleccionar para que se pueda eliminar
                if (dataFactura.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Por favor, seleccione un vehículo para eliminar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                //si se intenta eliminar la fila vacia para que no de error
                var filaSeleccionada = dataFactura.SelectedRows[0];
                if (filaSeleccionada.Cells[0].Value == null)
                {
                    MessageBox.Show("No se puede eliminar una fila vacía.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                //proceso de eliminar un vehiculo
                var resultado = MessageBox.Show("¿Está seguro de que desea eliminar este vehículo?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (resultado == DialogResult.Yes)
                {
                    var precioEliminado = Convert.ToDecimal(filaSeleccionada.Cells[4].Value);//toma el valor del precio
                    totalPrecio -= precioEliminado; //disminuye el total
                    txtMonto.Text = totalPrecio.ToString("C2", CultureInfo.GetCultureInfo("en-US"));

                    //en el caso de financiamiento************************************************************************
                    if (cmbPlazo.SelectedItem is int plazoMeses)
                    {
                        var (prima, saldoFinanciado, cuotaMensual) = CalcularCuotas(totalPrecio, plazoMeses);
                        txtPrima.Text = prima.ToString("C2", CultureInfo.GetCultureInfo("en-US"));
                        txtSaldo.Text = saldoFinanciado.ToString("C2", CultureInfo.GetCultureInfo("en-US"));
                        txtCuota.Text = cuotaMensual.ToString("C2", CultureInfo.GetCultureInfo("en-US"));
                    }
                    dataFactura.Rows.Remove(filaSeleccionada);
                    CargarVehiculosEnComboBox();//recarga el vehiculo en el combobox

                    MessageBox.Show("Vehículo eliminado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al eliminar el vehículo: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        //..........................LIMPIAR LOS CAMPOS DESPUES.....................
        private void LimpiarCampos()
        {
            txtMarca.Clear();
            txtModelo.Clear();
            txtColor.Clear();
            txtPrecio.Clear();
            txtYear.Clear();
            txtVin.Clear();
        }
        //----------------------------------------------------LLAMAR METODOS AGREGAR ELIMINAR-------------------------------------------------->
        private void iconButton5_Click_1(object sender, EventArgs e)
        {
            AgregarVehiculo();//llama al metodo de agregar
        }
        private void txtEliminar_Click(object sender, EventArgs e)
        {
            EliminarVehiculo();//llama al metodo de eliminar
        }
        //.........................combobox metodo de pago................validacion
        private bool ValidarMetodoPago()
        {
            if (string.IsNullOrEmpty(cmbMetodoPago.Text) || cmbMetodoPago.Text == "Selecciona una opción...")
            {
                MessageBox.Show("Por favor, selecciona un método de pago.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbMetodoPago.Focus();
                return true;
            }
            return false;
        }
        //==========================================================VENTA===============================================================

        private int? idFacturaGenerada; //variable que almacena el id de la factura generada
        private void btnVender_Click(object sender, EventArgs e)
        {
            //..............CONFIRMACION DE LA VENTA
            var confirmResult = MessageBox.Show(
                "¿Está seguro de que desea realizar la venta?","Confirmación de Venta",MessageBoxButtons.YesNo, MessageBoxIcon.Question
            );
            //SOLO CONTINUA SI EL USUARIO DICE QUE SI
            if (confirmResult != DialogResult.Yes)
            {
                return;
            }
            using (var context = new BdAutoNovaContext()) //................validaciones..............
            {
                if (validafactura.CamposVacios(txtNombre, txtApellido, txtTelefono, txtDui, txtDireccion, txtCorreo))//validaciones
                {
                    if (!validafactura.ValidarCorreo(txtCorreo))
                    {
                        return;
                    }
                    if (!validafactura.ValidarDui(txtDui))
                    {
                        MessageBox.Show("El formato del DUI no es válido. Debe ser 00000000-0.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    if (!validafactura.ValidarTelefono(txtTelefono))
                    {
                        MessageBox.Show("El formato del Telefono no es válido. Debe ser 0000-0000.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    if (!validafactura.ValidarSoloLetras(txtNombre, txtApellido))
                    {
                        return;
                    }
                    if (ValidarMetodoPago())
                    {
                        //detiene la ejecucion
                        return;
                    }
                    //..................se debe agregar al menos un vehiculo en la factura para continuar...............
                    if (dataFactura.Rows.Count == 0 || (dataFactura.Rows.Count == 1 && dataFactura.Rows[0].IsNewRow))
                    {
                        MessageBox.Show("Debe agregar al menos un vehículo a la factura antes de continuar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    //****si es financiamiento****
                    int metodoPagoSeleccionado = (int)cmbMetodoPago.SelectedValue;
                    if (metodoPagoSeleccionado != 1) //no es contado
                    {
                        if (cmbPlazo.SelectedIndex == -1) //necesita que se seleccion un plazo de meses
                        {
                            MessageBox.Show("Debe seleccionar un plazo para el financiamiento.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }
                    //..................INICIA UNA TRANSACCION PARA REALIZAR OPERACIONES EN LA BASE DE DATOS............
                    using (var transaction = context.Database.BeginTransaction())
                    {
                        try
                        {   
                            //***TABLA CLIENTES***

                            //Veririca si el cliente existe si no existe en la base lo agrega
                            var cliente = context.Clientes.FirstOrDefault(c => c.DuiCliente == txtDui.Text);
                            if (cliente == null)
                            {
                                cliente = new Cliente
                                {
                                    NombreCliente = txtNombre.Text,
                                    ApellidoCliente = txtApellido.Text,
                                    TelefonoCliente = txtTelefono.Text,
                                    DuiCliente = txtDui.Text,
                                    CorreCliente = txtCorreo.Text,
                                    DireccionCliente = txtDireccion.Text
                                };
                                context.Clientes.Add(cliente);
                            }
                            else
                            {
                                context.Clientes.Update(cliente);//si el cliente existe se actualizan sus datos
                            }
                            context.SaveChanges();
                            //------------------------------------------------------------------------------------------------------------------>
                            //monto total
                            decimal montoTotal;
                            if (!decimal.TryParse(txtMonto.Text, NumberStyles.Currency, CultureInfo.GetCultureInfo("en-US"), out montoTotal))
                            {
                                MessageBox.Show("El monto total no es válido", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }

                            //***TABLA FINANCIAMIENTO***

                            //se determina el metodo de pago seleccionado
                            Financiamiento financiamiento = null;

                            if (metodoPagoSeleccionado != 1) //si el metodo es distinto a contado se calcula el financiamiento
                            {
                                int plazoMeses = (int)cmbPlazo.SelectedItem; //plazo de los meses
                                var (prima, saldoFinanciado, cuotaMensual) = CalcularCuotas(montoTotal, plazoMeses); //metodo que hace los calculos

                                //TABLA FINANCIAMIENTO
                                financiamiento = new Financiamiento //se crea nuevo registro en la tabla financiamiento
                                {
                                    MontoFinanciamiento = montoTotal,
                                    Prima = prima,
                                    SaldoFinanciado = saldoFinanciado,
                                    TasaInteresAnual = tasaInteresAnual,
                                    PlazoMeses = plazoMeses,
                                    CuotaMensual = cuotaMensual,
                                };

                                //agrega financiamiento solo si es necesario 
                                context.Financiamientos.Add(financiamiento);
                            }
                            else
                            {
                                //financiamiento no necesario crea un objeto con valores de 0***
                                financiamiento = new Financiamiento
                                {
                                    MontoFinanciamiento = 0,
                                    Prima = 0,
                                    SaldoFinanciado = 0,
                                    TasaInteresAnual = 0,
                                    PlazoMeses = 0,
                                    CuotaMensual = 0
                                };

                                //se agrega el financiamiento con valores nulos en la base de datos
                                context.Financiamientos.Add(financiamiento);
                            }
                            //realiza todos los cambios
                            context.SaveChanges();
                            //------------------------------------------------------------------------------------------------------------------->

                            //****TABLA FACTURA****
                            var factura = new Factura
                            {
                                FechaFactura = DateOnly.FromDateTime(dtpFecha.Value),
                                MontoTotal = montoTotal,
                                IdCliente = cliente.IdCliente,
                                IdUsuario = SesionUsuario.IdUsuario,
                                IdMetodoPago = (int)cmbMetodoPago.SelectedValue,
                                IdFinanciamiento = financiamiento.IdFinanciamiento   //nuevo registro de factura
                            };
                            context.Facturas.Add(factura);
                            context.SaveChanges();
                            //ASIGNA EL ID
                            idFacturaGenerada = factura.IdFactura;
                            txtIdFactura.Text = factura.IdFactura.ToString(); //se muestra el id
                            //------------------------------------------------------------------------------------------------------------------->

                              //CANTIDAD VEHICULOS VENDIDOS
                             int cantidadTotalVehiculos = dataFactura.Rows.Cast<DataGridViewRow>().Count(row => !row.IsNewRow);

                            //***DATOS DE LOS VEHICULOS
                            foreach (DataGridViewRow row in dataFactura.Rows)//itera sobre vehiculos
                            {
                                if (row.IsNewRow) continue;

                                string vinVehiculo = row.Cells["Vin"].Value.ToString(); //obtiene el vin
                                var vehiculo = context.Vehiculos
                                    .Include(v => v.IdMarcaNavigation)
                                    .Include(v => v.IdModeloNavigation)
                                    .FirstOrDefault(v => v.Vin == vinVehiculo && v.Estado == "En Stock"); //VERIFICA EL ESTADO DEL VEHICULO

                                if (vehiculo == null)//precaucion si no esta disponible
                                {
                                    MessageBox.Show($"Vehículo con VIN {vinVehiculo} no disponible o ya vendido", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    return;
                                }
                                //..................registro detalle factura..............

                              
                                var detalle = new DetalleFactura
                                {
                                    //CANTIDAD DE VEHICULOS VENDIDOS
                                    IdFactura = factura.IdFactura,
                                    IdVehiculo = vehiculo.IdVehiculo,
                                    CantidadFactura = cantidadTotalVehiculos,
                                };
                                context.DetalleFacturas.Add(detalle);//se agrega el detalle factura a la base
                                vehiculo.Estado = "Vendido";//actualiza el estado del vehiculo a vendido
                                context.Vehiculos.Update(vehiculo);//actualiza el vehiculo
                            }
                            context.SaveChanges();//guarda cambios en la base
                            transaction.Commit();//se confirma la transaccion
                            LimpiarFormulario();//limpia los campos del formulario
                            MessageBox.Show("Venta registrada exitosamente!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            txtIdFactura.Text = factura.IdFactura.ToString();//Necesita registrar el id para evitar inconvenientes
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();//en caso de error se revierte la transaccion
                            MessageBox.Show("Error al registrar la venta:" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
        }

        //**************************SE HACE DE FORMA DIRECTA POR LA COMPLEJIDAD DE LA OPERACION**********************

        //...............................LIMPIAR EL FORMULARIO.................
        private void LimpiarFormulario()
        {
            dataFactura.Rows.Clear();
            txtMarca.Clear();
            txtModelo.Clear();
            txtYear.Clear();
            txtPrecio.Clear();
            txtColor.Clear();
            txtVin.Clear();
            txtNombre.Clear();
            txtApellido.Clear();
            txtDui.Clear();
            txtTelefono.Clear();
            txtMonto.Clear();
            txtCorreo.Clear();
            txtDireccion.Clear();
            cmbVehiculo.SelectedIndex = -1;//PARA QUE NO DE ERROR
            cmbMetodoPago.SelectedIndex = -1; //PARA QUE NO DE ERROR

            //**************************************************************************************************************
            totalPrecio = 0; //para que no se acumulen los totales
            txtMonto.Text = totalPrecio.ToString("C2", CultureInfo.GetCultureInfo("en-US"));   //reiniciar la variable total
            //**************************************************************************************************************
        }
        //.........................limpiar los campos de cliente.............
        private void LimpiarCliente()
        {
            txtNombre.Clear();
            txtApellido.Clear();
            txtDui.Clear();
            txtTelefono.Clear();
            txtCorreo.Clear();
            txtDireccion.Clear();
        }
        //====================================================FACTURA PDF=============================================================
        private void GeneratePdf_Click(object sender, EventArgs e) //genera el pdf
        {
            try
            {
                if (idFacturaGenerada.HasValue && idFacturaGenerada.Value > 0)
                {
                    Pdf_Factura pdfFactura = new Pdf_Factura();
                    pdfFactura.GenerarPDF(idFacturaGenerada.Value);
                }
                else
                {
                    MessageBox.Show("No se puede generar la factura porque la venta no ha sido guardada.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocurrió un error inesperado: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        //.......................SOLO MUESTRA CUANDO SE ELIGE EL METODO DE PAGO FINANCIAMIENTO EN BASE AL INDEX
        private void cmbMetodoPago_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbMetodoPago.SelectedIndex == 1)
            {
                lblCuota.Show();
                lblPlazo.Show();
                txtCuota.Show();
                cmbPlazo.Show();
                lblPrima.Show();
                txtPrima.Show();
                lblSaldo.Show();
                txtSaldo.Show();
                txtCuota.Clear();
                txtSaldo.Clear();
                txtPrima.Clear();
            }
            else
            {
                lblCuota.Hide();
                lblPlazo.Hide();
                txtCuota.Hide();
                cmbPlazo.Hide();
                lblPrima.Hide();
                txtPrima.Hide();
                lblSaldo.Hide();
                txtSaldo.Hide();
            }
        }
        //================================================SELECCION DESDE EL DATA================================================
        private void VisualizarVehiculo_VinSeleccionadoEvent(string vinSeleccionado)
        {
            //si el combobox tiene elementos
            if (cmbVehiculo.Items.Count > 0)
            {
                //itera sobre el vehiculo
                for (int i = 0; i < cmbVehiculo.Items.Count; i++)
                {
                    //Obtiene el vin correspondiente
                    VehiculoconProveedor item = (VehiculoconProveedor)cmbVehiculo.Items[i];
                    //VIN
                    if (item.Vin == vinSeleccionado)
                    {
                        //En el caso del vehiculo que este seleccionado
                        if (cmbVehiculo.SelectedIndex == i)
                        {
                            MessageBox.Show("Este vehículo ya ha sido seleccionado.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }
                        //Selecciona el vehiculo
                        cmbVehiculo.SelectedIndex = i;
                        break;
                    }
                }
            }
            else
            {
                //Si no hay vehiculos
                MessageBox.Show("No hay vehículos. No se pudo seleccionar el VIN.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        //..........................cliente....................
        private void VisualizarCliente_DuiSeleccionadoEvent(string duiSeleccionado)
        {
            //si el combobox tiene elementos
            if (cmbCliente.Items.Count > 0)
            {
                //itera sobre el vehiculo
                for (int i = 0; i < cmbCliente.Items.Count; i++)
                {
                    //Obtiene dui
                    ClienteconDetalles item = (ClienteconDetalles)cmbCliente.Items[i];

                    //VIN
                    if (item.DuiCliente == duiSeleccionado)
                    {
                        //En el caso del cliente este seleccionado
                        if (cmbCliente.SelectedIndex == i)
                        {
                            MessageBox.Show("Este Cliente ya ha sido seleccionado.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }
                        //Selecciona el cliente
                        cmbCliente.SelectedIndex = i;
                        break;
                    }
                }
            }
            else
            {
                //Si no hay clientes
                MessageBox.Show("No hay clientes. No se pudo seleccionar el clientes.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        //-----LIMPIAR CAMPOS DEL CLIENTE-----
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCliente();
        }
        //====================================CONSULTA DE CLIENTES===============================
        private void btnConsultar_Click(object sender, EventArgs e)
        {
            VisualizarCliente visualizarCliente = new VisualizarCliente();//para seleccionar el dui desde el data grid
            visualizarCliente.DuiSeleccionadoEvent += VisualizarCliente_DuiSeleccionadoEvent;
            visualizarCliente.Show();
        }
    }
}
//:)
