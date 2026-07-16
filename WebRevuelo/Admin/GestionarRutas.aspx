<%@ Page Title="Gestionar Rutas" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="GestionarRutas.aspx.cs" Inherits="WebRevuelo.Admin.GestionarRutas" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div style="background: #31124b; padding: 60px 0; margin-bottom: 40px;">
        <div class="container">
            <h1 class="fw-bold text-white mb-2" style="font-size: 36px; letter-spacing: -0.5px;">Gestión de Rutas</h1>
            <p class="text-white-50 mb-0 fs-5">Panel de administración para la creación y configuración de trayectos.</p>
        </div>
    </div>

    <div class="container" style="padding-bottom: 80px;">
        <div class="card shadow-sm p-4" style="border-radius: 16px; border: 1px solid #e2e8f0;">
            <h5 class="fw-bold mb-4" style="color: #31124b;">Añadir Nueva Ruta</h5>
            <div class="row">
                <div class="col-md-6 mb-3">
                    <label class="form-label fw-bold text-muted small text-uppercase">Origen</label>
                    <asp:TextBox ID="txtOrigen" runat="server" CssClass="form-control" placeholder="Ej. Madrid"></asp:TextBox>
                </div>
                <div class="col-md-6 mb-3">
                    <label class="form-label fw-bold text-muted small text-uppercase">Destino</label>
                    <asp:TextBox ID="txtDestino" runat="server" CssClass="form-control" placeholder="Ej. París"></asp:TextBox>
                </div>
                <div class="col-md-12 mb-3">
                    <label class="form-label fw-bold text-muted small text-uppercase">Imagen del Destino (.jpg)</label>
                    <asp:FileUpload ID="fuImagen" runat="server" CssClass="form-control" />
                </div>
                <div class="col-12 mt-3">
                    <asp:Button ID="btnGuardarRuta" runat="server" Text="Crear Ruta" CssClass="btn btn-warning text-white fw-bold px-4" style="border-radius: 20px; background: #fa9e1b; border: none;" OnClick="btnGuardarRuta_Click" />
                    <asp:Label ID="lblMensaje" runat="server" CssClass="ms-3 fw-bold"></asp:Label>
                </div>
            </div>
        </div>

        <div class="card shadow-sm p-4 mt-4" style="border-radius: 16px; border: 1px solid #e2e8f0;">
            <h5 class="fw-bold mb-4" style="color: #31124b;">Rutas Existentes</h5>
            <div class="table-responsive">
                <asp:GridView ID="gvRutas" runat="server" AutoGenerateColumns="False" CssClass="table table-hover align-middle mb-0" GridLines="None" BorderStyle="None">
                    <Columns>
                        <asp:BoundField DataField="IdRuta" HeaderText="ID" ItemStyle-CssClass="fw-bold text-muted" HeaderStyle-CssClass="text-secondary text-uppercase small font-weight-bold" />
                        <asp:BoundField DataField="Origen" HeaderText="Origen" HeaderStyle-CssClass="text-secondary text-uppercase small font-weight-bold" />
                        <asp:BoundField DataField="Destino" HeaderText="Destino" HeaderStyle-CssClass="text-secondary text-uppercase small font-weight-bold" />
                    </Columns>
                    <EmptyDataTemplate>
                        <div class="text-center py-3 text-muted">No hay rutas registradas actualmente.</div>
                    </EmptyDataTemplate>
                </asp:GridView>
            </div>
        </div>
    </div>
</asp:Content>