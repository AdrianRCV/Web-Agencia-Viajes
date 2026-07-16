using System;
using System.Collections.Generic;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using library.CAD;

namespace WebRevuelo.Admin
{
    public partial class GestionarBilletes : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Filtro de seguridad: si no es administrador (rol >= 1), lo expulsa
            if (Session["rol"] == null || Convert.ToInt32(Session["rol"]) < 1)
            {
                Response.Redirect("~/Default.aspx");
                return;
            }

            // Carga inicial: llena el GridView solo la primera vez que se entra
            if (!IsPostBack)
            {
                CargarBilletes();
            }
        }

        // Recupera todos los billetes de la BD y los vincula al GridView
        private void CargarBilletes()
        {
            CADBIllete cad = new CADBIllete();
            DataTable dt = cad.ObtenerTodos();

            gvBilletes.DataSource = dt;
            gvBilletes.DataBind(); // Renderiza los datos en la tabla HTML del frontend
        }

        // Evento que se dispara al pulsar el botón "Eliminar" en una fila del GridView
        protected void gvBilletes_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            // Obtiene el ID del billete de la fila seleccionada usando DataKeys
            int idBillete = Convert.ToInt32(gvBilletes.DataKeys[e.RowIndex].Value);

            try
            {
                CADBIllete cad = new CADBIllete();

                // Llama al método del CAD para ejecutar el DELETE físico en la BD
                if (cad.Eliminar(idBillete))
                {
                    lblMensaje.Text = "Billete eliminado correctamente.";
                    lblMensaje.CssClass = "text-success fw-bold";
                }

                CargarBilletes(); // Refresca el GridView para mostrar la tabla actualizada
            }
            catch (Exception ex)
            {
                // Captura fallos (ej. restricciones de clave ajena si el billete está comprado)
                lblMensaje.Text = "Error al eliminar: " + ex.Message;
                lblMensaje.CssClass = "text-danger fw-bold";
            }
        }
    }
}