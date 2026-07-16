<%@ Page Title="Carrito" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Carrito.aspx.cs" Inherits="WebRevuelo.Carrito" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container" style="padding-top: 130px; padding-bottom: 80px;">
        <div class="row">
            <div class="col-lg-8">
                <h2 class="fw-bold mb-4" style="color: #31124b;">Mi Carrito de Viajes</h2>
                
                <asp:Repeater ID="rptCarrito" runat="server">
                    <ItemTemplate>
                        <div class="card mb-3 border-0 shadow-sm" style="border-radius: 15px;">
                            <div class="card-body d-flex align-items-center">
                                <div class="p-3 bg-light rounded-circle me-4">
                                    <i class="fa fa-plane text-primary fs-4"></i>
                                </div>
                                <div class="flex-grow-1">
                                    <h5 class="fw-bold mb-1"><%# Eval("Origen") %> <i class="fa fa-long-arrow-right mx-2 text-warning"></i> <%# Eval("Destino") %></h5>
                                    <p class="text-muted small mb-0">
                                        Fecha: <%# Eval("FechaViaje", "{0:dd/MM/yyyy HH:mm}") %> | Transporte: <%# Eval("TipoTransporte") %>
                                    </p>
                                </div>
                                <div class="text-end">
                                    <span class="d-block fw-bold fs-5"><%# Eval("PrecioBase", "{0:N2}") %>€</span>
                                    <asp:LinkButton ID="btnEliminar" runat="server" CommandArgument='<%# Eval("IdBillete") %>' OnClick="btnEliminar_Click" CssClass="text-danger small text-decoration-none">Eliminar</asp:LinkButton>
                                </div>
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>

                <asp:Panel ID="pnlVacio" runat="server" Visible="false" CssClass="text-center py-5">
                    <h4 class="text-muted mt-3">Tu carrito está vacío</h4>
                    <a href="Default.aspx" class="btn btn-warning text-white mt-2">Buscar un viaje ahora</a>
                </asp:Panel>
            </div>

            <div class="col-lg-4">
                <div class="card border-0 shadow p-4" style="border-radius: 20px; background: #180333; color: white;">
                    <h4 class="fw-bold mb-4">Resumen</h4>
                    <div class="d-flex justify-content-between mb-2">
                        <span>Billetes seleccionados:</span>
                        <asp:Label ID="lblCantidad" runat="server" Text="0"></asp:Label>
                    </div>
                    <hr />
                    <div class="d-flex justify-content-between mb-4">
                        <span class="fs-4">Total:</span>
                        <asp:Label ID="lblTotal" runat="server" CssClass="fs-4 fw-bold text-warning" Text="0.00€"></asp:Label>
                    </div>
                    <asp:Button ID="btnConfirmarPago" runat="server" Text="CONFIRMAR Y PAGAR" CssClass="btn btn-warning btn-block w-100" OnClick="btnConfirmarPago_Click" />
                    <a href="Default.aspx" class="btn btn-link btn-sm w-100 mt-3 text-white-50 text-decoration-none text-center">Seguir buscando</a>
                </div>
            </div>
        </div>
    </div>
</asp:Content>