using System;
using Microsoft.Owin;
using Microsoft.Owin.Security.Cookies;
using Microsoft.Owin.Security.Google;
using Owin;
using Microsoft.AspNet.Identity;

// Define la clase de inicio automática para el ciclo de vida del middleware OWIN
[assembly: OwinStartup(typeof(WebRevuelo.Startup))]

namespace WebRevuelo
{
    public class Startup
    {
        // Configura el pipeline de seguridad y autenticación externa al arrancar la app
        public void Configuration(IAppBuilder app)
        {
            // Activa el almacenamiento de la sesión del usuario mediante cookies tradicionales
            app.UseCookieAuthentication(new CookieAuthenticationOptions
            {
                AuthenticationType = DefaultAuthenticationTypes.ApplicationCookie,
                LoginPath = new PathString("/Login.aspx") // Redirección por defecto si no está autenticado
            });

            // Permite registrar de manera intermedia las credenciales de proveedores externos (Google)
            app.UseExternalSignInCookie(DefaultAuthenticationTypes.ExternalCookie);

            // Middleware que inyecta el flujo OAuth 2.0 enlazando las credenciales secretas de Google
            app.UseGoogleAuthentication(new GoogleOAuth2AuthenticationOptions()
            {
                ClientId = "google_client_id",
                ClientSecret = "google_client_secret"
            });
        }
    }
}
