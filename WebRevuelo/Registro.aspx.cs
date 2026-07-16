using System;
using System.Web;
using library.CAD;
using library.EN;
using Microsoft.Owin.Security;

namespace WebRevuelo
{
    public partial class Registro : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        protected void btnGoogle_Click(object sender, EventArgs e)
        {
            var properties = new AuthenticationProperties { RedirectUri = "Login.aspx?auth=google" };
            Context.GetOwinContext().Authentication.Challenge(properties, "Google");
            Response.StatusCode = 401;
            Response.End();
        }

        protected void btnRegistrar_Click(object sender, EventArgs e)
        {

            if (Page.IsValid)
            {
                try
                {

                    UsuarioEN nuevoUsuario = new UsuarioEN();
                    nuevoUsuario.Nombre = txtNombre.Text.Trim();
                    nuevoUsuario.Apellidos = txtApellidos.Text.Trim();
                    nuevoUsuario.Email = txtEmail.Text.Trim();
                    nuevoUsuario.Password = txtPassword.Text.Trim();
                    nuevoUsuario.Rol = 0; // Asignar rol de usuario regular


                    bool exito = nuevoUsuario.create();

                    if (exito)
                    {
                        lblMensaje.Text = "¡Registro completado con éxito! Ahora puedes iniciar sesión.";
                        lblMensaje.ForeColor = System.Drawing.Color.Green;


                    }
                    else
                    {
                        lblMensaje.Text = "No se pudo registrar el usuario.";
                        lblMensaje.ForeColor = System.Drawing.Color.Red;
                    }
                }
                catch (Exception ex)
                {

                    lblMensaje.Text = "Error en la base de datos: Ya existe un usuario con ese email.";
                    lblMensaje.ForeColor = System.Drawing.Color.Red;
                }
            }
        }

        protected void txtNombre_TextChanged(object sender, EventArgs e)
        {

        }
    }
}