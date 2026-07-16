<%@ Page Title="Asistente de Ayuda" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AsistenteAyuda.aspx.cs" Inherits="WebRevuelo.AsistenteAyuda" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container" style="margin-top: 130px; margin-bottom: 50px;">
        <div class="row">
            <div class="col text-center">
                <h2 class="section_title" style="color: #180333; font-weight: 700;">¿En qué podemos ayudarte?</h2>
                <p class="sub_title">Encuentra respuestas rápidas a tus dudas sobre vuelos, reservas y servicios.</p>
            </div>
        </div>

        <div class="row justify-content-center" style="margin-top: 30px; margin-bottom: 40px;">
            <div class="col-md-8">
                <div class="input-group">
                    <asp:TextBox ID="txtBuscar" runat="server" CssClass="form-control" Placeholder="Escribe palabras clave (ej. maletas, cancelación, hotel)..." Style="height: 50px; font-size: 16px; border-radius: 5px 0 0 5px;"></asp:TextBox>
                    <div class="input-group-append">
                        <asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="btn" OnClick="btnBuscar_Click" Style="background: #fa9e1b; color: white; font-weight: 600; width: 120px; border-radius: 0 5px 5px 0;" />
                    </div>
                </div>
                <div class="text-right" style="margin-top: 5px;">
                    <asp:LinkButton ID="lnkLimpiar" runat="server" OnClick="lnkLimpiar_Click" ForeColor="#fa9e1b" Font-Size="Small">Ver todas las preguntas</asp:LinkButton>
                </div>
            </div>
        </div>

        <div class="row justify-content-center">
            <div class="col-md-10">
                <asp:Repeater ID="rptPreguntas" runat="server">
                    <ItemTemplate>
                        <div class="card" style="margin-bottom: 15px; border: 1px solid #e4e4e4; border-radius: 8px; box-shadow: 0 2px 5px rgba(0,0,0,0.05);">
                            <div class="card-header" style="background-color: #f8f9fa; border-bottom: 1px solid #e4e4e4; padding: 15px 20px;">
                                <h5 style="margin: 0; color: #180333; font-weight: 600;">
                                    <i class="fa fa-question-circle" style="color: #fa9e1b; margin-right: 10px;"></i>
                                    <%# Eval("Pregunta") %>
                                </h5>
                            </div>
                            <div class="card-body" style="padding: 15px 20px; background-color: #ffffff;">
                                <p class="card-text" style="color: #555555; line-height: 1.6; margin: 0;">
                                    <strong>Respuesta:</strong> <%# Eval("Respuesta") %>
                                </p>
                            </div>
                        </div>
                    </ItemTemplate>
                    <FooterTemplate>
                        <asp:Panel ID="pnlSinResultados" runat="server" Visible='<%# rptPreguntas.Items.Count == 0 %>' CssClass="text-center" Style="padding: 30px;">
                            <i class="fa fa-info-circle fa-2x" style="color: #ccc;"></i>
                            <p style="margin-top: 10px; color: #777;">No se encontraron preguntas que coincidan con tu búsqueda.</p>
                        </asp:Panel>
                    </FooterTemplate>
                </asp:Repeater>
            </div>
        </div>
    </div>
</asp:Content>