<%@ Page Title="Mis Viajes" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="MisPedidos.aspx.cs" Inherits="WebRevuelo.MisPedidos" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    
    <div style="background: #31124b; padding: 60px 0; margin-bottom: 40px;">
        <div class="container">
            <h1 class="fw-bold text-white mb-2" style="font-size: 36px; letter-spacing: -0.5px;">Mis Viajes ✈️</h1>
            <p class="text-white-50 mb-0 fs-5">Historial de billetes adquiridos y reservas activas asociados a tu cuenta.</p>
        </div>
    </div>

    <div class="container" style="padding-bottom: 80px;">
        
        <asp:Panel ID="pnlVacio" runat="server" Visible="false" CssClass="text-center py-5">
            <i class="fa fa-ticket fa-5x text-muted mb-3" style="opacity: 0.3;"></i>
            <h4 class="text-muted fw-normal">Aún no tienes billetes comprados.</h4>
            <a href="Default.aspx" class="btn btn-primary mt-3 px-4 py-2 fw-bold" style="border-radius: 25px; background: #31124b; border: none;">¡Busca tu próximo destino!</a>
        </asp:Panel>

        <div class="row">
            <asp:Repeater ID="rptMisViajes" runat="server">
                <ItemTemplate>
                    <div class="col-md-6 col-lg-4 mb-4">
                        <div class="card h-100 shadow-sm" style="border-radius: 16px; border: 1px solid #e2e8f0; overflow: hidden; background: #ffffff;">
                            
                            <div class="d-flex justify-content-between align-items-center px-3 py-2" style="background: #f8fafc; border-bottom: 1px solid #edf2f7;">
                                <span class="badge bg-success text-white text-uppercase fw-bold" style="font-size: 10px; padding: 5px 9px; border-radius: 6px; letter-spacing: 0.5px;">PAGADO</span>
                                <small class="text-muted fw-semibold" style="font-size: 12px;">ID: #<%# Eval("IdBillete") %></small>
                            </div>

                            <div class="card-body p-4">
                                <div class="d-flex align-items-center justify-content-between mb-4">
                                    <div class="text-start">
                                        <h5 class="fw-bold mb-0" style="color: #31124b; font-size: 18px;"><%# Eval("Origen") %></h5>
                                    </div>
                                    <div class="flex-grow-1 mx-3 position-relative d-flex align-items-center justify-content-center" style="height: 2px; background: #e2e8f0;">
                                        <span class="bg-white px-2" style="z-index: 2;">
                                            <i class="fa <%# Eval("TipoTransporte").ToString().ToLower().Contains("avion") || Eval("TipoTransporte").ToString().ToLower().Contains("vuelo") ? "fa-plane text-warning" : "fa-bus text-warning" %>" style="font-size: 14px;"></i>
                                        </span>
                                    </div>
                                    <div class="text-end">
                                        <h5 class="fw-bold mb-0" style="color: #31124b; font-size: 18px;"><%# Eval("Destino") %></h5>
                                    </div>
                                </div>

                                <div class="mb-4" style="font-size: 14px; color: #64748b;">
                                        <div class="mb-2 d-flex align-items-center">
                                            <i class="fa fa-calendar text-muted me-2" style="width: 16px;"></i>
                                            <span class="me-1">Fecha:</span>
                                            <span class="fw-semibold text-dark"><%# Eval("FechaViaje", "{0:dd/MM/yyyy HH:mm}") %></span>
                                        </div>
                                        <div class="d-flex align-items-center">
                                            <i class="fa fa-ticket text-muted me-2" style="width: 16px;"></i>
                                            <span class="me-1">Transporte:</span>
                                            <span class="fw-semibold text-dark"><%# Eval("TipoTransporte") %></span>
                                        </div>
                                </div>

                                <hr style="color: #e2e8f0; margin: 0 0 20px 0;" />

                                <div class="d-flex justify-content-between align-items-center">
                                    <div>
                                        <span class="text-muted small d-block" style="font-size: 11px; text-transform: uppercase; letter-spacing: 0.5px;">Importe</span>
                                        <span class="fw-bold h5 mb-0" style="color: #003580; font-size: 20px;"><%# Eval("PrecioBase", "{0:N2}") %>€</span>
                                    </div>
                                    <a href='Detalle.aspx?id=<%# Eval("IdBillete") %>' class="btn btn-outline-primary btn-sm px-3 fw-bold" style="border-radius: 20px; font-size: 13px; padding: 6px 16px; transition: all 0.2s;">Ver Ticket</a>
                                </div>
                            </div>

                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>

    </div>

</asp:Content>