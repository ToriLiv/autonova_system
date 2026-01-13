using AutoNova_System.Modelos;
using AutoNova_System.Operaciones;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AutoNova_System.Validaciones;
using AutoNova_System.Reportes;

//:)
namespace AutoNova_System.Design
{
    public enum TipoPantallaPrincipal
    {
        PrincipalAdministrador,
        PrincipalGerente,
        PrincipalVendedor,
        //pantallas principales
    }
    public partial class GestionCliente : Form
    {
        //INSTANCIAS Y LISTAS
        BdAutoNovaContext context = new BdAutoNovaContext();//instancia de la base de datos
        OperacionCliente operacioncliente = new OperacionCliente();//operaciones
        ValidaCliente validaciones = new ValidaCliente();//validacion
        private List<Cliente> clientes;//lista que carga los clientes

        private TipoPantallaPrincipal pantallaOrigen;
        private Form formPadre;

        public GestionCliente(TipoPantallaPrincipal origen, Form padre)
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            pantallaOrigen = origen;
            formPadre = padre;
            this.StartPosition = FormStartPosition.CenterScreen;
            //Desactivar el botón de maximizar
            this.MaximizeBox = false;
            //Fijar el tamaño del formulario para que no sea redimensionable
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
        }

        //----------------------------------------------------NAVEGACION PARA REGRESAR A LA PRINCIPAL CORRECTA----------------------------------->
        private void VolverAPantallaPrincipal()//metodo para navegar a la pantalla correcta
        {
            switch (pantallaOrigen)
            {
                case TipoPantallaPrincipal.PrincipalAdministrador:
                    PrincipalAdministrador principalAdministrador = new PrincipalAdministrador();
                    principalAdministrador.Show();
                    break;
                case TipoPantallaPrincipal.PrincipalGerente:
                    PrincipalGerente principalGerente = new PrincipalGerente();
                    principalGerente.Show();
                    break;
                case TipoPantallaPrincipal.PrincipalVendedor:
                    PrincipalVendedor principalVendedor = new PrincipalVendedor();
                    principalVendedor.Show();
                    break;
            }
            this.Close();
        }

        //----------------------------------------------------CARGAR DATOS------------------------------------------>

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

        //--------------------------------------------------MOSTRAR LOS DATOS EN EL DATA GRID VIEW CLIENTE
        private void GestionCliente_Load(object sender, EventArgs e)//evento para inicializar el formulario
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
            txtDui.MaxLength = 10;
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

        //----------------------------------------------------CARGAR LOS DATOS-------------------------------------------------------->
        private void dataCliente_SelectionChanged(object sender, EventArgs e)//evento para seleccionar en el datagridview
        {
            if (dataCliente.SelectedRows.Count > 0)
            {
                DataGridViewRow filaSeleccionada = dataCliente.SelectedRows[0];

                txtIdCliente.Text = filaSeleccionada.Cells["IdCliente"].Value.ToString();
                txtNombreCliente.Text = filaSeleccionada.Cells["NombreCliente"].Value.ToString();
                txtApellidoCliente.Text = filaSeleccionada.Cells["ApellidoCliente"].Value.ToString();
                txtDui.Text = filaSeleccionada.Cells["DuiCliente"].Value.ToString();
                txtCorreoCliente.Text = filaSeleccionada.Cells["CorreCliente"].Value.ToString();
                txtTelefonoCliente.Text = filaSeleccionada.Cells["TelefonoCliente"].Value.ToString();
                txtDireccionCliente.Text = filaSeleccionada.Cells["DireccionCliente"].Value.ToString();
            }
            else
            {
                dataCliente.ClearSelection();//limpiar campos de texto si no hay una fila seleccionada
                txtNombreCliente.Clear();
                txtDui.Clear();
                txtIdCliente.Clear();
                txtApellidoCliente.Clear();
                txtCorreoCliente.Clear();
                txtTelefonoCliente.Clear();
                txtDireccionCliente.Clear();
            }
        }
        //------------------------------------------------------verificar si el dui ya existe unique
        public bool VerificarDuiExistente(string dui) //verifica si ya un cliente tiene un mismo dui esto se hace porque el dui es unico
        {
            return context.Clientes.Any(v => v.DuiCliente == dui);
        }
        //----------------------------------------------------AGREGAR----------------------------------------------------------------->

