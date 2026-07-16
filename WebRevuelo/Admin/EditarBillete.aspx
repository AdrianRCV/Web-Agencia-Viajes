<%@ Page Title="Editar Billete" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="EditarBillete.aspx.cs" Inherits="WebRevuelo.Admin.EditarBillete" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container mt-5">
        <div class="card shadow-sm border-0" style="border-radius: 15px;">
            <div class="card-body p-5">
                <h2 class="font-weight-bold mb-4" style="color: #180333;">Editar Billete #<asp:Literal ID="litIdBillete" runat="server"></asp:Literal></h2>
                
                <asp:Panel ID="pnlMensaje" runat="server" Visible="false" CssClass="alert alert-info mb-4">
                    <asp:Literal ID="litMensaje" runat="server"></asp:Literal>
                </asp:Panel>

                <div class="row">
                    <div class="col-md-6 mb-3">
                        <label class="small font-weight-bold text-uppercase">Ruta</label>
                        <asp:DropDownList ID="ddlRuta" runat="server" CssClass="form-control"></asp:DropDownList>
                    </div>
                    <div class="col-md-6 mb-3">
                        <label class="small font-weight-bold text-uppercase">Transporte</label>
                        <asp:DropDownList ID="ddlTransporte" runat="server" CssClass="form-control"></asp:DropDownList>
                    </div>
                </div>

                <div class="row">
                    <div class="col-md-6 mb-3">
                        <label class="small font-weight-bold text-uppercase">Precio Base (€)</label>
                        <asp:TextBox ID="txtPrecio" runat="server" CssClass="form-control" TextMode="Number" step="0.01"></asp:TextBox>
                    </div>
                    <div class="col-md-6 mb-3">
                        <label class="small font-weight-bold text-uppercase">Fecha del Viaje</label>
                        <asp:TextBox ID="txtFecha" runat="server" CssClass="form-control" TextMode="DateTimeLocal"></asp:TextBox>
                    </div>
                </div>

                <div class="mt-4">
                    <asp:Button ID="btnGuardar" runat="server" Text="ACTUALIZAR BILLETE" OnClick="btnGuardar_Click" CssClass="btn btn-primary px-5" style="background: #180333; border: none; border-radius: 25px;" />
                    <a href="GestionarBillete.aspx" class="btn btn-link text-muted">Cancelar</a>
                </div>
            </div>
        </div>
    </div>
</asp:Content>