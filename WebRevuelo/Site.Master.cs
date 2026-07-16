using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using library.CAD;
using library.EN;

namespace WebRevuelo
{
    public partial class SiteMaster : MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Ejecuta el control visual de la barra de navegación y el carrito en cada carga
            GestionarInterfazUsuario();
            ActualizarContadorCarrito();
        }

        // Modifica dinámicamente la visibilidad del menú según el rol en sesión
        private void GestionarInterfazUsuario()
        {
            // Estado inicial por defecto: oculta todos los paneles avanzados
            phAdminLink.Visible = false;
            phAgenciaLink.Visible = false;
            phMenuBilletes.Visible = false;
            phMenuUsuarios.Visible = false;
            phMenuRutas.Visible = false;

            // Bloque para usuarios autenticados
            if (Session["idUsuario"] != null)
            {
                phInvitado.Visible = false;
                phUsuario.Visible = true;
                litNombre.Text = Session["nombreUsuario"]?.ToString();

                // Extrae la inicial del usuario para el avatar circular del menú
                if (!string.IsNullOrEmpty(litNombre.Text))
                {
                    litInicial.Text = litNombre.Text.Substring(0, 1).ToUpper();
                }

                // Evaluación del nivel de privilegios si el rol existe
                if (Session["role"] != null || Session["rol"] != null)
                {
                    phMenuBilletes.Visible = true;
                    phMenuUsuarios.Visible = true;
                    phMenuRutas.Visible = true;
                    phAgenciaLink.Visible = true;

                    int rol = Convert.ToInt32(Session["rol"]);

                    // Configuración específica de interfaz si es rol 2 (Agencia)
                    if (rol == 2)
                    {
                        phAdminLink.Visible = true;
                        phMenuRutas.Visible = true;
                    }
                }
            }
            else
            {
                // Estado para usuarios no logueados (invitados)
                phInvitado.Visible = true;
                phUsuario.Visible = false;
            }
        }

        // Consulta la BD y actualiza el número de artículos pendientes de compra
        public void ActualizarContadorCarrito()
        {
            if (Session["idUsuario"] != null)
            {
                int idUsuario = Convert.ToInt32(Session["idUsuario"]);
                CarritoCompraCAD cad = new CarritoCompraCAD();
                DataTable dt = cad.ObtenerCarritoUsuario(idUsuario);
                litCountCarrito.Text = dt.Rows.Count.ToString(); // Pinta la cantidad de filas
            }
            else
            {
                litCountCarrito.Text = "0";
            }
        }

        // Destruye el estado de la sesión activa y desautentica al usuario
        protected void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            Session.Clear();   // Vaciado de los objetos en memoria RAM
            Session.Abandon(); // Destrucción inmediata del identificador de sesión
            Response.Redirect("~/Default.aspx");
        }
    }
}