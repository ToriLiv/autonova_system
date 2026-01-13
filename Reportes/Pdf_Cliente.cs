using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoNova_System.Modelos;
using iTextSharp.text.pdf;  
using iTextSharp.text;
using System.IO;
using Microsoft.EntityFrameworkCore;
using System.Windows.Interop;

namespace AutoNova_System.Reportes
{
    public class Pdf_Cliente
    {
        public void ReporteClientes(DataGridView dataCliente)
        {
            try
            {
                if (dataCliente.Rows.Count == 0)//En el caso que no haya datos
                {
                    MessageBox.Show("No hay datos para generar el reporte.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return; //salir del método si no hay datos
                }
                using (MemoryStream ms = new MemoryStream())
                {
                    Document documento = new Document(PageSize.A4, 25, 25, 30, 30);//TAMAÑO DEL PDF
                    PdfWriter writer = PdfWriter.GetInstance(documento, ms);
                    documento.Open();

                    var bold = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12);
                    documento.Add(new iTextSharp.text.Paragraph($"Fecha: {DateTime.Now:dd/MM/yyyy HH:mm:ss}", bold)//...obtiene la fecha y hora .....
                    {
                        Alignment = Element.ALIGN_RIGHT
                    });

                    //..............logo.............
                    using (MemoryStream ms1 = new MemoryStream())
                    {
                        Properties.Resources.cars.Save(ms1, System.Drawing.Imaging.ImageFormat.Png);
                        ms1.Position = 0;
                        iTextSharp.text.Image logo = iTextSharp.text.Image.GetInstance(ms1.ToArray());
                        logo.ScaleToFit(70f, 70f);
                        logo.SetAbsolutePosition(20, documento.PageSize.Height - documento.TopMargin - 65f);
                        documento.Add(logo);
                    }

                    BaseColor indigoColor = new BaseColor(75, 0, 130);//....estilos fuentes.....
                    BaseColor steelColor = new BaseColor(106, 90, 205);
                    var boldFont = FontFactory.GetFont(FontFactory.TIMES_BOLD, 12);
                    boldFont.Color = indigoColor;
                    var headerFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 25);
                    headerFont.Color = steelColor;

                    //titulo del documento
                    documento.Add(new iTextSharp.text.Paragraph("REPORTE CLIENTES", headerFont)
                    {
                        Alignment = Element.ALIGN_CENTER
                    });

                    //.........................DATOS DE LOS CLIENTES..............................
                    documento.Add(new iTextSharp.text.Paragraph("\n\nDATOS CLIENTES", boldFont)
                    {
                        Alignment = Element.ALIGN_LEFT
                    });

                    documento.Add(new Paragraph(" "));
                    PdfPTable tabla = new PdfPTable(3);
                    tabla.WidthPercentage = 100;

                    string[] headers = { "NOMBRE", "APELLIDO", "TELEFONO" };//...........encabezados de la tabla............
                    foreach (string header in headers)
                    {
                        tabla.AddCell(new PdfPCell(new Phrase(header, boldFont))
                        {
                            HorizontalAlignment = Element.ALIGN_CENTER,
                            BackgroundColor = new BaseColor(224, 255, 255)
                        });
                    }

                    foreach (DataGridViewRow fila in dataCliente.Rows)//............DATOS EN LA TABLA...........
                    {
                        if (fila.Cells["IdCliente"].Value != null)   //......valores....
                        {
                            tabla.AddCell(fila.Cells["NombreCliente"].Value.ToString());   
                            tabla.AddCell(fila.Cells["ApellidoCliente"].Value.ToString());
                            tabla.AddCell(fila.Cells["TelefonoCliente"].Value.ToString());
                        }
                    }

                    documento.Add(tabla);

                    //............................................................................

                    //Línea superior
                    PdfContentByte cb = writer.DirectContent;
                    cb.SetColorStroke(new BaseColor(70, 130, 180));
                    cb.SetLineWidth(2f);
                    cb.MoveTo(documento.LeftMargin, documento.PageSize.Height - documento.TopMargin - 75f);
                    cb.LineTo(documento.PageSize.Width - documento.RightMargin, documento.PageSize.Height - documento.TopMargin - 75f);
                    cb.Stroke();
                    documento.Close();

                    //...........Abrir automáticamente el PDF...........
                    byte[] pdfBytes = ms.ToArray();
                    string tempFilePath = Path.Combine(Path.GetTempPath(), $"Reporte_Cliente_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");//Nombre del documento
                    File.WriteAllBytes(tempFilePath, pdfBytes);

                    //........Abre el archivo PDF generado.........
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo   //Esto abre el pdf
                    {
                        FileName = tempFilePath,
                        UseShellExecute = true
                    });
                }

                MessageBox.Show("Reporte generado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al generar el reporte: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); //exepcion
            }
        }

    }
}


//:)