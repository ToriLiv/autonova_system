using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using iTextSharp.text.pdf;
using iTextSharp.text;
using System.IO;
using Microsoft.EntityFrameworkCore;
using AutoNova_System.Modelos;
using System.Windows.Interop;

namespace AutoNova_System.Reportes
{
    public class Reporte_venta
    {
        public class Pdf_ReporteVentas
        {
            public void GenerarReporteVentas(DateOnly fechaInicio, DateOnly fechaFin)
            {
                try
                {
                    using (var context = new BdAutoNovaContext())
                    {

                        var existenVentas = context.Facturas
                         .Any(f => EF.Functions.DateDiffDay(fechaInicio, f.FechaFactura) >= 0 &&   //Periodo de tiempo de reporte
                          EF.Functions.DateDiffDay(f.FechaFactura, fechaFin) >= 0);

                        if (!existenVentas)
                        {
                            MessageBox.Show("No hay ventas registradas en el período seleccionado.\nNo se puede generar el reporte.", "Sin datos",MessageBoxButtons.OK,MessageBoxIcon.Warning);
                            return;
                        }
                        //manejo de las fechas
                        DateTime fechaInicioDateTime = fechaInicio.ToDateTime(TimeOnly.MinValue);   //consulta a las diferentes tablas
                        DateTime fechaFinDateTime = fechaFin.ToDateTime(TimeOnly.MaxValue);

                        //consulta compleja a las diferentes tablas
                        var ventas = context.Facturas
                         .Where(f => EF.Functions.DateDiffDay(fechaInicio, f.FechaFactura) >= 0 &&
                         EF.Functions.DateDiffDay(f.FechaFactura, fechaFin) >= 0)
                         .Include(f => f.DetalleFacturas)
                         .ThenInclude(d => d.IdVehiculoNavigation)
                         .ThenInclude(v => v.IdMarcaNavigation) 
                         .Include(f => f.DetalleFacturas)
                         .ThenInclude(d => d.IdVehiculoNavigation)
                          .ThenInclude(v => v.IdModeloNavigation) 
                         .Include(f => f.IdUsuarioNavigation)
                         .Include(f => f.IdMetodoPagoNavigation)
                         .AsNoTracking()
                         .ToList();


                        if (!ventas.Any())   //si hay ventas o no validacion
                        {
                            MessageBox.Show("No se encontraron ventas en el período seleccionado.", "Sin datos",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }

                        using (MemoryStream ms = new MemoryStream())
                        {
                            Document documento = new Document(new iTextSharp.text.Rectangle(1300, PageSize.A4.Height), 25, 25, 30, 30);//tamaño del pdf
                            PdfWriter writer = PdfWriter.GetInstance(documento, ms);
                            documento.Open();

                            using (MemoryStream ms1 = new MemoryStream())
                            {
                                Properties.Resources.cars.Save(ms1, System.Drawing.Imaging.ImageFormat.Png);
                                ms1.Position = 0;

                                iTextSharp.text.Image logo = iTextSharp.text.Image.GetInstance(ms1.ToArray());
                                logo.ScaleToFit(70f, 70f);
                                logo.SetAbsolutePosition(20, documento.PageSize.Height - documento.TopMargin - 65f);
                                documento.Add(logo); 
                            }

                            //...............tipo fuentes.............
                            BaseColor indigoColor = new BaseColor(75, 0, 130);
                            BaseColor steelColor = new BaseColor(106, 90, 205);
                            var headerFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 25);
                            var boldFont = FontFactory.GetFont(FontFactory.TIMES_BOLD, 12);
                            headerFont.Color = steelColor;
                            boldFont.Color = indigoColor;

                            //titulo del reporte
                            var titulo = new Paragraph("REPORTE DE VENTAS AUTONOVA", headerFont)
                            {
                                Alignment = Element.ALIGN_CENTER 
                            };
                            documento.Add(titulo);
 
                            //periodo del reporte
                            var periodo = new Paragraph($"\nPeríodo: {fechaInicio:dd/MM/yyyy} - {fechaFin:dd/MM/yyyy}", boldFont)
                            {
                                Alignment = Element.ALIGN_CENTER 
                            };
                            documento.Add(periodo);



                            PdfPTable resumenTable = new PdfPTable(3);
                            resumenTable.WidthPercentage = 100;
                            resumenTable.SpacingBefore = 20f;

                            var totalVentas = ventas.Count;
                            var montoTotal = ventas.Sum(v => v.MontoTotal);
                            var vehiculosVendidos = ventas.Sum(v => v.DetalleFacturas.Count);

                            //primera tabla
                            resumenTable.AddCell(new PdfPCell(new Phrase("Total de Ventas", boldFont)) { BackgroundColor = new BaseColor(224, 255, 255) });    //tabla con datos de la venta
                            resumenTable.AddCell(new PdfPCell(new Phrase("Vehículos Vendidos", boldFont)) { BackgroundColor = new BaseColor(224, 255, 255) });
                            resumenTable.AddCell(new PdfPCell(new Phrase("Monto Total", boldFont)) { BackgroundColor = new BaseColor(224, 255, 255) });

                            resumenTable.AddCell(new PdfPCell(new Phrase(totalVentas.ToString())));
                            resumenTable.AddCell(new PdfPCell(new Phrase(vehiculosVendidos.ToString())));
                            resumenTable.AddCell(new PdfPCell(new Phrase($"${montoTotal:N2}")));

                            documento.Add(resumenTable);

                            //tabla de los detalles de las ventas
                            documento.Add(new Paragraph("\nDETALLE DE VENTAS", boldFont));

                            PdfPTable detalleTable = new PdfPTable(8);
                            detalleTable.WidthPercentage = 100;
                            detalleTable.SpacingBefore = 10f;


                            string[] headers = { "FECHA", "N° FACTURA", "VENDEDOR", "VIN", "VEHÍCULO", "PRECIO", "MÉTODO DE PAGO", "TOTAL FACTURA" }; //tabla con los detalles
                            foreach (string header in headers)
                            {
                                detalleTable.AddCell(new PdfPCell(new Phrase(header, boldFont))
                                {
                                    BackgroundColor = new BaseColor(224, 255, 255),
                                    HorizontalAlignment = Element.ALIGN_CENTER
                                });
                            }

                            //itera cada vehiculo para mostrar todos los vehiculos correspondientes
                            foreach (var venta in ventas)
                            {
                                foreach (var detalle in venta.DetalleFacturas)
                                {
                                    detalleTable.AddCell(new PdfPCell(new Phrase(venta.FechaFactura.ToString("dd/MM/yyyy"))) { HorizontalAlignment = Element.ALIGN_CENTER });
                                    detalleTable.AddCell(new PdfPCell(new Phrase(venta.IdFactura.ToString())) { HorizontalAlignment = Element.ALIGN_CENTER });
                                    detalleTable.AddCell(new PdfPCell(new Phrase(venta.IdUsuarioNavigation.NombreUsuario)));

                                   
                                    if (detalle.IdVehiculoNavigation != null)
                                    {
                                        detalleTable.AddCell(new PdfPCell(new Phrase(detalle.IdVehiculoNavigation.Vin))); 
                                    }
                                    else
                                    {
                                        detalleTable.AddCell(new PdfPCell(new Phrase("No disponible")));
                                    }

                                   
                                    if (detalle.IdVehiculoNavigation != null)
                                    {
                                        string marca = detalle.IdVehiculoNavigation.IdMarcaNavigation.NombreMarca;
                                        string modelo = detalle.IdVehiculoNavigation.IdModeloNavigation.NombreModelo;
                                        int year = detalle.IdVehiculoNavigation.Year;
                                        detalleTable.AddCell(new PdfPCell(new Phrase($"{marca} {modelo} {year}")));
                                    }
                                    else
                                    {
                                        detalleTable.AddCell(new PdfPCell(new Phrase("Información no disponible"))); 
                                    }

                                    //busca las foraneas necesarias
                                    detalleTable.AddCell(new PdfPCell(new Phrase($"${detalle.IdVehiculoNavigation.Precio:N2}")) { HorizontalAlignment = Element.ALIGN_CENTER });

                                    detalleTable.AddCell(new PdfPCell(new Phrase(venta.IdMetodoPagoNavigation.NombreMetodoPago))); 

                                    detalleTable.AddCell(new PdfPCell(new Phrase($"${venta.MontoTotal:N2}")) { HorizontalAlignment = Element.ALIGN_CENTER });
                                }
                            }

                            documento.Add(detalleTable);

                         
                            documento.Add(new Paragraph($"\nTOTAL DE VENTAS EN EL PERIODO: ${montoTotal:N2}", boldFont)
                            {
                                Alignment = Element.ALIGN_RIGHT
                            });

                            documento.Add(new iTextSharp.text.Paragraph("\n"));

                            documento.Close();

                            //Guardar y abrir el PDF
                            string fechaHoraActual = DateTime.Now.ToString("yyyy-MM-dd_HH-mm"); //Usar guiones en lugar de dos puntos
                            string tempFilePath = Path.Combine(Path.GetTempPath(), $"ReporteVentas_{fechaInicio:yyyyMMdd}_{fechaHoraActual}.pdf");

                            File.WriteAllBytes(tempFilePath, ms.ToArray());

                            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo   //genera el pdf
                            {
                                FileName = tempFilePath,
                                UseShellExecute = true
                            });
                        }

                        MessageBox.Show("Reporte de ventas generado exitosamente!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al generar el reporte: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}

//:)
