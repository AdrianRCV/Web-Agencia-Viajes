<%@ Page Title="Inicio" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="WebRevuelo._Default" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    
    <div style="background: #31124b; padding: 100px 0 120px 0; position: relative;">
        <div class="container">
            <div class="row">
                <div class="col-lg-8">
                    <h1 style="font-size: 52px; font-weight: 800; color: #FFFFFF; margin-bottom: 15px; letter-spacing: -1px;">
                        ¿A dónde quieres viajar hoy?
                    </h1>
                    <p style="font-size: 22px; color: rgba(255,255,255,0.7); margin-bottom: 0;">
                        Busca ofertas exclusivas en billetes de tren, autobús y avión.
                    </p>
                </div>
            </div>
        </div>
    </div>

    <div style="margin-top: -60px; position: relative; z-index: 10;">
        <div class="container">
            <div style="background: #fa9e1b; padding: 6px; border-radius: 12px; box-shadow: 0 15px 35px rgba(0,0,0,0.2);">
                <div class="d-flex flex-lg-row flex-column align-items-stretch justify-content-between" style="background: #fa9e1b; border-radius: 8px; padding: 10px;">
                    
                    <div style="flex: 2; background: white; margin: 3px; border-radius: 6px; padding: 12px 18px;">
                        <div style="font-size: 11px; font-weight: 800; color: #888; text-transform: uppercase; margin-bottom: 2px;">Origen</div>
                        <asp:TextBox ID="txtOrigen" runat="server" CssClass="form-control" placeholder="Ciudad de salida" style="border: none; padding: 0; font-size: 16px; font-weight: 600; box-shadow: none; height: auto;"></asp:TextBox>
                    </div>

                    <div style="flex: 2; background: white; margin: 3px; border-radius: 6px; padding: 12px 18px;">
                        <div style="font-size: 11px; font-weight: 800; color: #888; text-transform: uppercase; margin-bottom: 2px;">Destino</div>
                        <asp:TextBox ID="txtDestino" runat="server" CssClass="form-control" placeholder="Ciudad de llegada" style="border: none; padding: 0; font-size: 16px; font-weight: 600; box-shadow: none; height: auto;"></asp:TextBox>
                    </div>

                    <div style="flex: 1.5; background: white; margin: 3px; border-radius: 6px; padding: 12px 18px;">
                        <div style="font-size: 11px; font-weight: 800; color: #888; text-transform: uppercase; margin-bottom: 2px;">Fecha</div>
                        <asp:TextBox ID="txtFecha" runat="server" TextMode="Date" style="border: none; padding: 0; font-size: 16px; font-weight: 600; width: 100%; outline: none;"></asp:TextBox>
                    </div>

                    <div style="flex: 1.5; background: white; margin: 3px; border-radius: 6px; padding: 12px 18px;">
                        <div style="font-size: 11px; font-weight: 800; color: #888; text-transform: uppercase; margin-bottom: 2px;">Transporte</div>
                        <asp:DropDownList ID="ddlTransporte" runat="server" style="border: none; padding: 0; font-size: 16px; font-weight: 600; width: 100%; outline: none; cursor: pointer;">
                            <asp:ListItem Value="todos">Todos</asp:ListItem>
                            <asp:ListItem Value="Avion">Vuelo</asp:ListItem>
                            <asp:ListItem Value="Tren">Tren</asp:ListItem>
                            <asp:ListItem Value="Bus">Autobús</asp:ListItem>
                        </asp:DropDownList>
                    </div>

                    <div style="flex: 1; background: #003580; margin: 3px; border-radius: 6px; display: flex;">
                        <asp:Button ID="btnBuscar" runat="server" Text="BUSCAR" OnClick="btnBuscar_Click" 
                            style="width: 100%; border: none; background: transparent; color: white; font-weight: 800; font-size: 17px; cursor: pointer; transition: 0.2s;" />
                    </div>

                </div>
            </div>
        </div>
    </div>

    <div class="container" id="ofertas" style="margin-top: 100px; margin-bottom: 100px;">
        <div class="row">
            <div class="col">
                <h2 style="color: #2d2c2c; font-size: 32px; font-weight: 800; text-transform: none; margin-bottom: 40px;">Billetes destacados</h2>
                <div class="row">
                    <asp:Repeater ID="rptDestacados" runat="server">
                        <ItemTemplate>
                            <div class="col-lg-4 col-md-6 mb-4">
                                <div class="card h-100 shadow-sm" style="border-radius: 15px; overflow: hidden; border: 1px solid #e2e8f0;">
                                    <div class="text-center p-4" style='<%# "background-image: url(" + ObtenerImagenDestino(Eval("Destino").ToString()) + "); background-size: cover; background-position: center; height: 160px; position: relative;" %>'>
                                        <img src='<%# Eval("TipoTransporte").ToString() == "Avion" ? "Assets/images/departure.png" : "Assets/images/bus.png" %>' 
                                             style="width: 40px; opacity: 0.8; background: rgba(255,255,255,0.9); padding: 6px; border-radius: 50%; position: absolute; bottom: 12px; right: 12px;" />
                                    </div>
                                    <div class="card-body">
                                        <div class="d-flex justify-content-between mb-2">
                                            <span class="badge bg-warning text-dark text-uppercase">Directo</span>
                                            <small class="text-muted"><%# Eval("FechaViaje", "{0:dd/MM}") %></small>
                                        </div>
                                        <h5 class="card-title fw-bold" style="color: #31124b;">
                                            <%# Eval("Origen") %> - <%# Eval("Destino") %>
                                        </h5>
                                        <p class="card-text text-muted small">
                                            <%# Eval("TipoTransporte") %> económico - Oferta exclusiva
                                        </p>
                                        <div class="d-flex justify-content-between align-items-center mt-4">
                                            <div>
                                                <span class="text-muted small d-block">Desde</span>
                                                <span class="fw-bold h4 mb-0"><%# Eval("PrecioBase", "{0:N2}") %>€</span>
                                            </div>
                                            <a href='Detalle.aspx?id=<%# Eval("IdBillete") %>' class="btn btn-primary btn-sm px-3" style="border-radius: 10px;">Ver detalles</a>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
            </div>
        </div>
    </div>

</asp:Content>