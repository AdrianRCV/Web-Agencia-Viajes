using System;
using System.Collections.Generic;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using library.CAD;

namespace WebRevuelo
{
    public partial class Carrito : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Control de acceso: si no está logueado, redirige a Login
            if (Session["idUsuario"] == null) Response.Redirect("Login.aspx");

            // Carga inicial de los elementos del carrito
            if (!IsPostBack)
            {
                CargarCarrito();
            }
        }

        // Recupera los productos del carrito y calcula el importe total
        private void CargarCarrito()
        {
            if (Session["idUsuario"] == null) return;

            int idUsuario = Convert.ToInt32(Session["idUsuario"]);
            CarritoCompraCAD cad = new CarritoCompraCAD();
            DataTable dt = cad.ObtenerCarritoUsuario(idUsuario);

            // Si el carrito tiene productos, procesa y calcula los totales
            if (dt != null && dt.Rows.Count > 0)
            {
                decimal total = 0;
                // Suma iterativa del precio de cada billete en el DataTable
                foreach (DataRow fila in dt.Rows)
                {
                    total += Convert.ToDecimal(fila["PrecioBase"]);
                }

                // Vincula los datos al Repeater del frontend
                rptCarrito.DataSource = dt;
                rptCarrito.DataBind();

                // Muestra el total formateado con dos decimales y la cantidad de items
                lblTotal.Text = total.ToString("N2") + "€";
                lblCantidad.Text = dt.Rows.Count.ToString();
                pnlVacio.Visible = false; // Oculta el panel de carrito vacío
            }
            else
            {
                // Si está vacío, limpia el Repeater y muestra el estado inicial/vacío
                rptCarrito.DataSource = null;
                rptCarrito.DataBind();
                pnlVacio.Visible = true;
                lblTotal.Text = "0,00€";
                lblCantidad.Text = "0";
            }
        }

        // Redirige al proceso de compra pasándole los elementos acumulados
        protected void btnConfirmarPago_Click(object sender, EventArgs e)
        {
            if (Session["idUsuario"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            // Limpia flag de compra directa para procesar todo el carrito en Checkout
            Session["IdCompraDirecta"] = null;
            Response.Redirect("Checkout.aspx");
        }

        // Elimina un billete específico del carrito del usuario
        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;
            int idBillete = int.Parse(btn.CommandArgument);
            int idUsuario = Convert.ToInt32(Session["idUsuario"]);

            CarritoCompraCAD cad = new CarritoCompraCAD();
            cad.EliminarDelCarrito(idUsuario, idBillete);

            CargarCarrito();

            // Comunicación entre páginas: refresca el contador de la Barra de Navegación (MasterPage)
            var master = this.Master as SiteMaster;
            if (master != null)
            {
                master.ActualizarContadorCarrito();
            }
        }
    }
}