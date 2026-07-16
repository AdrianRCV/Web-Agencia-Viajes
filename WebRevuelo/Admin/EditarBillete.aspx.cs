using System;
using System.Data;
using library.EN;
using library.CAD;

namespace WebRevuelo.Admin
{
    public partial class EditarBillete : System.Web.UI.Page
    {
        private int idBillete; // Almacena el ID del billete a editar

        protected void Page_Load(object sender, EventArgs e)
        {
            // Valida que el ID recibido por URL sea un entero válido
            if (!int.TryParse(Request.QueryString["id"], out idBillete))
            {
                Response.Redirect("GestionarBillete.aspx");
                return;
            }

            // Carga inicial de datos de la página (evita recargas en PostBack)
            if (!IsPostBack)
            {
                litIdBillete.Text = idBillete.ToString();
                CargarDesplegables();
                CargarDatosBillete();
            }
        }

        // Llena los desplegables de rutas y transportes desde la base de datos
        private void CargarDesplegables()
        {
            CADBIllete cad = new CADBIllete();

            // Desplegable de Rutas
            ddlRuta.DataSource = cad.ObtenerRutas();
            ddlRuta.DataTextField = "NombreRuta";
            ddlRuta.DataValueField = "IdRuta";
            ddlRuta.DataBind();

            // Desplegable de Transportes
            ddlTransporte.DataSource = cad.ObtenerTransportes();
            ddlTransporte.DataTextField = "Tipo";
            ddlTransporte.DataValueField = "IdTransporte";
            ddlTransporte.DataBind();
        }

        // Recupera los datos actuales del billete y los muestra en el formulario
        private void CargarDatosBillete()
        {
            CADBIllete cad = new CADBIllete();
            DataTable dt = cad.ObtenerDetalle(idBillete);

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];

                // Formatea el precio para el input
                txtPrecio.Text = row["PrecioBase"].ToString().Replace(',', '.');

                // Formatea la fecha para el input datetime-local de HTML5
                DateTime fecha = Convert.ToDateTime(row["FechaViaje"]);
                txtFecha.Text = fecha.ToString("yyyy-MM-ddTHH:mm");

                // Selecciona los elementos correspondientes en los desplegables
                ddlRuta.SelectedValue = row["IdRuta"].ToString();
                ddlTransporte.SelectedValue = row["IdTransporte"].ToString();
            }
        }

        // Recoge los nuevos datos del formulario y actualiza el billete
        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                int idActual = int.Parse(Request.QueryString["id"]);

                // Instancia la entidad (EN) y asigna los datos modificados
                BilleteEN en = new BilleteEN();
                en.ID_billete = idActual;
                en.Precio_base = float.Parse(txtPrecio.Text.Replace('.', ','));
                en.Fecha_viaje = DateTime.Parse(txtFecha.Text);
                en.Id_ruta = int.Parse(ddlRuta.SelectedValue);
                en.Id_transporte = int.Parse(ddlTransporte.SelectedValue);

                // Valores fijos por defecto para cumplir con la estructura
                en.Id_agencia = 1;
                en.Id_categoria = 1;
                en.Id_oferta = 1;

                // Envía la entidad al CAD para ejecutar el UPDATE en la BD
                CADBIllete cad = new CADBIllete();
                if (cad.Update(en))
                {
                    Response.Redirect("GestionarBillete.aspx?msg=updated");
                }
            }
            catch (Exception ex)
            {
                // Muestra un panel de error en caso de fallo en la conversión o BD
                pnlMensaje.Visible = true;
                pnlMensaje.CssClass = "alert alert-danger";
                litMensaje.Text = "Error al actualizar: " + ex.Message;
            }
        }
    }
}