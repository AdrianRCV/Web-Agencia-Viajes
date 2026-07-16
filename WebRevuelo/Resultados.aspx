<%@ Page Title="Resultados" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Resultados.aspx.cs" Inherits="WebRevuelo.Resultados" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    
    <div style="background: #31124b; padding: 60px 0; margin-bottom: 40px;">
        <div class="container">
            <h1 class="fw-bold text-white mb-2" style="font-size: 36px; letter-spacing: -0.5px;">Vuelos y Viajes Encontrados</h1>
            <p class="text-white-50 mb-0 fs-5">
                Resultados disponibles para tu trayecto de 
                <strong class="text-white"><%= Request.QueryString["ori"] ?? "Origen" %></strong> a 
                <strong class="text-white"><%= Request.QueryString["des"] ?? "Destino" %></strong>
            </p>
            <asp:Label ID="lblMensaje" runat="server" CssClass="text-white-50 small d-block mt-2"></asp:Label>
        </div>
    </div>

    <div class="container" style="padding-bottom: 80px;">
        <div class="row">
            
            <div class="col-lg-9">
                <asp:Repeater ID="rptResultados" runat="server">
                    <ItemTemplate>
                        <div class="card mb-4 shadow-sm" style="border-radius: 16px; border: 1px solid #e2e8f0; overflow: hidden;">
                            <div class="row g-0 align-items-center">
                                
                                <div class="col-md-2 text-center p-4 bg-light d-flex flex-column align-items-center justify-content-center" style="border-right: 1px dashed #cbd5e1; min-height: 140px;">
                                    <img src='<%# Eval("TipoTransporte").ToString() == "Avion" ? "Assets/images/departure.png" : "Assets/images/bus.png" %>' 
                                         style="width: 36px; opacity: 0.6; margin-bottom: 6px;" alt="Transporte" />
                                    <span class="fw-bold text-uppercase tracking-wider px-2 py-1 bg-white border border-secondary-subtle rounded text-muted" style="font-size: 10px; letter-spacing: 1px;">
                                        <%# Eval("TipoTransporte") %>
                                    </span>
                                </div>

                                <div class="col-md-7 p-4">
                                    <div class="d-flex align-items-center justify-content-between position-relative px-3">
                                        
                                        <div class="text-start">
                                            <h4 class="fw-bold mb-1" style="color: #31124b;"><%# Eval("Origen") %></h4>
                                            <span class="text-muted small"><%# Eval("FechaViaje", "{0:dd MMM yyyy}") %></span>
                                        </div>

                                        <div class="flex-grow-1 mx-4 d-flex align-items-center position-relative justify-content-center" style="height: 2px; background: #fa9e1b;">
                                            <div style="width: 8px; height: 8px; background: #fa9e1b; border-radius: 50%; position: absolute; left: 0;"></div>
                                            <span class="bg-white px-2 py-1 text-muted" style="font-size: 11px; font-weight: 600; border: 1px solid #e2e8f0; border-radius: 12px; z-index: 2; margin-top: -1px;">Directo</span>
                                            <div style="width: 8px; height: 8px; background: #fa9e1b; border-radius: 50%; position: absolute; right: 0;"></div>
                                        </div>

                                        <div class="text-end">
                                            <h4 class="fw-bold mb-1" style="color: #31124b;"><%# Eval("Destino") %></h4>
                                            <span class="text-muted small">Llegada estimada</span>
                                        </div>

                                    </div>
                                </div>

                                <div class="col-md-3 p-4 text-center" style="border-left: 1px solid #edf2f7; background: #f8fafc;">
                                    <span class="text-muted small d-block mb-1">Precio por persona</span>
                                    <h3 class="fw-bold mb-3" style="color: #003580;"><%# Eval("PrecioBase", "{0:N2}") %> €</h3>
                                    <a href='Detalle.aspx?id=<%# Eval("IdBillete") %>' class="btn btn-warning w-100 text-white fw-bold" style="border-radius: 24px; background: #fa9e1b; padding: 8px 16px; font-size: 14px; border: none;">
                                        VER DETALLE
                                    </a>
                                </div>

                            </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>

            <div class="col-lg-3">
                <div class="card p-4 shadow-sm" style="border-radius: 16px; background: #f8fafc; border: 1px solid #e2e8f0;">
                    <h5 class="fw-bold mb-3" style="color: #31124b; font-size: 18px;">Filtrar por</h5>
                    <hr class="mt-0 mb-4" style="color: #cbd5e1;" />
                    
                    <div class="mb-4">
                        <label class="fw-bold text-muted small text-uppercase d-block mb-2" style="letter-spacing: 0.5px;">Tipo de transporte</label>
                        <div class="form-check mb-2">
                            <input class="form-check-input" type="checkbox" id="chkAvion" checked="checked" />
                            <label class="form-check-label small text-dark" for="chkAvion">Avión</label>
                        </div>
                        <div class="form-check mb-2">
                            <input class="form-check-input" type="checkbox" id="chkTren" checked="checked" />
                            <label class="form-check-label small text-dark" for="chkTren">Tren</label>
                        </div>
                        <div class="form-check">
                            <input class="form-check-input" type="checkbox" id="chkBus" checked="checked" />
                            <label class="form-check-label small text-dark" for="chkBus">Autobús</label>
                        </div>
                    </div>

                    <div class="mb-4">
                        <label class="fw-bold text-muted small text-uppercase d-block mb-2" style="letter-spacing: 0.5px;">Rango de precio</label>
                        <input type="range" class="form-range" min="0" max="500" step="10" id="rangoPrecio" />
                        <div class="d-flex justify-content-between text-muted small mt-1">
                            <span>0€</span>
                            <span>500€</span>
                        </div>
                    </div>

                    <div>
                        <button type="button" class="btn btn-outline-primary w-100 btn-sm fw-bold" style="border-radius: 20px;">
                            Aplicar Filtros
                        </button>
                    </div>
                </div>
            </div>

        </div>
    </div>

</asp:Content>