using System;
using System.IO;
using System.Web.UI;
using library.CAD;
using library.EN;

namespace WebRevuelo.Admin
{
    public partial class GestionarRutas : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Control de acceso: valida que el usuario esté autenticado
            if (Session["idUsuario"] == null || Session["rol"] == null)
            {
                Response.Redirect("~/Default.aspx");
                return;
            }

            // Seguridad por rol: si es cliente estándar (rol 0), deniega el acceso
            int rol = Convert.ToInt32(Session["rol"]);
            if (rol == 0)
            {
                Response.Redirect("~/Default.aspx");
                return;
            }

            // Carga inicial de la tabla de rutas existentes
            if (!IsPostBack)
            {
                CargarRutas();
            }
        }

        // Obtiene las rutas del CAD y las enlaza al GridView de la interfaz
        private void CargarRutas()
        {
            try
            {
                RutaCAD cad = new RutaCAD();
                gvRutas.DataSource = cad.ListarRutas();
                gvRutas.DataBind();
            }
            catch (Exception ex)
            {
                lblMensaje.CssClass = "text-danger small ms-3";
                lblMensaje.Text = "Error al cargar las rutas: " + ex.Message;
            }
        }

        // Procesa el formulario, guarda la imagen y registra la nueva ruta
        protected void btnGuardarRuta_Click(object sender, EventArgs e)
        {
            string origen = txtOrigen.Text.Trim();
            string destino = txtDestino.Text.Trim();

            // Validación de campos obligatorios
            if (string.IsNullOrEmpty(origen) || string.IsNullOrEmpty(destino))
            {
                lblMensaje.CssClass = "text-danger small ms-3";
                lblMensaje.Text = "Por favor, rellena todos los campos.";
                return;
            }

            // Validación de presencia de archivo de imagen
            if (!fuImagen.HasFile)
            {
                lblMensaje.CssClass = "text-danger small ms-3";
                lblMensaje.Text = "Por favor, selecciona una imagen para el destino.";
                return;
            }

            // Validación de formatos de imagen permitidos (multiformato)
            string extension = Path.GetExtension(fuImagen.FileName).ToLower();
            if (extension != ".jpg" && extension != ".jpeg" && extension != ".png" && extension != ".avif")
            {
                lblMensaje.CssClass = "text-danger small ms-3";
                lblMensaje.Text = "Formato no soportado. Sube una imagen .jpg, .jpeg, .png o .avif.";
                return;
            }

            try
            {
                // Sanitización de la cadena: pasa a minúsculas, quita acentos y espacios
                string destinoLimpio = destino.ToLower().Trim()
                    .Replace("á", "a").Replace("é", "e").Replace("í", "i").Replace("ó", "o").Replace("ú", "u")
                    .Replace(" ", "_");

                string nombreArchivo = destinoLimpio + extension;
                string rutaGuardado = Server.MapPath("~/Assets/images/Destinos/" + nombreArchivo);

                // Creación física del directorio de almacenamiento si no existe
                string carpetaDestinos = Server.MapPath("~/Assets/images/Destinos/");
                if (!Directory.Exists(carpetaDestinos))
                {
                    Directory.CreateDirectory(carpetaDestinos);
                }

                // Guarda el archivo de imagen en el servidor
                fuImagen.SaveAs(rutaGuardado);

                // Instancia y mapea los datos en la entidad de negocio (EN)
                RutaEN en = new RutaEN();
                en.Origen = origen;
                en.Destino = destino;

                // Llama al componente de acceso a datos (CAD) para el INSERT en BD
                RutaCAD cad = new RutaCAD();
                bool exito = cad.Create(en);

                if (exito)
                {
                    lblMensaje.CssClass = "text-success small ms-3";
                    lblMensaje.Text = "Ruta e imagen creadas correctamente.";
                    txtOrigen.Text = "";
                    txtDestino.Text = "";
                    CargarRutas(); // Refresca el GridView para mostrar la nueva fila
                }
                else
                {
                    lblMensaje.CssClass = "text-danger small ms-3";
                    lblMensaje.Text = "No se pudo insertar la ruta en la base de datos.";
                }
            }
            catch (Exception ex)
            {
                lblMensaje.CssClass = "text-danger small ms-3";
                lblMensaje.Text = "Error: " + ex.Message;
            }
        }
    }
}