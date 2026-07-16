<%@ Page Title="Editar Rol de Usuario" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="EditarUsuario.aspx.cs" Inherits="WebRevuelo.Admin.EditarUsuario" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container" style="padding-top: 130px; padding-bottom: 80px;">
        <div class="row justify-content-center">
            <div class="col-md-6">
                <div class="card shadow-sm border-0" style="border-radius: 15px;">
                    <div class="card-body p-5">
                        <h2 class="font-weight-bold mb-4" style="color: #180333;">Modificar Permisos</h2>
                        
                        <asp:Panel ID="pnlMensaje" runat="server" Visible="false" CssClass="alert mb-4">
                            <asp:Literal ID="litMensaje" runat="server"></asp:Literal>
                        </asp:Panel>

                        <div class="form-group mb-3">
                            <label class="small font-weight-bold text-uppercase">Usuario</label>
                            <asp:TextBox ID="txtNombreCompleto" runat="server" CssClass="form-control" ReadOnly="true" style="background-color: #f8f9fa; border: none; font-weight: 600;"></asp:TextBox>
                        </div>

                        <div class="form-group mb-3">
                            <label class="small font-weight-bold text-uppercase">Correo Electrónico</label>
                            <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" ReadOnly="true" style="background-color: #f8f9fa; border: none;"></asp:TextBox>
                        </div>

                        <div class="form-group mb-4">
                            <label class="small font-weight-bold text-uppercase">Asignar Rol</label>
                            <asp:DropDownList ID="ddlRol" runat="server" CssClass="form-control" style="border-radius: 10px;">
                                <asp:ListItem Value="0">Cliente (Acceso estándar)</asp:ListItem>
                                <asp:ListItem Value="1">Administrador (Control total)</asp:ListItem>
                                <asp:ListItem Value="2">Agencia (Publicación de viajes)</asp:ListItem>
                            </asp:DropDownList>
                        </div>

                        <div class="d-flex align-items-center">
                            <asp:Button ID="btnGuardar" runat="server" Text="ACTUALIZAR ROL" OnClick="btnGuardar_Click" CssClass="btn btn-warning font-weight-bold px-4" style="background: #fa9e1b; color: #180333; border-radius: 25px; border: none;" />
                            <a href="GestionarUsuarios.aspx" class="btn btn-link text-muted ml-3">Volver a la lista</a>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>