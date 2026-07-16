using System;
using System.Security.Claims;
using System.Web;
using Microsoft.AspNet.Identity;
using Microsoft.Owin.Security;
using library.CAD;
using library.EN;

namespace WebRevuelo
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Detecta si viene redireccionado desde la pasarela externa de Google
            if (Request.QueryString["auth"] == "google")
            {
                var auth = Context.GetOwinContext().Authentication;
                var result = auth.AuthenticateAsync(DefaultAuthenticationTypes.ExternalCookie).Result;

                // Si la autenticación externa es correcta, extrae los Claims (datos del usuario)
                if (result != null && result.Identity != null)
                {
                    string email = result.Identity.FindFirstValue(ClaimTypes.Email);
                    string googleId = result.Identity.FindFirstValue(ClaimTypes.NameIdentifier);
                    string nombre = result.Identity.FindFirstValue(ClaimTypes.Name);

                    // Limpia la cookie temporal de autenticación externa
                    auth.SignOut(DefaultAuthenticationTypes.ExternalCookie);

                    // Inserta el usuario en la BD si es nuevo o actualiza su GoogleId si ya existía
                    UsuarioCAD cad = new UsuarioCAD();
                    int idUsuario = cad.LoginORegistroGoogle(email, nombre, "", googleId);

                    if (idUsuario > 0)
                    {
                        UsuarioEN uEN = new UsuarioEN();
                        uEN.IdUsuario = idUsuario;

                        // Recupera el perfil completo desde la BD para inicializar la sesión
                        if (uEN.readPorId())
                        {
                            Session["idUsuario"] = uEN.IdUsuario;
                            Session["usuario"] = uEN;
                            Session["nombreUsuario"] = uEN.Nombre;
                            Session["rol"] = uEN.Rol;

                            Response.Redirect("Default.aspx");
                        }
                    }
                }
            }
        }

        // Lanza la petición de desafío (Challenge) para redirigir al usuario al login oficial de Google
        protected void btnGoogle_Click(object sender, EventArgs e)
        {
            var properties = new AuthenticationProperties { RedirectUri = "Login.aspx?auth=google" };
            Context.GetOwinContext().Authentication.Challenge(properties, "Google");
            Response.StatusCode = 401;
            Response.End();
        }

        // Procesa el inicio de sesión tradicional mediante formulario
        protected void btnLogin_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                UsuarioEN usuario = new UsuarioEN();
                usuario.Email = txtEmail.Text.Trim();
                usuario.Password = txtPassword.Text.Trim();

                if (string.IsNullOrWhiteSpace(usuario.Email) || string.IsNullOrWhiteSpace(usuario.Password))
                {
                    lblMensaje.CssClass = "text-danger fw-bold";
                    lblMensaje.Text = "Los campos no pueden estar vacíos.";
                    return;
                }

                try
                {
                    // Compara las credenciales (mapeando internamente la contraseña haseada)
                    if (usuario.read())
                    {
                        // Inicializa las variables de estado en la memoria RAM del servidor
                        Session["usuario"] = usuario;
                        Session["idUsuario"] = usuario.IdUsuario;
                        Session["nombreUsuario"] = usuario.Nombre;
                        Session["rol"] = usuario.Rol;

                        Response.Redirect("~/Default.aspx");
                    }
                    else
                    {
                        lblMensaje.CssClass = "text-danger fw-bold";
                        lblMensaje.Text = "Email o contraseña incorrectos.";
                    }
                }
                catch (Exception)
                {
                    lblMensaje.CssClass = "text-danger fw-bold";
                    lblMensaje.Text = "Error al iniciar sesión.";
                }
            }
        }
    }
}