        private void btnAgregar_Click(object sender, EventArgs e)//metodo para agregar un nuevo cliente
        {
            if (validaciones.CamposVacios(txtNombreCliente, txtApellidoCliente, txtCorreoCliente, txtTelefonoCliente, txtDireccionCliente, txtDui))
            {
                if (!validaciones.ValidarDui(txtDui))
                {
                    MessageBox.Show("El formato del DUI no es válido. Debe ser 00000000-0.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if (!validaciones.ValidarSoloLetras(txtNombreCliente, txtApellidoCliente))
                {
                    return;
                }
                if (!validaciones.ValidarCorreo(txtCorreoCliente))
                {
                    return;
                }
                if (!validaciones.ValidarTelefono(txtTelefonoCliente))
                {
                    MessageBox.Show("El formato del Telefono no es válido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                //dui es unico
                string dui = txtDui.Text;
                bool duiExiste = VerificarDuiExistente(dui);
                if (duiExiste)
                {
                    MessageBox.Show("Error: Ya existe un cliente con el mismo DUI.", "Error de Duplicación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                //CONFIRMACION
                DialogResult resultado = MessageBox.Show("Esta seguro que desea agregar este cliente?", "Confirmacion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (resultado == DialogResult.Yes)
                {
                    //AGREGAR CLIENTES
                    Cliente nuevo_cliente = new Cliente
                    {
                        NombreCliente = txtNombreCliente.Text,
                        ApellidoCliente = txtApellidoCliente.Text,
                        DuiCliente = txtDui.Text,
                        CorreCliente = txtCorreoCliente.Text,
                        TelefonoCliente = txtTelefonoCliente.Text,
                        DireccionCliente = txtDireccionCliente.Text,
                    };
                    operacioncliente.Agregar(nuevo_cliente);//manda a llamar el metodo
                    MessageBox.Show("Cliente agregado con éxito.", "Exito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cargarCliente();
                }
                else
                {
                    MessageBox.Show("Operacion cancelada", "Cancelado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        //----------------------------------------------------EDITAR----------------------------------------------------------------->
        private void btnEditar_Click(object sender, EventArgs e)//editar un cliente ya existente
        {
            if (validaciones.CamposVacios(txtNombreCliente, txtApellidoCliente, txtCorreoCliente, txtTelefonoCliente, txtDireccionCliente, txtDui))
            {
                if (!validaciones.ValidarDui(txtDui))
                {
                    MessageBox.Show("El formato del DUI no es válido. Debe ser 00000000-0.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if (!validaciones.ValidarTelefono(txtTelefonoCliente))
                {
                    MessageBox.Show("El formato del Telefono no es válido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if (!validaciones.ValidarSoloLetras(txtNombreCliente, txtApellidoCliente))
                {
                    return;  //Detiene la ejecución si la validación falla
                }
                if (!validaciones.ValidarCorreo(txtCorreoCliente))
                {
                    return;  //Detener la ejecución si alguna validación falla
                }
                //CONFIRMACION
                DialogResult resultado = MessageBox.Show("Esta seguro que desea modificar este cliente?", "Confirmacion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (resultado == DialogResult.Yes)
                {
                    //EDITAR CLIENTES
                    Cliente modificado_cliente = new Cliente
                    {
                        IdCliente = int.Parse(txtIdCliente.Text),
                        NombreCliente = txtNombreCliente.Text,
                        ApellidoCliente = txtApellidoCliente.Text,
                        DuiCliente = txtDui.Text,
                        CorreCliente = txtCorreoCliente.Text,
                        TelefonoCliente = txtTelefonoCliente.Text,
                        DireccionCliente = txtDireccionCliente.Text,
                    };
                    operacioncliente.Modificar(modificado_cliente);//manda a llamar el metodo
                    MessageBox.Show("Cliente modificado con éxito.", "Exito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cargarCliente();
                }
                else
                {
                    MessageBox.Show("Operacion cancelada", "Cancelado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        //----------------------------------------------------ELIMINAR----------------------------------------------------------------->
        private void btnEliminar_Click(object sender, EventArgs e)//eliminar al cliente esto se hace para no limitar al sistema
        {
            if (!validaciones.VaciosEliminar(txtIdCliente))
            {
                DialogResult resultado = MessageBox.Show("Esta seguro que desea eliminar este cliente?", "Confirmacion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (resultado == DialogResult.Yes)
                {
                    int id = int.Parse(txtIdCliente.Text);
                    operacioncliente.Eliminar(id);
                    MessageBox.Show("Cliente eliminado con éxito.", "Completado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cargarCliente();

                }
                else
                {
                    MessageBox.Show("Operacion cancelada", "Cancelado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }


        //----------------------------------------------------ACTUALIZAR-------------------------------------------------------------->
        private void btnActualizar_Click(object sender, EventArgs e)
        {
            clientes = context.Clientes.ToList();
            dataCliente.DataSource = null;
            dataCliente.DataSource = clientes;
            dataCliente.AutoGenerateColumns = true;
            cargarCliente();
        }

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
        //----------------------------------------------------FINALIZAR----------------------------------------------->
        private void btnFinalizar_Click(object sender, EventArgs e)//nos permite navegar de nuevo a la pantalla administrador
        {
            VolverAPantallaPrincipal();
        }
        //------------------------------------------------GENERAR REPORTE CLIENTES------------------------------------->
        private void reporteCliente_Click(object sender, EventArgs e)//se genera un reporte de clientes este solo muestra nombre, apellido y telefono
        {
            DialogResult resultado = MessageBox.Show("¿Estás seguro de que deseas generar el reporte de clientes?", "Confirmar acción", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                Pdf_Cliente reportes = new Pdf_Cliente();
                reportes.ReporteClientes(dataCliente); 
            }
            else
            {
                MessageBox.Show("El reporte no fue generado.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);//en el caso que no se pueda generar
            }
        }
    }
}

//:)