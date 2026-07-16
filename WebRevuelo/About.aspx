<%@ Page Title="Nosotros" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="About.aspx.cs" Inherits="WebRevuelo.About" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <style>
        .about-hero {
            background: linear-gradient(rgba(24, 3, 51, 0.85), rgba(49, 18, 75, 0.85)), url('/Assets/images/Destinos/default.jpg');
            background-size: cover;
            background-position: center;
            color: white;
            padding: 80px 0;
            text-align: center;
            margin-bottom: 60px;
        }

        .section-title {
            color: #31124b;
            font-weight: 800;
            position: relative;
            margin-bottom: 30px;
            text-transform: uppercase;
            letter-spacing: 1px;
            font-size: 28px;
        }

        .section-title::after {
            content: '';
            display: block;
            width: 50px;
            height: 3px;
            background: #fa9e1b;
            margin: 12px auto 0;
            border-radius: 2px;
        }

        .objective-card {
            border: 1px solid #e2e8f0;
            border-radius: 16px;
            box-shadow: 0 4px 12px rgba(0,0,0,0.02);
            transition: transform 0.3s ease, box-shadow 0.3s ease;
            padding: 40px 30px;
            background: #fff;
            height: 100%;
        }

        .objective-card:hover {
            transform: translateY(-5px);
            box-shadow: 0 12px 24px rgba(49, 18, 75, 0.08);
        }

        .icon-box {
            width: 65px;
            height: 65px;
            background: rgba(250, 158, 27, 0.12);
            color: #fa9e1b;
            border-radius: 50%;
            display: flex;
            align-items: center;
            justify-content: center;
            font-size: 26px;
            margin-bottom: 20px;
        }

        .text-muted-custom {
            color: #64748b;
            line-height: 1.8;
            font-size: 1.15rem;
        }

        .highlight {
            color: #fa9e1b;
            font-weight: 700;
        }

        .stat-box {
            background: #f8fafc;
            border: 1px solid #edf2f7;
            border-radius: 12px;
            padding: 20px;
            text-align: center;
            box-shadow: 0 2px 4px rgba(0,0,0,0.01);
        }
    </style>

    <section class="about-hero">
        <div class="container">
            <h1 class="display-4 font-weight-bold text-white">Sobre <span style="color: #fa9e1b;">ReVuelo</span></h1>
            <p class="lead mt-2 text-white-50">Redefiniendo la forma de viajar y gestionar tus aventuras de forma inteligente.</p>
        </div>
    </section>

    <div class="container mb-5">
        <div class="row justify-content-center text-center mb-5">
            <div class="col-lg-9">
                <h2 class="section-title">Nuestro Objetivo</h2>
                <p class="text-muted-custom">
                    En <span class="highlight">ReVuelo</span>, nuestra misión es simplificar la conexión entre los viajeros y sus destinos soñados. 
                    Nacimos de la necesidad de ofrecer una plataforma intuitiva, rápida y segura donde la gestión de billetes no sea un trámite pesado, 
                    sino el primer paso emocionante de tu próximo viaje.
                </p>
            </div>
        </div>

        <div class="row mt-5">
            <div class="col-md-4 mb-4">
                <div class="objective-card d-flex flex-column align-items-center text-center">
                    <div class="icon-box">
                        <i class="fa fa-rocket"></i>
                    </div>
                    <h4 class="font-weight-bold" style="color: #31124b;">Agilidad</h4>
                    <p class="text-muted mb-0">Buscamos que encuentres tu billete ideal en segundos, optimizando cada proceso de búsqueda y reserva en tiempo real.</p>
                </div>
            </div>

            <div class="col-md-4 mb-4">
                <div class="objective-card d-flex flex-column align-items-center text-center">
                    <div class="icon-box">
                        <i class="fa fa-shield"></i>
                    </div>
                    <h4 class="font-weight-bold" style="color: #31124b;">Seguridad</h4>
                    <p class="text-muted mb-0">La transparencia es nuestra base de confianza. Garantizamos una gestión de datos y transacciones financieras totalmente protegida.</p>
                </div>
            </div>

            <div class="col-md-4 mb-4">
                <div class="objective-card d-flex flex-column align-items-center text-center">
                    <div class="icon-box">
                        <i class="fa fa-globe"></i>
                    </div>
                    <h4 class="font-weight-bold" style="color: #31124b;">Conectividad</h4>
                    <p class="text-muted mb-0">Expandimos nuestras rutas constantemente para unir los puntos más estratégicos y emblemáticos de todo el mundo.</p>
                </div>
            </div>
        </div>

        <div class="row mt-5 pt-4 align-items-center">
            <div class="col-lg-6 mb-4 mb-lg-0">
                <h3 class="font-weight-bold mb-3" style="color: #31124b; font-size: 28px;">Más que una agencia convencional</h3>
                <p class="text-muted-custom mb-0">
                    No solo nos limitamos a la distribución centralizada de billetes; desarrollamos un ecosistema tecnológico integral y robusto que permite la colaboración fluida entre agencias asociadas y garantiza ofertas exclusivas directas para nuestros usuarios finales. Apostamos firmemente por el turismo responsable y eficiente mediante soluciones digitales de vanguardia.
                </p>
            </div>
            <div class="col-lg-6">
                <div class="row g-3">
                    <div class="col-6">
                        <div class="stat-box">
                            <i class="fa fa-handshake-o fa-2x mb-2" style="color: #31124b;"></i>
                            <h4 class="fw-bold mb-1" style="color: #fa9e1b;">+15</h4>
                            <span class="text-muted small text-uppercase font-weight-bold">Agencias Aliadas</span>
                        </div>
                    </div>
                    <div class="col-6">
                        <div class="stat-box">
                            <i class="fa fa-users fa-2x mb-2" style="color: #31124b;"></i>
                            <h4 class="fw-bold mb-1" style="color: #fa9e1b;">+10K</h4>
                            <span class="text-muted small text-uppercase font-weight-bold">Clientes Felices</span>
                        </div>
                    </div>
                    <div class="col-6">
                        <div class="stat-box">
                            <i class="fa fa-road fa-2x mb-2" style="color: #31124b;"></i>
                            <h4 class="fw-bold mb-1" style="color: #fa9e1b;">+200</h4>
                            <span class="text-muted small text-uppercase font-weight-bold">Rutas Activas</span>
                        </div>
                    </div>
                    <div class="col-6">
                        <div class="stat-box">
                            <i class="fa fa-lock fa-2x mb-2" style="color: #31124b;"></i>
                            <h4 class="fw-bold mb-1" style="color: #fa9e1b;">100%</h4>
                            <span class="text-muted small text-uppercase font-weight-bold">Pago Seguro</span>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>