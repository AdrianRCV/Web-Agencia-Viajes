using System;
using System.Data;
using System.Web.UI.WebControls;
using library.EN;
using library.CAD;

namespace WebRevuelo.Admin
{
    public partial class GestionarUsuarios : System.Web.UI.Page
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
                CargarUsuarios();
            }
        }

        // Recupera todos los usuarios de la BD y los vincula al GridView
        private void CargarUsuarios()
        {
            try
            {
                UsuarioCAD cad = new UsuarioCAD();
                DataSet ds = cad.readAll(); // Devuelve un DataSet desconectado de la BD

                // Extrae la tabla específica "Usuario" del DataSet y la enlaza
                gvUsuarios.DataSource = ds.Tables["Usuario"];
                gvUsuarios.DataBind();
            }
            catch (Exception ex)
            {
                lblMensaje.Text = "Error al cargar usuarios: " + ex.Message;
                lblMensaje.CssClass = "text-danger";
            }
        }

        // Evento que se dispara al pulsar el botón "Eliminar" en una fila del GridView
        protected void gvUsuarios_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                // Obtiene el Email (clave primaria del GridView) de la fila seleccionada
                string email = gvUsuarios.DataKeys[e.RowIndex].Value.ToString();

                // Instancia la entidad (EN) y asigna la clave para el borrado
                UsuarioEN user = new UsuarioEN();
                user.Email = email;

                // Envía el objeto al CAD para ejecutar el DELETE físico en la BD
                UsuarioCAD cad = new UsuarioCAD();
                cad.delete(user);

                CargarUsuarios(); // Refresca el GridView para mostrar la lista actualizada
                lblMensaje.Text = "Usuario eliminado correctamente.";
                lblMensaje.CssClass = "text-success";
            }
            catch (Exception ex)
            {
                // Captura fallos (ej. si el usuario tiene pedidos asociados en la BD)
                lblMensaje.Text = "Error al eliminar: " + ex.Message;
                lblMensaje.CssClass = "text-danger";
            }
        }
    }
}