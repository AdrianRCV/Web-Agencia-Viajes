<%@ Page Title="Gestión de Usuarios" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="GestionarUsuarios.aspx.cs" Inherits="WebRevuelo.Admin.GestionarUsuarios" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container" style="padding-top: 130px; padding-bottom: 80px;">
        <div class="d-flex justify-content-between align-items-center mb-4">
            <h2 class="fw-bold" style="color: #31124b;">Administración de Usuarios</h2>
            <div class="text-muted">Total de usuarios registrados</div>
        </div>

        <div class="card shadow-sm border-0" style="border-radius: 15px; overflow: hidden;">
            <asp:GridView ID="gvUsuarios" runat="server" AutoGenerateColumns="False" 
                CssClass="table table-hover mb-0" GridLines="None" 
                DataKeyNames="Email" OnRowDeleting="gvUsuarios_RowDeleting">
                
                <HeaderStyle BackColor="#180333" ForeColor="White" CssClass="py-3" />
                
                <Columns>
                    <asp:BoundField DataField="IdUsuario" HeaderText="ID" ItemStyle-CssClass="fw-bold text-muted" />
                    
                    <asp:TemplateField HeaderText="Nombre Completo">
                        <ItemTemplate>
                            <span class="text-secondary"><%# Eval("Nombre") %> <%# Eval("Apellidos") %></span>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:BoundField DataField="Email" HeaderText="Email" ItemStyle-CssClass="text-secondary" />
                    
                    <asp:TemplateField HeaderText="Rol">
    <ItemTemplate>
        <span class='<%# (Eval("Rol") != DBNull.Value && Convert.ToInt32(Eval("Rol")) == 1) ? "badge badge-primary" : (Eval("Rol") != DBNull.Value && Convert.ToInt32(Eval("Rol")) == 2) ? "badge badge-info text-white" : "badge badge-light text-dark border" %>' 
              style='<%# (Eval("Rol") != DBNull.Value && Convert.ToInt32(Eval("Rol")) == 1) ? "background-color: #180333; color: white;" : (Eval("Rol") != DBNull.Value && Convert.ToInt32(Eval("Rol")) == 2) ? "background-color: #fa9e1b; color: #180333;" : "" %>'>
            <%# (Eval("Rol") != DBNull.Value && Convert.ToInt32(Eval("Rol")) == 1) ? "ADMINISTRADOR" : (Eval("Rol") != DBNull.Value && Convert.ToInt32(Eval("Rol")) == 2) ? "AGENCIA" : "CLIENTE" %>
        </span>
    </ItemTemplate>
</asp:TemplateField>

                    <asp:TemplateField HeaderText="Acciones">
                        <ItemTemplate>
                            <a href='<%# "EditarUsuario.aspx?email=" + Eval("Email") %>' class="btn btn-outline-primary btn-sm me-2" style="border-radius: 8px;">
                                <i class="fa fa-pencil"></i>
                            </a>
                            <asp:LinkButton ID="btnDelete" runat="server" CommandName="Delete" 
                                OnClientClick="return confirm('¿Estás seguro de que quieres eliminar a este usuario? Esta acción no se puede deshacer.');" 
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