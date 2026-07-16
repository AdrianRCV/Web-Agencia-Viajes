using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using library.EN;
using library.CAD;

namespace WebRevuelo
{
    public partial class AsistenteAyuda : System.Web.UI.Page
    {
        // Propiedad para almacenar los datos desconectados en la sesión de este usuario
        private List<PreguntaEN> ListaPreguntasMemoria
        {
            get
            {
                if (Session["ListaPreguntasAsistente"] == null)
                {
                    CargarDatosDesconectados();
                }
                return (List<PreguntaEN>)Session["ListaPreguntasAsistente"];
            }
            set
            {
                Session["ListaPreguntasAsistente"] = value;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Primera vez que entra: descarga datos y enlaza al control visual
                CargarDatosDesconectados();
                EnlazarControles(ListaPreguntasMemoria);
            }
        }

        /// <summary>
        /// Único punto que conecta con la BD para traer el DataSet/Lista en modo desconectado
        /// </summary>
        private void CargarDatosDesconectados()
        {
            PreguntaCAD cad = new PreguntaCAD();

            // Si modificaste ReadPreguntas para que use SqlDataAdapter y devuelva la List<PreguntaEN>:
            List<PreguntaEN> preguntasBD = cad.ReadPreguntas();

            // Si tu ReadPreguntas original devolvía bool y llenaba una propiedad interna, 
            // asegúrate de adaptarlo o clonar la lista aquí. 
            // Suponemos la implementación limpia del modelo desconectado que devuelve la lista:
            if (preguntasBD != null)
            {
                ListaPreguntasMemoria = preguntasBD;
            }
            else
            {
                ListaPreguntasMemoria = new List<PreguntaEN>();
            }
        }

        private void EnlazarControles(List<PreguntaEN> fuentesDeDatos)
        {
            rptPreguntas.DataSource = fuentesDeDatos;
            rptPreguntas.DataBind();
        }

        /// <summary>
        /// BÚSQUEDA DESCONECTADA: Filtra los datos que YA están almacenados en la memoria de la sesión
        /// </summary>
        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            string criterio = txtBuscar.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(criterio))
            {
                EnlazarControles(ListaPreguntasMemoria);
            }
            else
            {
                // Operación LINQ exclusivamente sobre la memoria RAM (sin tocar SQL Server)
                var resultadoFiltrado = ListaPreguntasMemoria
                    .Where(p => p.Pregunta.ToLower().Contains(criterio) ||
                                p.Respuesta.ToLower().Contains(criterio))
                    .ToList();

                EnlazarControles(resultadoFiltrado);
            }
        }

        protected void lnkLimpiar_Click(object sender, EventArgs e)
        {
            txtBuscar.Text = string.Empty;
            EnlazarControles(ListaPreguntasMemoria);
        }
    }
}