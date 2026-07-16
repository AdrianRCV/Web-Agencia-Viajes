using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Web;
using library.CAD;

namespace WebRevuelo
{
    public partial class Detalle : System.Web.UI.Page
    {
        public string RutaImagen { get; set; } // Ruta dinámica del fondo de destino
        public string UrlMapa { get; set; }   // URL incrustable para el iframe de Google Maps

        protected void Page_Load(object sender, EventArgs e)
        {
            // Recupera el ID del billete desde la URL; si no existe, vuelve al inicio
            if (!IsPostBack)
            {
                string idStr = Request.QueryString["id"];
                if (!string.IsNullOrEmpty(idStr))
                {
                    CargarDatosBillete(int.Parse(idStr));
                }
                else
                {
                    Response.Redirect("Default.aspx");
                }
            }
        }

        // Obtiene la información del billete seleccionado y la renderiza
        private void CargarDatosBillete(int id)
        {
            CADBIllete cad = new CADBIllete();
            DataTable dt = cad.ObtenerDetalle(id);

            if (dt.Rows.Count > 0)
            {
                DataRow fila = dt.Rows[0];
                string origen = fila["Origen"].ToString();
                string destino = fila["Destino"].ToString();

                // Mapeo de datos a las etiquetas de la interfaz
                lblRuta.Text = $"{origen} - {destino}";
                lblFecha.Text = Convert.ToDateTime(fila["FechaViaje"]).ToString("dd/MM/yyyy HH:mm");
                lblAgencia.Text = fila["NombreAgencia"].ToString();
                lblTransporte.Text = fila["TipoTransporte"].ToString();
                lblPrecio.Text = Convert.ToDecimal(fila["PrecioBase"]).ToString("N2");

                // Asigna icono representativo según el medio de transporte
                string tipo = fila["TipoTransporte"].ToString();
                imgTransporte.ImageUrl = tipo == "Avion" ? "Assets/images/departure.png" : "Assets/images/bus.png";

                // Inyección dinámica de variables de texto en los parámetros del mapa
                UrlMapa = $"https://maps.google.com/maps?q={HttpUtility.UrlEncode(origen)}+to+{HttpUtility.UrlEncode(destino)}&t=&z=6&ie=UTF8&iwloc=&output=embed";

                if (string.IsNullOrEmpty(destino))
                {
                    RutaImagen = "/Assets/images/Destinos/default.jpg";
                }
                else
                {
                    // Sanitización de la cadena de texto para buscar la imagen asociada
                    string destinoLimpio = destino.ToLower().Trim()
                        .Replace("á", "a").Replace("é", "e").Replace("í", "i").Replace("ó", "o").Replace("ú", "u")
                        .Replace(" ", "_");

                    // Escaneo físico de extensiones en el disco duro del servidor
                    bool imagenEncontrada = false;
                    string[] extensions = { ".jpg", ".jpeg", ".png", ".avif" };
                    foreach (string ext in extensions)
                    {
                        string rutaRelativa = $"Assets/images/Destinos/{destinoLimpio}{ext}";
                        if (File.Exists(Server.MapPath("~/" + rutaRelativa)))
                        {
                            RutaImagen = "/" + rutaRelativa;
                            imagenEncontrada = true;
                            break;
                        }
                    }

                    if (!imagenEncontrada)
                    {
                        RutaImagen = "/Assets/images/Destinos/default.jpg";
                    }
                }
            }
        }

        // Inserta el artículo actual en la tabla relacional de compra
        protected void btnCarrito_Click(object sender, EventArgs e)
        {
            if (Session["idUsuario"] == null)
            {
                Response.Redirect("Login.aspx?msg=Inicia sesion para comprar");
                return;
            }

            int idUsuario = Convert.ToInt32(Session["idUsuario"]);
            int idBillete = int.Parse(Request.QueryString["id"]);

            CarritoCompraCAD cadCarrito = new CarritoCompraCAD();
            cadCarrito.InsertarEnCarrito(idUsuario, idBillete);

            Response.Redirect("Carrito.aspx");
        }

        // Redirige directamente al pago individual saltándose la bolsa del carrito
        protected void btnComprar_Click(object sender, EventArgs e)
        {
            if (Session["idUsuario"] == null)
            {
                Response.Redirect("Login.aspx");
            }
            else
            {
                Response.Redirect("Checkout.aspx?id=" + Request.QueryString["id"]);
            }
        }
    }
}