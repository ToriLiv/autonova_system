using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using iTextSharp.text.pdf;
using iTextSharp.text;
using System.IO;
using Microsoft.EntityFrameworkCore;

namespace AutoNova_System.Reportes
{
    public class Pdf_Vehiculo
    {
        public void ReporteVehiculos(DataGridView dataVehiculo)
        {
            try
            {
                if (dataVehiculo.Rows.Count == 0)
                {
                    MessageBox.Show("No hay datos para generar el reporte.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return; 
                }

                string tempFilePath = Path.Combine(Path.GetTempPath(), $"Reporte_Vehiculos_{DateTime.Now:yyyyMMdd_HHmmss}.pdf"); //nombre del pdf

                using (FileStream fs = new FileStream(tempFilePath, FileMode.Create))
                {
                    Document documento = new Document(new iTextSharp.text.Rectangle(1000, PageSize.A4.Height), 25, 25, 30, 30);//tamaño del documento
                    PdfWriter writer = PdfWriter.GetInstance(documento, fs);
                    documento.Open();

                    var bold = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10);
                    documento.Add(new iTextSharp.text.Paragraph($"Fecha: {DateTime.Now:dd/MM/yyyy HH:mm:ss}", bold)
                    {
                        Alignment = Element.ALIGN_RIGHT
                    });

                    
                    using (MemoryStream ms1 = new MemoryStream())
                    {
                        Properties.Resources.cars.Save(ms1, System.Drawing.Imaging.ImageFormat.Png);
                        ms1.Position = 0;
                        //................lgo------------
                        iTextSharp.text.Image logo = iTextSharp.text.Image.GetInstance(ms1.ToArray());//logo
                        logo.ScaleToFit(70f, 70f);
                        logo.SetAbsolutePosition(20, documento.PageSize.Height - documento.TopMargin - 65f);
                        documento.Add(logo);
                    }

                    //............estilo de fuentes.............
                    BaseColor indigoColor = new BaseColor(75, 0, 130);
                    BaseColor steelColor = new BaseColor(106, 90, 205);
                    var boldFont = FontFactory.GetFont(FontFactory.TIMES_BOLD, 12);
                    boldFont.Color = indigoColor;

                    var headerFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 25);
                    headerFont.Color = steelColor;

                    documento.Add(new iTextSharp.text.Paragraph("REPORTE VEHICULOS", headerFont)
                    {
                        Alignment = Element.ALIGN_CENTER
                    });

                    documento.Add(new iTextSharp.text.Paragraph("\n\nDATOS VEHICULOS", boldFont)
                    {
                        Alignment = Element.ALIGN_LEFT
                    });

                    //.....................TABLA DE VEHICULOS.............
                    documento.Add(new Paragraph(" "));
                    PdfPTable tabla = new PdfPTable(7);
                    tabla.WidthPercentage = 100;

                    string[] headers = { "VIN", "MODELO", "MARCA", "PRECIO", "COLOR", "AÑO", "PROVEEDOR" };//ENCABEZADOS
                    foreach (string header in headers)
                    {
                        tabla.AddCell(new PdfPCell(new Phrase(header, boldFont))
                        {
                            HorizontalAlignment = Element.ALIGN_CENTER,
                            BackgroundColor = new BaseColor(224, 255, 255)
                        });
                    }
                    //detalles del vehiculo
                    foreach (DataGridViewRow fila in dataVehiculo.Rows)  //TOMA LOS DATOS DEL DATA GRID DE VEHICULOS
                    {
                        if (fila.Cells["IdVehiculo"].Value != null)//VALORES
                        {
                            tabla.AddCell(fila.Cells["Vin"].Value.ToString());
                            tabla.AddCell(fila.Cells["Modelo"].Value.ToString());
                            tabla.AddCell(fila.Cells["Marca"].Value.ToString());
                            tabla.AddCell(fila.Cells["Precio"].Value.ToString());
                            tabla.AddCell(fila.Cells["Color"].Value.ToString());
                            tabla.AddCell(fila.Cells["Year"].Value.ToString());
                            tabla.AddCell(fila.Cells["Proveedor"].Value.ToString());
                        }
                    }

                    documento.Add(tabla);

                    //linea superior
                    PdfContentByte cb = writer.DirectContent;
                    cb.SetColorStroke(new BaseColor(70, 130, 180));
                    cb.SetLineWidth(2f);
                    cb.MoveTo(documento.LeftMargin, documento.PageSize.Height - documento.TopMargin - 75f);
                    cb.LineTo(documento.PageSize.Width - documento.RightMargin, documento.PageSize.Height - documento.TopMargin - 75f);
                    cb.Stroke();

                    documento.Close();
                    try
                    {
                        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo   //Gera el reporte
                        {
                            FileName = tempFilePath,
                            UseShellExecute = true 
                        });
                    }
                    catch (Exception openEx)
                    {
                        MessageBox.Show("El archivo PDF se generó, pero no se pudo abrir automáticamente: " + openEx.Message, "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }

                    MessageBox.Show("Reporte generado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al generar el reporte: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); //excepciones
            }
        }
    }

}


//:)