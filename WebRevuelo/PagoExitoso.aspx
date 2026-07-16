<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PagoExitoso.aspx.cs" Inherits="WebRevuelo.PagoExitoso" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>¡Gracias por su compra! - ReVuelo</title>
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" />
</head>
<body class="bg-light">
    <form id="form1" runat="server">
        <div class="container py-5 text-center">
            <div class="card shadow p-5">
                <h1 class="display-4 text-success">✔ ¡Pago Completado!</h1>
                <p class="lead mt-3">Gracias por confiar en <strong>ReVuelo</strong>. Su billete ha sido procesado correctamente.</p>
                <hr />
                <p>Ya puedes consultar los detalles en tu sección personal.</p>
                <div class="mt-4">
                    <a href="Default.aspx" class="btn btn-outline-secondary me-2">Volver al Inicio</a>
                    <a href="MisPedidos.aspx" class="btn btn-warning me-2">Ver mis Viajes</a>
                    <asp:Button ID="btnDescargarPDF" runat="server" Text="⬇ Descargar Billete PDF" 
                        CssClass="btn btn-success" OnClick="btnDescargarPDF_Click" />
                </div>
            </div>
        </div>
    </form>
</body>
</html>
