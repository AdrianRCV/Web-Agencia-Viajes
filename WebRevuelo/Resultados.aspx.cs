using System;
using System.Data;
using library.CAD; // <--- ESTO SOLUCIONA EL ERROR DE BilleteCAD
using library.EN;

namespace WebRevuelo
{
    public partial class Resultados : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // 1. Recuperamos los datos de la URL (QueryString)
                string ori = Request.QueryString["ori"];
                string des = Request.QueryString["des"];
                string fec = Request.QueryString["fec"];
                string tra = Request.QueryString["tra"];

                try
                {
                    // 2. Llamamos al CAD para obtener los datos reales de la BD
                    CADBIllete cad = new CADBIllete();
                    DataTable resultados = cad.BuscarBilletes(ori, des, fec, tra);

                    // 3. Los vinculamos al Repeater que acabamos de crear en el HTML
                    rptResultados.DataSource = resultados;
                    rptResultados.DataBind();

                    // Mensaje informativo sobre la búsqueda
                    if (resultados.Rows.Count > 0)
                    {
                        lblMensaje.Text = $"Hemos encontrado {resultados.Rows.Count} opciones para tu viaje de {ori} a {des}.";
                    }
                    else
                    {
                        lblMensaje.Text = "Lo sentimos, no hay viajes disponibles para esos criterios.";
                    }
                }
                catch (Exception ex)
                {
                    lblMensaje.Text = "Ocurrió un problema al cargar los resultados. Inténtalo de nuevo.";
                }
            }
        }
    }
}