<%@ Page Title="Gestión de Billetes" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="GestionarBillete.aspx.cs" Inherits="WebRevuelo.Admin.GestionarBilletes" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container" style="padding-top: 130px; padding-bottom: 80px;">
        <div class="d-flex justify-content-between align-items-center mb-4">
            <h2 class="fw-bold" style="color: #31124b;">Administración de Billetes</h2>
            <asp:LinkButton ID="btnNuevo" runat="server" CssClass="btn btn-success px-4" PostBackUrl="~/Admin/NuevoBillete.aspx" style="border-radius: 25px; font-weight: 600;">
                <i class="fa fa-plus"></i> Añadir Nuevo Viaje
            </asp:LinkButton>
        </div>

        <div class="card shadow-sm border-0" style="border-radius: 15px; overflow: hidden;">
            <asp:GridView ID="gvBilletes" runat="server" AutoGenerateColumns="False" 
                CssClass="table table-hover mb-0" GridLines="None" 
                DataKeyNames="IdBillete" OnRowDeleting="gvBilletes_RowDeleting">
                
                <HeaderStyle BackColor="#180333" ForeColor="White" CssClass="py-3" />
                
                <Columns>
                    <asp:BoundField DataField="IdBillete" HeaderText="ID" ItemStyle-CssClass="fw-bold text-muted" />
                    
                    <asp:TemplateField HeaderText="Ruta">
                        <ItemTemplate>
                            <span class="text-secondary"><%# Eval("Origen") %></span> 
                            <i class="fa fa-arrow-right mx-2" style="color: #fa9e1b; font-size: 0.8rem;"></i> 
                            <span class="text-secondary"><%# Eval("Destino") %></span>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:BoundField DataField="TipoTransporte" HeaderText="Transporte" ItemStyle-CssClass="text-secondary" />
                    
                    <asp:BoundField DataField="PrecioBase" HeaderText="Precio" DataFormatString="{0:N2}€" ItemStyle-CssClass="fw-bold text-secondary" />
                    
                    <asp:BoundField DataField="FechaViaje" HeaderText="Fecha" DataFormatString="{0:dd/MM/yyyy HH:mm}" ItemStyle-CssClass="text-secondary" />

                    <asp:TemplateField HeaderText="Acciones">
                        <ItemTemplate>
                            <a href='<%# "EditarBillete.aspx?id=" + Eval("IdBillete") %>' class="btn btn-outline-primary btn-sm me-2" style="border-radius: 8px;">
                                <i class="fa fa-pencil"></i>
                            </a>
                            <asp:LinkButton ID="btnDelete" runat="server" CommandName="Delete" 
                                OnClientClick="return confirm('¿Estás seguro de que quieres eliminar este viaje?');" 
                                CssClass="btn btn-outline-danger btn-sm" style="border-radius: 8px;">
                                <i class="fa fa-trash"></i>
                            </asp:LinkButton>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>

        <asp:Label ID="lblMensaje" runat="server" CssClass="d-block mt-3 small"></asp:Label>
    </div>
</asp:Content>