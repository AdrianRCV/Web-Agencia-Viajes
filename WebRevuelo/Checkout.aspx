<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Checkout.aspx.cs" Inherits="WebRevuelo.Checkout" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>Procesando Pago - ReVuelo</title>
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" />
    <style>
        .loader-container {
            height: 100vh;
            display: flex;
            flex-direction: column;
            justify-content: center;
            align-items: center;
            background-color: #f8f9fa;
        }
        .spinner {
            width: 3rem;
            height: 3rem;
            color: #fa9e1b;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="loader-container">
            <div class="spinner-border spinner" role="status"></div>
            <h2 class="mt-4" style="color: #180333; font-weight: bold;">Preparando su pago...</h2>
            <p class="text-muted">Estamos conectando con Stripe de forma segura.</p>
        </div>
    </form>
</body>
</html>