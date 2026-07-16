using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Web.UI;
using library.CAD;
using Stripe;
using Stripe.Checkout;

namespace WebRevuelo
{
    public partial class Checkout : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["idUsuario"] == null)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                ProcesarPagoStripe();
            }
        }

        private void ProcesarPagoStripe()
        {
            try
            {
                // Configuración de la API Key de Stripe
                StripeConfiguration.ApiKey = ConfigurationManager.AppSettings["StripeSecretKey"];
                int idUsuario = Convert.ToInt32(Session["idUsuario"]);
                string idBilleteDirecto = Request.QueryString["id"];
                DataTable dtItems;

                // Carga el producto por compra directa o extrae el carrito del usuario
                if (!string.IsNullOrEmpty(idBilleteDirecto))
                {
                    Session["IdCompraDirecta"] = idBilleteDirecto;
                    CADBIllete billeteCAD = new CADBIllete();
                    dtItems = billeteCAD.ObtenerDetalle(int.Parse(idBilleteDirecto));
                }
                else
                {
                    CarritoCompraCAD carritoCAD = new CarritoCompraCAD();
                    dtItems = carritoCAD.ObtenerCarritoUsuario(idUsuario);
                }

                if (dtItems == null || dtItems.Rows.Count == 0)
                {
                    Response.Redirect("~/Carrito.aspx");
                    return;
                }

                // Definición de las opciones y URLs de retorno de la pasarela de pago
                var options = new SessionCreateOptions
                {
                    SuccessUrl = "https://localhost:44375/PagoExitoso.aspx?session_id={CHECKOUT_SESSION_ID}",
                    CancelUrl = "https://localhost:44375/Carrito.aspx",
                    PaymentMethodTypes = new List<string> { "card" },
                    LineItems = new List<SessionLineItemOptions>(),
                    Mode = "payment",
                };

                // Mapeo e inclusión de artículos al desglose de Stripe (unidades en céntimos)
                foreach (DataRow row in dtItems.Rows)
                {
                    options.LineItems.Add(new SessionLineItemOptions
                    {
                        PriceData = new SessionLineItemPriceDataOptions
                        {
                            UnitAmount = (long)(Convert.ToDecimal(row["PrecioBase"]) * 100),
                            Currency = "eur",
                            ProductData = new SessionLineItemPriceDataProductDataOptions
                            {
                                Name = row["Origen"].ToString() + " - " + row["Destino"].ToString(),
                                Description = "Viaje: " + Convert.ToDateTime(row["FechaViaje"]).ToShortDateString()
                            },
                        },
                        Quantity = 1,
                    });
                }

                // Inicialización del servicio externo y redirección a la pasarela segura
                var service = new SessionService();
                Session session = service.Create(options);

                Response.Redirect(session.Url, false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (System.Threading.ThreadAbortException) { }
            catch (Exception)
            {
                Response.Redirect("~/Carrito.aspx?error=payment_failed");
            }
        }
    }
}