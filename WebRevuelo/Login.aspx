<%@ Page Title="Login" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="WebRevuelo.Login" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container" style="padding-top: 120px; padding-bottom: 100px;">
        <div class="row justify-content-center">
            <div class="col-lg-4 col-md-6">
                <div class="card shadow-lg border-0" style="border-radius: 15px;">
                    <div class="card-body p-5">
                        <div class="text-center mb-4">
                            <h2 style="font-weight: 700; color: #31124b; text-transform: uppercase;">Inicio de Sesión</h2>
                            <div style="width: 50px; height: 3px; background: #fa9e1b; margin: 10px auto;"></div>
                        </div>

                        <div class="form-group mb-3">
                            <asp:Label runat="server" AssociatedControlID="txtEmail" CssClass="form-label" style="font-weight: 600; color: #555;">Email</asp:Label>
                            <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" placeholder="ejemplo@correo.com" style="height: 45px; border-radius: 8px;" />
                            <asp:RequiredFieldValidator ID="rfv1" runat="server" ControlToValidate="txtEmail" ErrorMessage="Campo obligatorio" CssClass="text-danger small" Display="Dynamic" />
                            <asp:RegularExpressionValidator ID="rev1" runat="server" ControlToValidate="txtEmail" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" ErrorMessage="Formato de email inválido" CssClass="text-danger small" Display="Dynamic" />
                        </div>

                        <div class="form-group mb-4">
                            <asp:Label runat="server" AssociatedControlID="txtPassword" CssClass="form-label" style="font-weight: 600; color: #555;">Contraseña</asp:Label>
                            <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" CssClass="form-control" placeholder="********" style="height: 45px; border-radius: 8px;" />
                            <asp:RequiredFieldValidator ID="rfv2" runat="server" ControlToValidate="txtPassword" ErrorMessage="Campo obligatorio" CssClass="text-danger small" Display="Dynamic" />
                        </div>

                        <asp:ValidationSummary ID="vsLogin" runat="server" HeaderText="Corrige los siguientes errores:" DisplayMode="BulletList" />

                        <div class="d-grid gap-2">
                            <asp:Button ID="btnLogin" runat="server" Text="INGRESAR" OnClick="btnLogin_Click" CssClass="btn btn-lg text-white" style="background: #fa9e1b; border-radius: 25px; font-weight: 700; letter-spacing: 1px; transition: 0.3s;" />
                        </div>

                        <div class="text-center mt-3">
    <p class="text-muted small mb-3">O bien</p>
    <asp:LinkButton ID="btnGoogleLogin" runat="server" CssClass="btn btn-outline-secondary w-100 d-flex align-items-center justify-content-center py-2" OnClick="btnGoogle_Click" style="border-radius: 6px; text-decoration: none; transition: all 0.3s shadow-sm;">
        <img src="https://fonts.gstatic.com/s/i/productlogos/googleg/v6/24px.svg" alt="Google" style="width: 20px; margin-right: 12px;" />
        <span style="font-weight: 500; color: #5f6368; font-family: 'Roboto', sans-serif;">Continuar con Google</span>
    </asp:LinkButton>
</div>

                        <div class="mt-4 text-center">
                            <asp:Label ID="lblMensaje" runat="server" CssClass="fw-bold" />
                        </div>

                        <div class="mt-3 text-center">
                            <p class="small">¿No tienes cuenta? <a href="Registro.aspx" style="color: #8d4fff; font-weight: 600;">Regístrate aquí</a></p>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>