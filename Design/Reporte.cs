using AutoNova_System.Modelos;
using AutoNova_System.Reportes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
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
    public enum Screen
    {
        PrincipalAdministrador,
        PrincipalGerente
    }

    public partial class ReporteVenta : Form
    {
        //variables para la navegacion de pantallas
        private Screen pantallaOrigen;
        private Form formPadre;

        public ReporteVenta(Screen origen, Form padre)
        {
            InitializeComponent();
            dtpFechaFin.MaxDate = DateTime.Now;//para que no se pueda elegir una fecha mayor a hoy
            dtpFechaInicio.MaxDate = DateTime.Now;//para que no se pueda elegir una fecha mayor a hoy
            dataReporte.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;//ajustar el tamaño de columnas
            dataReporte.ColumnHeadersDefaultCellStyle.Font = new Font("Times New Roman", 10, FontStyle.Bold);
            dataReporte.ColumnHeadersDefaultCellStyle.BackColor = Color.LightCyan;
          
            //..........formulario.............
            pantallaOrigen = origen;
            formPadre = padre;
            this.StartPosition = FormStartPosition.CenterScreen;
            //Desactivar el botón de maximizar
            this.MaximizeBox = false;

            //Fijar el tamaño del formulario para que no sea redimensionable
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
        }

        //----------------------------------------------------NAVEGACION PARA REGRESAR A LA PRINCIPAL CORRECTA-------------------------------------------------------
        private void VolverAPantallaPrincipal()
        {
            switch (pantallaOrigen)
            {
                case Screen.PrincipalAdministrador:
                    PrincipalAdministrador principalAdministrador = new PrincipalAdministrador();
                    principalAdministrador.Show();
                    break;

                case Screen.PrincipalGerente:
                    PrincipalGerente principalGerente = new PrincipalGerente();
                    principalGerente.Show();
                    break;
            }
            this.Close();
        }

        //...volver a la pantalla principal..........
        private void btnFinalizar_Click(object sender, EventArgs e)
        {
            VolverAPantallaPrincipal();

        }
        //generacion reporte
        Reporte_venta reporte_venta = new Reporte_venta();//instancia reporte

        //********* MANEJO DE FECHAS ***************
        DateOnly fechaInicio = DateOnly.FromDateTime(DateTime.Now.AddDays(-30));
        DateOnly fechaFin = DateOnly.FromDateTime(DateTime.Now);


        //...................EVENTO PARA LA GENERACION DE REPORTE..................
        private void btnGenerarReporte_Click(object sender, EventArgs e)
        {
            DialogResult resultado = MessageBox.Show("¿Estás seguro de que deseas generar el reporte de ventas?", "Confirmar acción", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (resultado == DialogResult.Yes)
            {
                DateOnly fechaInicio = DateOnly.FromDateTime(dtpFechaInicio.Value);
                DateOnly fechaFin = DateOnly.FromDateTime(dtpFechaFin.Value);
                if (fechaInicio > fechaFin)//PRECAUCION CON LAS FECHAS
                {
                    MessageBox.Show("La fecha de inicio no puede ser mayor que la fecha de fin.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                var reporteVentas = new AutoNova_System.Reportes.Reporte_venta.Pdf_ReporteVentas();
                reporteVentas.GenerarReporteVentas(fechaInicio, fechaFin);
            }
            else
            {
                MessageBox.Show("El reporte no fue generado.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }


        //----------------------------------------------------DATA GRID VIEW------------------------------------------------------->
        private void CargarDatosEnDataGridView()//CARGAR EL DATA
        {
            using (var context = new BdAutoNovaContext())
            {
                DateOnly fechaInicio = DateOnly.FromDateTime(DateTime.Now.AddDays(-30));  //manejo de las fechas
                DateOnly fechaFin = DateOnly.FromDateTime(DateTime.Now);
                DateTime fechaInicioDateTime = fechaInicio.ToDateTime(TimeOnly.MinValue);
                DateTime fechaFinDateTime = fechaFin.ToDateTime(TimeOnly.MaxValue);
                var ventas = context.Facturas
                .Where(f => EF.Functions.DateDiffDay(fechaInicio, f.FechaFactura) >= 0 &&
                 EF.Functions.DateDiffDay(f.FechaFactura, fechaFin) >= 0)
                 .Include(f => f.DetalleFacturas)
                      .ThenInclude(d => d.IdVehiculoNavigation)    //foraneas de las distintas tablas
                      .ThenInclude(v => v.IdMarcaNavigation) 
                      .Include(f => f.DetalleFacturas)
                      .ThenInclude(d => d.IdVehiculoNavigation) 
                      .ThenInclude(v => v.IdModeloNavigation) 
                      .Include(f => f.IdUsuarioNavigation)
                      .Include(f => f.IdMetodoPagoNavigation)
                      .AsNoTracking()
                      .ToList();
                DataTable dataTable = new DataTable();   //DATA GRID MANUAL
                dataTable.Columns.Add("Fecha", typeof(string));
                dataTable.Columns.Add("ID Factura", typeof(int));
                dataTable.Columns.Add("Usuario", typeof(string));
                dataTable.Columns.Add("Método de Pago", typeof(string));
                dataTable.Columns.Add("Vehículo", typeof(string));
                dataTable.Columns.Add("VIN", typeof(string));  
                dataTable.Columns.Add("Precio", typeof(string));
                dataTable.Columns.Add("Monto Total", typeof(string));

                if (!ventas.Any())//excepcion si no hay ventas en ese periodo
                {
                    MessageBox.Show("No se encontraron ventas en el período seleccionado.", "Sin datos", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dataReporte.DataSource = dataTable; 
                    return;
                }
                var facturasExistentes = new HashSet<int>(context.Reportes.Select(r => r.IdFactura));//comprueba si hay facturas
                foreach (var venta in ventas)
                {
                    foreach (var detalle in venta.DetalleFacturas)
                    {
                        var row = dataTable.NewRow();
                        row["Fecha"] = venta.FechaFactura.ToString("dd/MM/yyyy");
                        row["ID Factura"] = venta.IdFactura;
                        row["Usuario"] = venta.IdUsuarioNavigation.NombreUsuario;
                        row["Método de Pago"] = venta.IdMetodoPagoNavigation.NombreMetodoPago;

                        if (detalle.IdVehiculoNavigation != null)
                        {
                            //****accede a la marca y modelo****
                            var marca = detalle.IdVehiculoNavigation.IdMarcaNavigation.NombreMarca;
                            var modelo = detalle.IdVehiculoNavigation.IdModeloNavigation.NombreModelo;

                            //..........asignar los valores...........
                            row["Vehículo"] = $"{marca} {modelo} {detalle.IdVehiculoNavigation.Year}";
                            row["VIN"] = detalle.IdVehiculoNavigation.Vin; 
                            row["Precio"] = $"{detalle.IdVehiculoNavigation.Precio:N2}";
                            row["Monto Total"] = $"{venta.MontoTotal:N2}";

                         
                            dataTable.Rows.Add(row);

                            //nuevo reporte
                            if (!facturasExistentes.Contains(venta.IdFactura))//Necesita haber facturas antes de generar el reporte
                            {
                                context.Reportes.Add(new Reporte
                                {
                                    IdFactura = venta.IdFactura,
                                    FechaReporte = venta.FechaFactura,
                                    UsuarioReporte = venta.IdUsuarioNavigation.NombreUsuario,
                                    MetodoPagoReporte = venta.IdMetodoPagoNavigation.NombreMetodoPago,
                                    PrecioReporte = detalle.IdVehiculoNavigation.Precio,
                                    TotalVenta = venta.MontoTotal,
                                    VehiculoReporte = $"{marca} {modelo} {detalle.IdVehiculoNavigation.Year}",
                                    VinReporte = detalle.IdVehiculoNavigation.Vin,
                                });
                            }
                        }
                        else
                        {
                            //manejo de errores
                            MessageBox.Show("Detalles del vehículo no disponibles.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                context.SaveChanges(); //GUARDA LOS DATOS EN LA BASE
                //Asignar el DataTable al DataGridView
                dataReporte.DataSource = dataTable;
            }
        }


        //cargar los datos en el data grid view
        private void ReporteVenta_Load(object sender, EventArgs e)
        {
            this.SuspendLayout();
            CargarDatosEnDataGridView();
            //data grid view estilo
            dataReporte.EnableHeadersVisualStyles = false;
            dataReporte.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.SlateBlue;
            dataReporte.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            dataReporte.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.DarkCyan;
            dataReporte.RowHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.DarkCyan;
            dataReporte.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.SlateBlue;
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
    }

}

//:)