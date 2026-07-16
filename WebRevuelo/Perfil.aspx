<%@ Page Title="Mi Perfil" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Perfil.aspx.cs" Inherits="WebRevuelo.Perfil" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container mt-5 mb-5">
        <div class="row justify-content-center">
            <div class="col-md-6">
                <div class="card shadow-sm border-0" style="border-radius: 15px;">
                    <div class="card-body p-5">
                        <div class="text-center mb-4">
                            <div style="width: 80px; height: 80px; background: #fa9e1b; border-radius: 50%; display: flex; align-items:center; justify-content:center; margin: 0 auto 15px; color: #180333; font-size: 30px; font-weight: bold;">
                                <asp:Literal ID="litInicialGrande" runat="server"></asp:Literal>
                            </div>
                            <h2 class="font-weight-bold" style="color: #180333;">Mi Perfil</h2>
                            <p class="text-muted">Gestiona tu información personal</p>
                        </div>

                        <asp:Panel ID="pnlMensaje" runat="server" Visible="false" CssClass="alert alert-success">
                            <asp:Literal ID="litMensaje" runat="server"></asp:Literal>
                        </asp:Panel>

                        <div class="form-group mb-3">
                            <label class="small font-weight-bold text-uppercase">Email (No editable)</label>
                            <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" ReadOnly="true" style="background-color: #f8f9fa;"></asp:TextBox>
                        </div>

                        <div class="form-group mb-3">
                            <label class="small font-weight-bold text-uppercase">Nombre</label>
                            <asp:TextBox ID="txtNombre" runat="server" CssClass="form-control"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvNombre" runat="server" ControlToValidate="txtNombre" ErrorMessage="El nombre es obligatorio" Display="Dynamic" CssClass="text-danger small"></asp:RequiredFieldValidator>
                        </div>

                        <div class="form-group mb-3">
                            <label class="small font-weight-bold text-uppercase">Apellidos</label>
                            <asp:TextBox ID="txtApellidos" runat="server" CssClass="form-control"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvApellidos" runat="server" ControlToValidate="txtApellidos" ErrorMessage="Los apellidos son obligatorios" Display="Dynamic" CssClass="text-danger small"></asp:RequiredFieldValidator>
                        </div>

                        <div class="form-group mb-4">
                            <label class="small font-weight-bold text-uppercase">Nueva Contraseña</label>
                            <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="Password" placeholder="Dejar en blanco para no cambiar"></asp:TextBox>
                        </div>

                        <asp:Button ID="btnGuardar" runat="server" Text="GUARDAR CAMBIOS" OnClick="btnGuardar_Click" CssClass="btn btn-warning btn-block font-weight-bold" style="background: #fa9e1b; color: #180333; border-radius: 25px; padding: 12px;" />
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>