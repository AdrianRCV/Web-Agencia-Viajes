using System;
using library.EN;

namespace WebRevuelo
{
    public partial class Perfil : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Control de acceso: si no hay sesión activa, redirige a Login
            if (Session["usuario"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            // Carga inicial: dibuja los datos del perfil en los inputs
            if (!IsPostBack)
            {
                CargarDatosUsuario();
            }
        }

        // Extrae el objeto de sesión y mapea las propiedades a la interfaz
        private void CargarDatosUsuario()
        {
            UsuarioEN user = (UsuarioEN)Session["usuario"];
            txtNombre.Text = user.Nombre;
            txtApellidos.Text = user.Apellidos;
            txtEmail.Text = user.Email;

            // Obtiene la primera letra del nombre para el avatar visual
            if (!string.IsNullOrEmpty(user.Nombre))
                litInicialGrande.Text = user.Nombre.Substring(0, 1).ToUpper();
        }

        // Recoge las modificaciones del formulario y actualiza los datos del usuario
        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                try
                {
                    UsuarioEN user = (UsuarioEN)Session["usuario"];

                    user.Nombre = txtNombre.Text;
                    user.Apellidos = txtApellidos.Text;

                    // Si el usuario escribió una nueva contraseña, la asigna para actualizarla
                    if (!string.IsNullOrEmpty(txtPassword.Text))
                    {
                        user.Password = txtPassword.Text;
                    }

                    // Lanza el UPDATE en cascada y refresca las variables de sesión locales
                    if (user.update())
                    {
                        Session["usuario"] = user;
                        Session["nombreUsuario"] = user.Nombre;

                        pnlMensaje.Visible = true;
                        pnlMensaje.CssClass = "alert alert-success";
                        litMensaje.Text = "¡Perfil actualizado con éxito!";

                        CargarDatosUsuario(); // Refresca la vista
                    }
                }
                catch (Exception ex)
                {
                    pnlMensaje.Visible = true;
                    pnlMensaje.CssClass = "alert alert-danger";
                    litMensaje.Text = "Error al actualizar: " + ex.Message;
                }
            }
        }
    }
}