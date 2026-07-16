<%@ Page Title="Registro" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Registro.aspx.cs" Inherits="WebRevuelo.Registro" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container" style="padding-top: 60px; padding-bottom: 60px;">
        <div class="row justify-content-center">
            <div class="col-lg-6 col-md-8">
                <div class="card shadow-lg border-0" style="border-radius: 15px;">
                    <div class="card-body p-5">
                        <div class="text-center mb-4">
                            <h2 style="font-weight: 700; color: #31124b; text-transform: uppercase;">Registro de Usuario</h2>
                            <div style="width: 50px; height: 3px; background: #fa9e1b; margin: 10px auto;"></div>
                        </div>

                        <div class="row">
                            <div class="col-md-6">
                                <div class="form-group mb-3">
                                    <asp:Label runat="server" AssociatedControlID="txtNombre" CssClass="form-label" style="font-weight: 600; color: #555;">Nombre</asp:Label>
                                    <asp:TextBox ID="txtNombre" runat="server" CssClass="form-control" placeholder="Tu nombre" MaxLength="50" style="height: 45px; border-radius: 8px;" OnTextChanged="txtNombre_TextChanged" />
                                    <asp:RequiredFieldValidator ID="rfv1" runat="server" ControlToValidate="txtNombre" ErrorMessage="Campo obligatorio" CssClass="text-danger small" Display="Dynamic" />
                                    <asp:RegularExpressionValidator ID="revNombre" runat="server" ControlToValidate="txtNombre" ValidationExpression="^[A-Za-zÁÉÍÓÚáéíóúñÑ\s]{2,50}$"
                                        ErrorMessage="El nombre solo puede contener letras y espacios" CssClass="text-danger small" Display="Dynamic" />
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group mb-3">
                                    <asp:Label runat="server" AssociatedControlID="txtApellidos" CssClass="form-label" style="font-weight: 600; color: #555;">Apellidos</asp:Label>
                                    <asp:TextBox ID="txtApellidos" runat="server" CssClass="form-control" placeholder="Tus apellidos" MaxLength="100" style="height: 45px; border-radius: 8px;" />
                                    <asp:RequiredFieldValidator ID="rfv2" runat="server" ControlToValidate="txtApellidos" ErrorMessage="Campo obligatorio" CssClass="text-danger small" Display="Dynamic" />
                                    <asp:RegularExpressionValidator ID="revApellidos" runat="server" ControlToValidate="txtApellidos" ValidationExpression="^[A-Za-zÁÉÍÓÚáéíóúñÑ\s]{2,100}$"
                                        ErrorMessage="Los apellidos solo pueden contener letras y espacios" CssClass="text-danger small" Display="Dynamic" />
                                </div>
                            </div>
                        </div>

                        <div class="form-group mb-3">
                            <asp:Label runat="server" AssociatedControlID="txtEmail" CssClass="form-label" style="font-weight: 600; color: #555;">Email</asp:Label>
                            <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" placeholder="ejemplo@correo.com" MaxLength="100" style="height: 45px; border-radius: 8px;" />
                            <asp:RequiredFieldValidator ID="rfv3" runat="server" ControlToValidate="txtEmail" ErrorMessage="Campo obligatorio" CssClass="text-danger small" Display="Dynamic" />
                            <asp:RegularExpressionValidator ID="rev1" runat="server" ControlToValidate="txtEmail" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" ErrorMessage="Formato de email inválido" CssClass="text-danger small" Display="Dynamic" />
                        </div>

                        <div class="form-group mb-4">
                            <asp:Label runat="server" AssociatedControlID="txtPassword" CssClass="form-label" style="font-weight: 600; color: #555;">Contraseña</asp:Label>
                            <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" CssClass="form-control" placeholder="********" MaxLength="50" style="height: 45px; border-radius: 8px;" />
                            <asp:RequiredFieldValidator ID="rfv4" runat="server" ControlToValidate="txtPassword" ErrorMessage="Campo obligatorio" CssClass="text-danger small" Display="Dynamic" />
                            <asp:RegularExpressionValidator ID="revPassword" runat="server" ControlToValidate="txtPassword" ValidationExpression="^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[\W_]).{8,}$" 
                                ErrorMessage="La contraseña debe tener mínimo 8 caracteres, mayúscula, minúscula, número y símbolo" CssClass="text-danger small" Display="Dynamic" />

                        </div>
                        
                        <asp:ValidationSummary ID="vsRegistro" runat="server" CssClass="alert alert-danger" HeaderText="Por favor corrige los siguientes errores:" DisplayMode="BulletList" />

                        <div class="d-grid gap-2">
                            <asp:Button ID="btnRegistrar" runat="server" Text="CREAR CUENTA" OnClick="btnRegistrar_Click" CssClass="btn btn-lg text-white" style="background: #fa9e1b; border-radius: 25px; font-weight: 700; letter-spacing: 1px; transition: 0.3s;" />
                        </div>

                        <div class="text-center mt-4">
    <div class="d-flex align-items-center mb-4">
        <hr class="flex-grow-1" style="color: #dee2e6;">
        <span class="mx-3 text-muted small">Registrarse con</span>
        <hr class="flex-grow-1" style="color: #dee2e6;">
    </div>
    <asp:LinkButton ID="btnGoogleRegistro" runat="server" CssClass="btn btn-outline-secondary w-100 d-flex align-items-center justify-content-center py-2" OnClick="btnGoogle_Click" style="border-radius: 6px; text-decoration: none; transition: all 0.3s shadow-sm;">
        <img src="https://fonts.gstatic.com/s/i/productlogos/googleg/v6/24px.svg" alt="Google" style="width: 20px; margin-right: 12px;" />
        <span style="font-weight: 500; color: #5f6368; font-family: 'Roboto', sans-serif;">Registrarse con Google</span>
    </asp:LinkButton>
</div>

                        <div class="mt-4 text-center">
                            <asp:Label ID="lblMensaje" runat="server" CssClass="fw-bold" />
                        </div>

                        <div class="mt-3 text-center">
                            <p class="small">¿Ya tienes cuenta? <a href="Login.aspx" style="color: #8d4fff; font-weight: 600;">Inicia sesión aquí</a></p>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>