using System;
using library.EN;

namespace WebRevuelo.Admin
{
    public partial class EditarUsuario : System.Web.UI.Page
    {
        private string emailUsuario; // Guarda el email del usuario extraído de la URL

        protected void Page_Load(object sender, EventArgs e)
        {
            // Filtro de seguridad: si no es admin (rol >= 1), lo expulsa
            if (Session["rol"] == null || Convert.ToInt32(Session["rol"]) < 1)
            {
                Response.Redirect("~/Default.aspx");
                return;
            }

            emailUsuario = Request.QueryString["email"];

            // Valida que el email de la URL no esté vacío
            if (string.IsNullOrEmpty(emailUsuario))
            {
                Response.Redirect("GestionarUsuarios.aspx");
                return;
            }

            // Primera carga: recupera y pinta los datos actuales
            if (!IsPostBack)
            {
                CargarDatos();
            }
        }

        // Busca el usuario por su email y rellena los campos del formulario
        private void CargarDatos()
        {
            UsuarioEN user = new UsuarioEN();
            user.Email = emailUsuario;

            // Si existe en la BD, mapea los datos a los controles de la interfaz
            if (user.readByEmail())
            {
                txtEmail.Text = user.Email;
                txtNombreCompleto.Text = user.Nombre + " " + user.Apellidos;
                ddlRol.SelectedValue = user.Rol.ToString();
            }
            else
            {
                Response.Redirect("GestionarUsuarios.aspx");
            }
        }

        // Procesa y guarda las modificaciones del rol en la base de datos
        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                UsuarioEN user = new UsuarioEN();
                user.Email = emailUsuario;

                // Verifica la existencia del usuario antes de proceder
                if (user.readByEmail())
                {
                    // Asigna el nuevo rol seleccionado en el desplegable
                    user.Rol = Convert.ToInt32(ddlRol.SelectedValue);

                    // Lanza el UPDATE y muestra mensaje de éxito si todo va bien
                    if (user.update())
                    {
                        pnlMensaje.Visible = true;
                        pnlMensaje.CssClass = "alert alert-success";
                        litMensaje.Text = "¡Rol actualizado con éxito!";
                    }
                }
            }
            catch (Exception ex)
            {
                // Captura y renderiza cualquier excepción de conversión o de la BD
                pnlMensaje.Visible = true;
                pnlMensaje.CssClass = "alert alert-danger";
                litMensaje.Text = "Error: " + ex.Message;
            }
        }
    }
}