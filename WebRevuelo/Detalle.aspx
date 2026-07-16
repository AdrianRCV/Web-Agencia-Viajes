<%@ Page Title="Detalle del Viaje" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Detalle.aspx.cs" Inherits="WebRevuelo.Detalle" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div style="background-image: linear-gradient(rgba(49, 18, 75, 0.5), rgba(49, 18, 75, 0.8)), url('<%= RutaImagen %>'); background-size: cover; background-position: center; padding: 140px 0 60px 0; color: white;">
        <div class="container">
            <div class="d-flex align-items-center">
                <asp:Image ID="imgTransporte" runat="server" style="width: 55px; margin-right: 20px; filter: brightness(0) invert(1); opacity: 0.9;" />
                <div>
                    <h1 class="fw-bold mb-0 text-white" style="font-size: 42px; text-shadow: 0 2px 4px rgba(0,0,0,0.5); letter-spacing: -1px;">
                        <asp:Label ID="lblRuta" runat="server"></asp:Label>
                    </h1>
                    <span class="badge bg-warning text-dark mt-2" style="font-weight: 700; padding: 6px 12px; border-radius: 4px;">OFERTA EXCLUSIVA</span>
                </div>
            </div>
        </div>
    </div>

    <div class="container" style="padding-top: 40px; padding-bottom: 80px;">
        <div class="row">
            <div class="col-lg-8">
                <div class="card shadow-sm p-4" style="border-radius: 20px; border: 1px solid #e2e8f0;">
                    <div class="row">
                        <div class="col-md-6 mb-4">
                            <h6 class="text-muted text-uppercase small fw-bold" style="letter-spacing: 0.5px;">Fecha de Salida</h6>
                            <p class="fs-5 fw-semibold mb-0"><asp:Label ID="lblFecha" runat="server"></asp:Label></p>
                        </div>
                        <div class="col-md-6 mb-4">
                            <h6 class="text-muted text-uppercase small fw-bold" style="letter-spacing: 0.5px;">Operado por</h6>
                            <p class="fs-5 fw-semibold text-primary mb-0"><asp:Label ID="lblAgencia" runat="server"></asp:Label></p>
                        </div>
                        <div class="col-md-6 mb-4">
                            <h6 class="text-muted text-uppercase small fw-bold" style="letter-spacing: 0.5px;">Tipo de Transporte</h6>
                            <p class="fs-5 fw-semibold mb-0"><asp:Label ID="lblTransporte" runat="server"></asp:Label></p>
                        </div>
                        <div class="col-md-6 mb-4">
                            <h6 class="text-muted text-uppercase small fw-bold" style="letter-spacing: 0.5px;">Categoría</h6>
                            <p class="fs-5 fw-semibold mb-0"><span class="badge border text-secondary" style="font-weight: 600; padding: 6px 10px;">Clase Turista</span></p>
                        </div>
                    </div>

                    <div class="mt-2 p-3 bg-light" style="border-radius: 10px; border: 1px solid #edf2f7;">
                        <p class="mb-0 small text-muted">
                            <i class="fa fa-info-circle me-2 text-primary"></i> 
                            Este billete permite un cambio de fecha gratuito hasta 48 horas antes del viaje.
                        </p>
                    </div>
                </div>
            </div>

            <div class="col-lg-4">
                <div class="card shadow-lg text-center p-4" style="border-radius: 20px; background: #f8f9fa; border: 1px solid #e2e8f0;">
                    <h6 class="text-muted" style="font-weight: 500;">Precio Final</h6>
                    <h2 class="display-4 fw-bold text-primary mb-4" style="color: #003580 !important;">
                        <asp:Label ID="lblPrecio" runat="server"></asp:Label>€
                    </h2>
                    
                    <div class="d-grid gap-3">
                        <asp:Button ID="btnCarrito" runat="server" Text="Añadir al Carrito" 
                            OnClick="btnCarrito_Click" CssClass="btn btn-outline-primary btn-lg fw-bold" style="border-radius: 30px; padding: 12px;" />
                        
                        <asp:Button ID="btnComprar" runat="server" Text="Comprar Ahora" 
                            OnClick="btnComprar_Click" CssClass="btn btn-warning btn-lg text-white fw-bold" style="border-radius: 30px; background: #fa9e1b; padding: 12px; border: none;" />
                    </div>

                    <p class="mt-4 small text-muted mb-0">
                        Pago seguro garantizado <br />
                        <i class="fa fa-cc-visa mx-1"></i> <i class="fa fa-cc-mastercard mx-1"></i> <i class="fa fa-paypal mx-1"></i>
                    </p>
                </div>
            </div>
        </div>

        <div class="row mt-5">
            <div class="col-12">
                <div class="card shadow-sm p-4" style="border-radius: 20px; border: 1px solid #e2e8f0;">
                    <h5 class="fw-bold mb-3" style="color: #31124b;"><i class="fa fa-map-marker text-warning me-2"></i>Itinerario del Trayecto</h5>
                    <div style="width: 100%; height: 450px; border-radius: 12px; overflow: hidden; border: 1px solid #edf2f7;">
                        <iframe src="<%= UrlMapa %>" width="100%" height="100%" style="border:0;" allowfullscreen="" loading="lazy" referrerpolicy="no-referrer-when-downgrade"></iframe>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>