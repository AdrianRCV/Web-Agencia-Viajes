<%@ Page Title="Nuevo Billete" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="NuevoBillete.aspx.cs" Inherits="WebRevuelo.Admin.NuevoBillete" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container" style="padding-top: 130px; max-width: 600px;">
        <div class="card shadow p-4" style="border-radius: 15px;">
            <h3 class="fw-bold mb-4">Crear Nuevo Viaje</h3>

            <div class="mb-3">
                <label class="form-label">Ruta (Origen - Destino)</label>
                <asp:DropDownList ID="ddlRuta" runat="server" CssClass="form-select"></asp:DropDownList>
            </div>

            <div class="mb-3">
                <label class="form-label">Transporte</label>
                <asp:DropDownList ID="ddlTransporte" runat="server" CssClass="form-select"></asp:DropDownList>
            </div>

            <div class="mb-3">
                <label class="form-label">Agencia</label>
                <asp:DropDownList ID="ddlAgencia" runat="server" CssClass="form-select"></asp:DropDownList>
            </div>

            <div class="row">
                <div class="col-md-6 mb-3">
                    <label class="form-label">Precio Base (€)</label>
                    <asp:TextBox ID="txtPrecio" runat="server" CssClass="form-control" placeholder="00.00"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvPrecio" runat="server" ControlToValidate="txtPrecio" 
                        ErrorMessage="El precio es obligatorio" CssClass="text-danger small" Display="Dynamic" />
                    <asp:RegularExpressionValidator ID="revPrecio" runat="server" ControlToValidate="txtPrecio" ValidationExpression="^\d+([.,]\d{1,2})?$" 
                        ErrorMessage="Introduce un precio válido" CssClass="text-danger small" Display="Dynamic" />
                </div>
                <div class="col-md-6 mb-3">
                    <label class="form-label">Fecha y Hora</label>
                    <asp:TextBox ID="txtFecha" runat="server" CssClass="form-control" TextMode="DateTimeLocal"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvFecha" runat="server" ControlToValidate="txtFecha" 
                        ErrorMessage="La fecha es obligatoria" CssClass="text-danger small" Display="Dynamic" />
                </div>
            </div>

            <div class="mt-4 d-flex justify-content-between">
                <a href="GestionarBillete.aspx" class="btn btn-outline-secondary">Cancelar</a>
                <asp:Button ID="btnGuardar" runat="server" Text="Guardar Viaje" CssClass="btn btn-success px-4" OnClick="btnGuardar_Click" />
            </div>
            
            <asp:Label ID="lblError" runat="server" CssClass="text-danger mt-3 d-block"></asp:Label>
        </div>
    </div>
</asp:Content>