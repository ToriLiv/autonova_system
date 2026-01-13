using AutoNova_System.Modelos;
using iTextSharp.text.pdf;
using iTextSharp.text;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using Microsoft.EntityFrameworkCore;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace AutoNova_System.Reportes
{
    public class Pdf_Factura
    {
        public void GenerarPDF(int facturaId) //toma el id de la factura
        {
            try
            {
                using (var context = new BdAutoNovaContext())
                {
                    //Obtener la cantidad de vehículos vendidos
                    var detallesCount = context.DetalleFacturas
                        .Where(d => d.IdFactura == facturaId)
                        .Count();
                    //cantidad de los vehiculos vendidos
                    MessageBox.Show($"Cantidad de vehículos vendidos: {detallesCount}", "Cantidad", MessageBoxButtons.OK, MessageBoxIcon.Information);  
                   
                    //consulta compleja
                    var factura = context.Facturas  //consulta a las diferentes tablas a traves de las foraneas
                     .Include(f => f.IdClienteNavigation)
                     .Include(f => f.IdUsuarioNavigation)
                     .Include(f => f.IdMetodoPagoNavigation)
                     .Include(f => f.DetalleFacturas)
                     .ThenInclude(d => d.IdVehiculoNavigation)
                     .ThenInclude(v => v.IdMarcaNavigation)
                     .Include(f => f.DetalleFacturas)
                     .ThenInclude(d => d.IdVehiculoNavigation)
                      .ThenInclude(v => v.IdModeloNavigation)
                     .Where(f => f.IdFactura == facturaId)
                     .AsNoTracking()
                     .Select(f => new
                     {
                         Factura = f,
                         Cliente = f.IdClienteNavigation,
                         Usuario = f.IdUsuarioNavigation,
                         MetodoPago = f.IdMetodoPagoNavigation,
                         Detalles = f.DetalleFacturas,
                         IdFinanciamiento = f.IdFinanciamiento //id financiamiento
                     })
                     .FirstOrDefault();

                    //si no hay una factura especifica excepcion
                    if (factura == null)
                    {
                        MessageBox.Show("No se encontró la factura especificada.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);  //tiene que ver una factura
                        return;
                    }

                    using (MemoryStream ms = new MemoryStream())
                    {
                        Document documento = new Document(new iTextSharp.text.Rectangle(860, PageSize.A4.Height), 25, 25, 30, 30);//tamaño del documento
                        PdfWriter writer = PdfWriter.GetInstance(documento, ms);
                        documento.Open();

                        using (MemoryStream ms1 = new MemoryStream())
                        {
                            //.........logo...........
                            Properties.Resources.cars.Save(ms1, System.Drawing.Imaging.ImageFormat.Png);   //logo
                            iTextSharp.text.Image logo = iTextSharp.text.Image.GetInstance(ms1.ToArray());
                            logo.ScaleToFit(75f, 75f);

                            PdfPTable headerTable = new PdfPTable(3);
                            headerTable.WidthPercentage = 100;

                            PdfPCell logoCell = new PdfPCell(logo);
                            logoCell.Border = PdfPCell.NO_BORDER;
                            logoCell.HorizontalAlignment = Element.ALIGN_LEFT;
                            logoCell.VerticalAlignment = Element.ALIGN_TOP;
                            headerTable.AddCell(logoCell);

                            PdfPCell emptyCell = new PdfPCell();
                            emptyCell.Border = PdfPCell.NO_BORDER;
                            headerTable.AddCell(emptyCell);

                            PdfPCell infoCell = new PdfPCell();
                            infoCell.Border = PdfPCell.NO_BORDER;
                            infoCell.HorizontalAlignment = Element.ALIGN_RIGHT;

                            var bold = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12);

                            var facturaParagraph = new iTextSharp.text.Paragraph($"Factura #: ", bold); //numero de factura
                            facturaParagraph.Add(new iTextSharp.text.Chunk(facturaId.ToString()));

                            var fechaParagraph = new iTextSharp.text.Paragraph($"Fecha de emisión: ", bold); //fecha de la factura
                            fechaParagraph.Add(new iTextSharp.text.Chunk($"{factura.Factura.FechaFactura:dd/MM/yyyy}"));

                            infoCell.AddElement(facturaParagraph);
                            infoCell.AddElement(fechaParagraph);
                            infoCell.VerticalAlignment = Element.ALIGN_TOP;
                            headerTable.AddCell(infoCell);

                            documento.Add(headerTable);
                        }

                        BaseColor indigoColor = new BaseColor(75, 0, 130);//..........fuentes........
                        BaseColor steelColor = new BaseColor(106, 90, 205);
                        var boldFont = FontFactory.GetFont(FontFactory.TIMES_BOLD, 12);
                        boldFont.Color = indigoColor;

                        var headerFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 25);
                        headerFont.Color = steelColor;

                        //............nombre de la empresa
                        documento.Add(new iTextSharp.text.Paragraph("\nAUTOMOTRIZ AUTONOVA", headerFont)
                        {
                            Alignment = Element.ALIGN_CENTER
                        });

                        //************************************DATOS DEL CLIENTE************************************

                        PdfPTable infoTable = new PdfPTable(3);
                        infoTable.WidthPercentage = 100;

                        PdfPCell clienteCell = new PdfPCell();
                        clienteCell.Border = PdfPCell.NO_BORDER;
                        clienteCell.AddElement(new iTextSharp.text.Paragraph("\n\nDATOS DEL CLIENTE:", boldFont));

                        var bolds = FontFactory.GetFont(FontFactory.TIMES_BOLD, 11);
                        bolds.Color = indigoColor;

                        clienteCell.AddElement(new iTextSharp.text.Paragraph(
                            new Chunk("Nombre: ", bolds) + $"{factura.Cliente.NombreCliente} {factura.Cliente.ApellidoCliente}")); 

                        clienteCell.AddElement(new iTextSharp.text.Paragraph(
                            new Chunk("Teléfono: ", bolds) + $"{factura.Cliente.TelefonoCliente}"));

                        clienteCell.AddElement(new iTextSharp.text.Paragraph(
                            new Chunk("DUI: ", bolds) + $"{factura.Cliente.DuiCliente}"));

                        clienteCell.AddElement(new iTextSharp.text.Paragraph(
                           new Chunk("Correo: ", bolds) + $"{factura.Cliente.CorreCliente}"));

                        clienteCell.AddElement(new iTextSharp.text.Paragraph(
                           new Chunk("Direccion: ", bolds) + $"{factura.Cliente.DireccionCliente}"));
                        infoTable.AddCell(clienteCell);

                        //**********************DATOS METODO DE PAGO Y NOMBRE DE VENDEDOR******************
                        PdfPCell metodoPagoCell = new PdfPCell();
                        metodoPagoCell.Border = PdfPCell.NO_BORDER;
                        metodoPagoCell.AddElement(new iTextSharp.text.Paragraph("\n\nMÉTODO DE PAGO:", boldFont));

                        metodoPagoCell.AddElement(new iTextSharp.text.Paragraph(
                            new Chunk("Método: ", bolds) + $"{factura.MetodoPago.NombreMetodoPago}"));

                        infoTable.AddCell(metodoPagoCell);


                        PdfPCell vendedorCell = new PdfPCell();
                        vendedorCell.Border = PdfPCell.NO_BORDER;
                        vendedorCell.AddElement(new iTextSharp.text.Paragraph("\n\nDATOS DEL VENDEDOR:", boldFont));

                        vendedorCell.AddElement(new iTextSharp.text.Paragraph(
                            new Chunk("Vendedor: ", bolds) + $"{factura.Usuario.NombreUsuario}"));

                        infoTable.AddCell(vendedorCell);


                        documento.Add(infoTable);

                        //**********************************DETALLES DE LA VENTA**********************************

                        PdfPTable tabla = new PdfPTable(6);
                        tabla.WidthPercentage = 100;
                        tabla.SpacingBefore = 20f;

                        documento.Add(new iTextSharp.text.Paragraph("\nDETALLE DE VENTA", boldFont)
                        {
                            Alignment = Element.ALIGN_LEFT
                        });

                        string[] headers = { "Vin", "Marca", "Modelo", "Color", "Año", "Precio" };//encabezados
                        foreach (string header in headers)
                        {
                            tabla.AddCell(new PdfPCell(new Phrase(header, boldFont))
                            {
                                HorizontalAlignment = Element.ALIGN_CENTER,
                                BackgroundColor = new BaseColor(224, 255, 255)
                            });
                        }

                        //.............Mostrar todos los vehiculos.............
                        foreach (var detalle in factura.Detalles) //detalles de vehiculo
                        {
                            var vehiculo = detalle.IdVehiculoNavigation; 
                            //referencia a las tablas marca y modelo
                            string marca = vehiculo.IdMarcaNavigation.NombreMarca; 
                            string modelo = vehiculo.IdModeloNavigation.NombreModelo; 
                            tabla.AddCell(new PdfPCell(new Phrase(vehiculo.Vin))); 
                            tabla.AddCell(new PdfPCell(new Phrase(marca)));
                            tabla.AddCell(new PdfPCell(new Phrase(modelo)));
                            tabla.AddCell(new PdfPCell(new Phrase(vehiculo.Color))); 
                            tabla.AddCell(new PdfPCell(new Phrase(vehiculo.Year.ToString()))); 
                            tabla.AddCell(new PdfPCell(new Phrase($"${vehiculo.Precio:N2}"))); 
                        }

                        documento.Add(tabla);

                        //......................linea superior...................
                        PdfContentByte cb = writer.DirectContent;
                        cb.SetColorStroke(new BaseColor(70, 130, 180));
                        cb.SetLineWidth(2f);

                        cb.MoveTo(documento.LeftMargin, documento.PageSize.Height - documento.TopMargin - 75f);
                        cb.LineTo(documento.PageSize.Width - documento.RightMargin, documento.PageSize.Height - documento.TopMargin - 75f);
                        cb.Stroke();
                        documento.Add(new iTextSharp.text.Paragraph("\n"));
                        documento.Add(new iTextSharp.text.Paragraph($"MONTO TOTAL: ${factura.Factura.MontoTotal:N2}", boldFont)
                        {
                            Alignment = Element.ALIGN_RIGHT
                        });


                        //....................si es por financiamiento.............

                        //*************************FINANCIAMIENTO****************************

                        if (factura.MetodoPago.NombreMetodoPago.ToLower().Contains("financiado"))//Comprueba si hay un financiamiento en la factura
                        {
                            PdfPTable tablaFinanciamiento = new PdfPTable(2);
                            tablaFinanciamiento.WidthPercentage = 100;
                            tablaFinanciamiento.SpacingBefore = 20f;

                            //titulo de financiamiento
                            documento.Add(new iTextSharp.text.Paragraph("\nDATOS DE FINANCIAMIENTO", boldFont)
                            {
                                Alignment = Element.ALIGN_LEFT
                            });



                            if (factura != null && factura.IdFinanciamiento > 0) //genera el financiamiento
                            {
                                var financiamiento = context.Financiamientos
                                    .FirstOrDefault(f => f.IdFinanciamiento == factura.IdFinanciamiento);


                                if (financiamiento != null)
                                {
                                   //en el caso que haya financiamiento
                                    BaseColor headerColor = new BaseColor(224,255,255);     //SI EL METODO DE PAGO ES FINANCIAMIENTO

                                   
                                    PdfPCell headerCell = new PdfPCell(new Phrase("Monto Financiamiento", boldFont));
                                    headerCell.BackgroundColor = headerColor;
                                    tablaFinanciamiento.AddCell(headerCell);
                                    tablaFinanciamiento.AddCell(new PdfPCell(new Phrase($"${financiamiento.MontoFinanciamiento:N2}")));

                                    headerCell = new PdfPCell(new Phrase("Prima", boldFont));
                                    headerCell.BackgroundColor = headerColor;
                                    tablaFinanciamiento.AddCell(headerCell);
                                    tablaFinanciamiento.AddCell(new PdfPCell(new Phrase($"${financiamiento.Prima:N2}")));

                                    headerCell = new PdfPCell(new Phrase("Saldo Financiado", boldFont));
                                    headerCell.BackgroundColor = headerColor;
                                    tablaFinanciamiento.AddCell(headerCell);
                                    tablaFinanciamiento.AddCell(new PdfPCell(new Phrase($"${financiamiento.SaldoFinanciado:N2}")));

                                    headerCell = new PdfPCell(new Phrase("Tasa de Interés Anual", boldFont));
                                    headerCell.BackgroundColor = headerColor;
                                    tablaFinanciamiento.AddCell(headerCell);
                                    tablaFinanciamiento.AddCell(new PdfPCell(new Phrase($"{financiamiento.TasaInteresAnual}%")));

                                    headerCell = new PdfPCell(new Phrase("Plazo en Meses", boldFont));
                                    headerCell.BackgroundColor = headerColor;
                                    tablaFinanciamiento.AddCell(headerCell);
                                    tablaFinanciamiento.AddCell(new PdfPCell(new Phrase($"{financiamiento.PlazoMeses} meses")));

                                    headerCell = new PdfPCell(new Phrase("Cuota Mensual", boldFont));
                                    headerCell.BackgroundColor = headerColor;
                                    tablaFinanciamiento.AddCell(headerCell);
                                    tablaFinanciamiento.AddCell(new PdfPCell(new Phrase($"${financiamiento.CuotaMensual:N2}")));

                                    documento.Add(tablaFinanciamiento);
                                }
                                else
                                {
                                    MessageBox.Show("No se encontró el financiamiento asociado a esta factura.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                            }
                            else
                            {
                                
                                MessageBox.Show("Factura no válida o no asociada a un financiamiento.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }

                        documento.Close();
                        //Abrir automáticamente el PDF
                        byte[] pdfBytes = ms.ToArray();
                        string tempFilePath = Path.Combine(Path.GetTempPath(), $"Factura_{facturaId}_{DateTime.Now:yyyyMMddHHmmss}.pdf");//nombre del documento
                        File.WriteAllBytes(tempFilePath, pdfBytes);

                        //Abre el archivo PDF generado
                        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo //abre el documento
                        {
                            FileName = tempFilePath,
                            UseShellExecute = true
                        });

                    }

                    MessageBox.Show("Factura generada y abierta exitosamente!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al generar factura:" + ex.Message , "Error",  MessageBoxButtons.OK, MessageBoxIcon.Error);   //excepciones
            }
        }






    }
}


//:)