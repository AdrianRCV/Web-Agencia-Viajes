using System;
using System.Data;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using library.CAD;
using library.EN;

namespace WebRevuelo
{
    public partial class PagoExitoso : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["idUsuario"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                ProcesarVentaFinal();
            }
        }

        private void ProcesarVentaFinal()
        {
            try
            {
                int idUsuario = Convert.ToInt32(Session["idUsuario"]);
                string idBilleteDirecto = Session["IdCompraDirecta"]?.ToString();

                CarritoCompraCAD carritoCAD = new CarritoCompraCAD();
                FacturaCAD facturaCAD = new FacturaCAD();
                CADBIllete billeteCAD = new CADBIllete();

                DataTable dtItems;

                if (!string.IsNullOrEmpty(idBilleteDirecto))
                {
                    dtItems = billeteCAD.ObtenerDetalle(int.Parse(idBilleteDirecto));
                }
                else
                {
                    dtItems = carritoCAD.ObtenerCarritoUsuario(idUsuario);
                }

                if (dtItems != null && dtItems.Rows.Count > 0)
                {
                    float totalFactura = 0;
                    foreach (DataRow r in dtItems.Rows) totalFactura += Convert.ToSingle(r["PrecioBase"]);

                    FacturaEN fEN = new FacturaEN();
                    fEN.UsuarioID = idUsuario;
                    fEN.Fecha = DateTime.Now;
                    fEN.Total = totalFactura;

                    int nuevoIdFactura = facturaCAD.Create(fEN);

                    foreach (DataRow row in dtItems.Rows)
                    {
                        facturaCAD.InsertarLinea(
                            nuevoIdFactura,
                            Convert.ToInt32(row["IdBillete"]),
                            Convert.ToSingle(row["PrecioBase"])
                        );
                    }

                    // Guardamos los datos en Session para usarlos al generar el PDF
                    Session["UltimaCompra"] = dtItems;
                    Session["UltimaCompraTotal"] = totalFactura;

                    if (string.IsNullOrEmpty(idBilleteDirecto))
                        carritoCAD.VaciarCarrito(idUsuario);
                    else
                        Session["IdCompraDirecta"] = null;

                    Response.Write("<!-- Registro guardado con éxito en BD -->");
                }
                else
                {
                    Response.Write("<h3 style='color:orange'>Depuración: No se encontraron artículos para procesar.</h3>");
                    Response.Write("<p>ID Usuario: " + idUsuario + "</p>");
                    Response.Write("<p>ID Billete Directo en Sesión: " + (Session["IdCompraDirecta"]?.ToString() ?? "Nulo") + "</p>");
                }
            }
            catch (Exception ex)
            {
                Response.Write("<h2 style='color:red'>Error al guardar en Base de Datos:</h2>");
                Response.Write("<p style='font-weight:bold'>" + ex.Message + "</p>");
                Response.Write("<pre>" + ex.StackTrace + "</pre>");
                Response.End();
            }
        }

        // Genera y descarga el PDF del billete cuando el usuario pulsa el botón
        protected void btnDescargarPDF_Click(object sender, EventArgs e)
        {
            DataTable dtItems = Session["UltimaCompra"] as DataTable;

            if (dtItems == null || dtItems.Rows.Count == 0)
            {
                Response.Write("<p style='color:red'>No hay datos de compra disponibles.</p>");
                return;
            }

            float total = Session["UltimaCompraTotal"] != null ? Convert.ToSingle(Session["UltimaCompraTotal"]) : 0;

            // Configuramos la respuesta HTTP para que el navegador descargue el PDF
            Response.ContentType = "application/pdf";
            Response.AddHeader("content-disposition", "attachment; filename=Billete_ReVuelo.pdf");
            Response.Cache.SetCacheability(System.Web.HttpCacheability.NoCache);

            // Creamos el documento PDF
            Document doc = new Document(PageSize.A4, 50, 50, 50, 50);
            PdfWriter.GetInstance(doc, Response.OutputStream);
            doc.Open();

            // Fuentes
            Font fuenteTitulo = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 20, new BaseColor(24, 3, 51));
            Font fuenteSubtitulo = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 13, new BaseColor(49, 18, 75));
            Font fuenteNormal = FontFactory.GetFont(FontFactory.HELVETICA, 11, BaseColor.BLACK);
            Font fuenteTotal = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 13, new BaseColor(255, 165, 0));

            // Cabecera
            doc.Add(new Paragraph("ReVuelo - Confirmación de Billete", fuenteTitulo));
            doc.Add(new Paragraph("Fecha de compra: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm"), fuenteNormal));
            doc.Add(Chunk.NEWLINE);
            doc.Add(new Paragraph("Detalle de tu compra:", fuenteSubtitulo));
            doc.Add(Chunk.NEWLINE);

            // Tabla con los billetes comprados
            PdfPTable tabla = new PdfPTable(4);
            tabla.WidthPercentage = 100;
            tabla.SetWidths(new float[] { 2f, 2f, 2f, 1.5f });

            // Cabeceras de la tabla
            Font fuenteCabecera = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 11, BaseColor.WHITE);
            BaseColor colorCabecera = new BaseColor(24, 3, 51);

            foreach (string cab in new[] { "Origen", "Destino", "Fecha Viaje", "Precio" })
            {
                PdfPCell celda = new PdfPCell(new Phrase(cab, fuenteCabecera));
                celda.BackgroundColor = colorCabecera;
                celda.HorizontalAlignment = Element.ALIGN_CENTER;
                celda.Padding = 8;
                tabla.AddCell(celda);
            }

            // Filas con los datos de cada billete
            foreach (DataRow row in dtItems.Rows)
            {
                tabla.AddCell(new PdfPCell(new Phrase(row["Origen"].ToString(), fuenteNormal)) { Padding = 6 });
                tabla.AddCell(new PdfPCell(new Phrase(row["Destino"].ToString(), fuenteNormal)) { Padding = 6 });
                tabla.AddCell(new PdfPCell(new Phrase(Convert.ToDateTime(row["FechaViaje"]).ToString("dd/MM/yyyy HH:mm"), fuenteNormal)) { Padding = 6 });
                tabla.AddCell(new PdfPCell(new Phrase(Convert.ToDecimal(row["PrecioBase"]).ToString("N2") + "€", fuenteNormal)) { Padding = 6, HorizontalAlignment = Element.ALIGN_RIGHT });
            }

            doc.Add(tabla);
            doc.Add(Chunk.NEWLINE);

            // Total
            doc.Add(new Paragraph("Total pagado: " + total.ToString("N2") + "€", fuenteTotal));
            doc.Add(Chunk.NEWLINE);
            doc.Add(new Paragraph("Gracias por viajar con ReVuelo. ¡Buen viaje!", fuenteNormal));

            doc.Close();
            Response.End();
        }
    }
}