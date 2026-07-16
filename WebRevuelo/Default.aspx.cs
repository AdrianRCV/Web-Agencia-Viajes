using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using library.CAD;

namespace WebRevuelo
{
    public partial class _Default : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Carga inicial: vincula las ofertas destacadas solo la primera vez
            if (!IsPostBack)
            {
                CargarBilletesDestacados();
            }
        }

        // Obtiene los 3 billetes más relevantes y los enlaza al Repeater del frontend
        private void CargarBilletesDestacados()
        {
            try
            {
                CADBIllete cad = new CADBIllete();
                DataTable dt = cad.ListarDestacados(3);

                if (dt == null || dt.Rows.Count == 0)
                {
                    Response.Write("<script>console.log('La consulta no devolvió datos');</script>");
                }

                rptDestacados.DataSource = dt;
                rptDestacados.DataBind();
            }
            catch (Exception ex)
            {
                // Renderiza un bloque de alerta visible si falla la conexión o consulta
                Response.Write("<div style='color:red; background:white; padding:20px; border:5px solid red; position:absolute; z-index:9999;'>");
                Response.Write("<h3>Error cargando destacados:</h3>");
                Response.Write("<strong>Mensaje:</strong> " + ex.Message);
                Response.Write("</div>");
            }
        }

        // Recoge los filtros de búsqueda y redirecciona pasándolos por QueryString
        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            string origen = txtOrigen.Text.Trim();
            string destino = txtDestino.Text.Trim();
            string fecha = txtFecha.Text;
            string transporte = ddlTransporte.SelectedValue;

            Response.Redirect($"Resultados.aspx?ori={origen}&des={destino}&fec={fecha}&tra={transporte}");
        }

        // Escanea y devuelve la ruta de la primera imagen válida encontrada en el servidor
        public string ObtenerImagenDestino(string destino)
        {
            if (string.IsNullOrEmpty(destino)) return "/Assets/images/Destinos/default.jpg";

            // Sanitización estricta: quita espacios y convierte acentos a caracteres planos
            string destinoLimpio = destino.ToLower().Trim()
                .Replace("á", "a").Replace("é", "e").Replace("í", "i").Replace("ó", "o").Replace("ú", "u")
                .Replace(" ", "_");

            // Comprobación multiformato secuencial sobre el sistema de archivos físico
            string[] extensions = { ".jpg", ".jpeg", ".png", ".avif" };
            foreach (string ext in extensions)
            {
                string rutaRelativa = $"Assets/images/Destinos/{destinoLimpio}{ext}";
                if (System.IO.File.Exists(Server.MapPath("~/" + rutaRelativa)))
                {
                    return "/" + rutaRelativa;
                }
            }

            return "/Assets/images/Destinos/default.jpg";
        }
    }
}