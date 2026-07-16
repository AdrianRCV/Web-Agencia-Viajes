using System;
using System.Data;
using library.CAD;

namespace WebRevuelo
{
    public partial class MisPedidos : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Control de acceso: si no está logueado, redirige a Login
            if (Session["idUsuario"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            // Carga inicial: llena el listado de viajes comprados
            if (!IsPostBack)
            {
                CargarMisViajes();
            }
        }

        // Recupera el historial de billetes adquiridos por el usuario activo
        private void CargarMisViajes()
        {
            int idUsuario = Convert.ToInt32(Session["idUsuario"]);

            // Consulta al CAD el listado de billetes vinculados al ID de usuario
            CADBIllete cad = new CADBIllete();
            DataTable dt = cad.ObtenerBilletesPorUsuario(idUsuario);

            // Si existen registros, los vincula al Repeater; si no, muestra el panel vacío
            if (dt != null && dt.Rows.Count > 0)
            {
                rptMisViajes.DataSource = dt;
                rptMisViajes.DataBind();
                pnlVacio.Visible = false;
            }
            else
            {
                pnlVacio.Visible = true;
            }
        }
    }
}