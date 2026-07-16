using System;
using System.Data;
using System.Web.UI.WebControls;
using library.CAD;
using library.EN;

namespace WebRevuelo.Admin
{
    public partial class NuevoBillete : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Filtro de seguridad: expulsa al usuario si no tiene rol asignado
            if (Session["rol"] == null) Response.Redirect("~/Default.aspx");

            // Carga inicial de desplegables (evita duplicar datos en PostBack)
            if (!IsPostBack)
            {
                CargarDesplegables();
            }
        }

        // Recupera datos de la BD y llena los desplegables del formulario
        private void CargarDesplegables()
        {
            CADBIllete cad = new CADBIllete();

            // Llena desplegable de Rutas
            DataTable rutas = cad.ObtenerRutas();
            ddlRuta.DataSource = rutas;
            ddlRuta.DataTextField = "NombreRuta";
            ddlRuta.DataValueField = "IdRuta";
            ddlRuta.DataBind();

            // Llena desplegable de Transportes
            DataTable transportes = cad.ObtenerTransportes();
            ddlTransporte.DataSource = transportes;
            ddlTransporte.DataTextField = "Tipo";
            ddlTransporte.DataValueField = "IdTransporte";
            ddlTransporte.DataBind();

            // Llena desplegable de Agencias
            DataTable agencias = cad.ObtenerAgencias();
            ddlAgencia.DataSource = agencias;
            ddlAgencia.DataTextField = "Nombre";
            ddlAgencia.DataValueField = "IdAgencia";
            ddlAgencia.DataBind();
        }

        // Valida los datos introducidos e inserta el nuevo billete en la BD
        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                // Instancia la entidad (EN) y mapea las selecciones del formulario
                BilleteEN en = new BilleteEN();
                en.Id_ruta = int.Parse(ddlRuta.SelectedValue);
                en.Id_transporte = int.Parse(ddlTransporte.SelectedValue);
                en.Id_agencia = int.Parse(ddlAgencia.SelectedValue);

                // Formatea y valida que el precio sea positivo
                en.Precio_base = float.Parse(txtPrecio.Text.Replace(".", ","));
                if (en.Precio_base <= 0)
                {
                    lblError.Text = "El precio debe ser mayor que 0.";
                    return;
                }

                // Valida que la fecha del viaje no sea pasada
                en.Fecha_viaje = DateTime.Parse(txtFecha.Text);
                if (en.Fecha_viaje < DateTime.Today)
                {
                    lblError.Text = "La fecha del viaje debe ser valida.";
                    return;
                }

                // Valores relacionales por defecto necesarios para la inserción
                en.Id_categoria = 1;
                en.Id_oferta = 1;

                // Envía la entidad al CAD para ejecutar el INSERT en la BD
                CADBIllete cad = new CADBIllete();
                if (cad.InsertarNuevo(en))
                {
                    Response.Redirect("GestionarBillete.aspx");
                }
            }
            catch (Exception ex)
            {
                lblError.Text = "Revisa los datos: " + ex.Message;
            }
        }
    }
}