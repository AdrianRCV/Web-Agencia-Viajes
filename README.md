# 🎫 ReVuelo - Plataforma de E-Commerce de Viajes

> Aplicación web full-stack para compra y gestión de billetes y paquetes turísticos con integración de pagos seguros y autenticación de terceros.

[![Status: Completado](https://img.shields.io/badge/Status-Completado-brightgreen.svg)](#)

## 📖 Descripción General

**ReVuelo** es una plataforma de e-commerce especializada en la venta de billetes aéreos y paquetes turísticos. El proyecto demuestra arquitectura web enterprise, integración de APIs externas (Stripe), autenticación segura con OAuth2, y gestión compleja de datos en tiempo real.

Diseñado como proyecto educativo para aplicar patrones arquitectónicos profesionales en un contexto real de negocio: carrito de compras, procesamiento de pagos, gestión de pedidos y panel administrativo.

---

## ✨ Características Principales

### 🛒 **Catálogo y Búsqueda**
- Listado dinámico de billetes y paquetes turísticos
- Sistema de búsqueda avanzada (origen, destino, fecha, tipo de transporte)
- Filtrado y ordenamiento en tiempo real
- Carga de destacados con optimización de base de datos

### 💳 **Sistema de Compra Seguro**
- Carrito de compras persistente en base de datos
- Integración con **Stripe** para pagos seguros
- Checkout seguro con redirección a pasarela de pago
- Confirmación de pago y gestión de órdenes

### 👤 **Autenticación y Usuarios**
- Registro e inicio de sesión con validación
- Autenticación OAuth2 (Google Sign-in)
- Gestión de perfil de usuario
- Historial de pedidos personalizados

### 📋 **Panel Administrativo**
- Gestión de billetes y destinos
- Seguimiento de pedidos
- Análisis de ventas
- Administración de usuarios y reclamaciones

### 💬 **Interacción con Usuarios**
- Sistema de preguntas y respuestas
- Valoraciones y reseñas
- Reclamaciones y soporte
- Favoritos personalizados

---

## 🛠 Stack Tecnológico

### **Backend**
```
ASP.NET Framework 4.7.2
C# 6.0+
Entity Framework
OWIN (OAuth2)
Stripe.NET (Payment Processing)
```

### **Frontend**
```
ASP.NET Web Forms
Bootstrap 5
jQuery 3.7.1
JavaScript Vanilla
HTML5 / CSS3
Responsive Design (Mobile-First)
```

### **Base de Datos**
```
SQL Server
SQL Server Management Studio
Relaciones normalizadas
Procedimientos almacenados
```

### **Seguridad & Autenticación**
```
Microsoft.AspNet.Identity 2.2.4
Microsoft OWIN 4.2.3
OAuth2 (Google Provider)
BouncyCastle Cryptography 2.0
```

### **Generación de Documentos**
```
iTextSharp 5.5.13 (Generación de PDF)
```

### **Hosting & Deployment**
```
IIS Express (Desarrollo)
LocalDB (Testing)
HTTPS con certificados autofirmados
```

---

## 🎯 Habilidades Técnicas Demostradas

### Arquitectura & Patrones

#### ✅ **Separación de Capas (N-Tier Architecture)**
- **Capa de Presentación (WebRevuelo)**: Web Forms con .aspx
- **Capa de Acceso a Datos (CAD)**: Abstracción de consultas SQL
- **Capa de Entidades (EN)**: Modelos de datos tipados
- **Capa de Lógica de Negocio (library)**: Componentes reutilizables

```
library/
├── EN/          # Entity Models (BilleteEN, UsuarioEN, etc.)
└── CAD/         # Data Access Objects (CAD*)
WebRevuelo/
└── Pages/       # ASP.NET Web Forms (.aspx + .aspx.cs)
```

#### ✅ **Design Patterns Implementados**
- **DAO Pattern**: Encapsulación de queries SQL en clases `*CAD`
- **Entity Pattern**: Modelos de dominio en `*EN`
- **MVC-like separation**: Lógica de negocio separada de presentación
- **Repository Pattern**: Abstracción de acceso a datos

### Integración de APIs Externas

#### ✅ **Stripe Payment Gateway**
```csharp
// Integración completa de Stripe Checkout
SessionCreateOptions options = new SessionCreateOptions {
    SuccessUrl = "https://localhost:44375/PagoExitoso.aspx?session_id={CHECKOUT_SESSION_ID}",
    CancelUrl = "https://localhost:44375/Carrito.aspx",
    PaymentMethodTypes = new List<string> { "card" },
    Mode = "payment"
};

// Mapeo dinámico de artículos del carrito
foreach (DataRow row in dtItems.Rows) {
    options.LineItems.Add(new SessionLineItemOptions {
        PriceData = new SessionLineItemPriceDataOptions {
            UnitAmount = (long)(decimal * 100),
            Currency = "eur"
        },
        Quantity = 1
    });
}

SessionService service = new SessionService();
Session session = service.Create(options);
```

#### ✅ **OAuth2 Authentication (Google)**
- Integración con `Microsoft.Owin.Security.Google`
- Cookies de sesión seguras
- Autenticación dual (local + OAuth)

### Seguridad

#### ✅ **Autenticación Segura**
- Validación de credenciales en base de datos
- Hash de contraseñas con `Microsoft.AspNet.Identity`
- Sesiones con timeout configurado
- Protección contra CSRF con tokens

#### ✅ **Procesamiento de Pagos**
- API Key de Stripe en `Web.config` (segura)
- Conversión correcta de monedas (céntimos)
- Manejo de excepciones en transacciones

#### ✅ **Sanitización de Datos**
```csharp
// Ejemplo: Sanitización de nombres de destino para rutas de archivos
string destinoLimpio = destino.ToLower().Trim()
    .Replace("á", "a").Replace("é", "e").Replace("í", "i")
    .Replace("ó", "o").Replace("ú", "u").Replace(" ", "_");

// Verificación de existencia de archivo antes de acceder
if (System.IO.File.Exists(Server.MapPath("~/" + rutaRelativa)))
{
    return "/" + rutaRelativa;
}
```

### Base de Datos

#### ✅ **Diseño Relacional Normalizado**
- Entidades: Usuario, Billete, Factura, Carrito, Favoritos, etc.
- Relaciones M:N (Usuarios ↔ Favoritos, Facturas ↔ Líneas de Factura)
- Integridad referencial
- Índices en columnas de búsqueda frecuente

#### ✅ **Acceso Eficiente a Datos**
- Procedimientos almacenados en SQL Server
- Caché de datos (DataTable)
- Queries parametrizadas (prevención de SQL Injection)
- Control de transacciones

---

## 🚀 Desafíos Técnicos Resueltos

### 1️⃣ **Integración de Stripe en Web Forms ASP.NET**
**Desafío**: Stripe.NET está orientado a MVC/API, no a Web Forms tradicionales.

**Solución**:
- Manejo manual de `SessionCreateOptions`
- Redirección segura después de crear sesión
- Captura de `CHECKOUT_SESSION_ID` en URL
- Gestión de excepciones específicas de Stripe

### 2️⃣ **Carrito Persistente con Sesión**
**Desafío**: El carrito debe mantenerse entre postbacks de ASP.NET y ser consistente.

**Solución**:
- Almacenamiento en BD (`CarritoCompra` table)
- Sincronización con `Session["idUsuario"]`
- Validación en cada operación (add/remove/update)

### 3️⃣ **Autenticación OAuth2 + Local**
**Desafío**: Integrar Google Sign-in con autenticación local.

**Solución**:
- Middleware OWIN para ambos proveedores
- Tabla `Usuario` con campo `GoogleId` nullable
- Fallback a login tradicional si OAuth falla

### 4️⃣ **Resolución Dinámica de Activos (Imágenes de Destinos)**
**Desafío**: Las imágenes de destinos pueden no existir o tener diferentes formatos.

**Solución**:
```csharp
// Búsqueda secuencial por formato (.jpg, .png, .jpeg, .avif)
// Con sanitización de nombres (reemplazar acentos)
// Fallback a imagen por defecto
```

### 5️⃣ **Generación de Facturas PDF**
**Desafío**: Crear PDFs dinamicamente con iTextSharp en ASP.NET.

**Solución**:
- Librería iTextSharp 5.5.13
- Mapeo de datos de factura a documento
- Descarga en cliente con `Response.ContentType`

---

## 📦 Estructura del Proyecto

```
Web-Agencia-Viajes/
│
├── 📁 WebRevuelo/                 # Aplicación Web Principal (ASP.NET)
│   ├── Default.aspx               # Página principal con destacados
│   ├── Resultados.aspx            # Búsqueda y filtrado
│   ├── Detalle.aspx               # Detalles de billete
│   ├── Carrito.aspx               # Gestión del carrito
│   ├── Checkout.aspx              # Integración con Stripe
│   ├── PagoExitoso.aspx           # Confirmación de pago
│   ├── Login.aspx                 # Autenticación
│   ├── Registro.aspx              # Registro de usuarios
│   ├── Perfil.aspx                # Gestión de perfil
│   ├── MisPedidos.aspx            # Historial de compras
│   │
│   ├── 📁 Admin/                  # Panel administrativo
│   │   └── [Gestión de datos]
│   │
│   ├── 📁 Assets/                 # Recursos estáticos
│   │   ├── css/                   # Estilos Bootstrap customizados
│   │   ├── images/Destinos/       # Fotos de viajes
│   │   └── favicon.ico
│   │
│   ├── 📁 Content/                # Estilos CSS
│   ├── 📁 Scripts/                # JavaScript (Bootstrap, jQuery)
│   ├── 📁 App_Start/              # Configuración de startup
│   │
│   ├── Site.Master                # Layout maestro
│   ├── Web.config                 # Configuración (conexión BD, Stripe)
│   ├── packages.config            # Dependencias NuGet
│   └── WebRevuelo.csproj          # Proyecto C#
│
├── 📁 library/                    # Librería Compartida
│   ├── 📁 EN/                     # Entity Models
│   │   ├── UsuarioEN.cs
│   │   ├── BilleteEN.cs
│   │   ├── FacturaEN.cs
│   │   ├── CarritoCompraEN.cs
│   │   ├── ValoracionEN.cs
│   │   ├── FavoritoEN.cs
│   │   └── ...
│   │
│   ├── 📁 CAD/                    # Data Access Layer
│   │   ├── UsuarioCAD.cs          # Gestión de usuarios
│   │   ├── BilleteCAD.cs          # Gestión de billetes
│   │   ├── CarritoCompraCAD.cs    # Lógica del carrito
│   │   ├── FacturaCAD.cs          # Gestión de facturas
│   │   └── ...
│   │
│   └── library.csproj
│
├── 📁 EntregaProyecto/            # Documentación de entrega
│   └── ReVuelo-interfaz.zip       # Prototipo/Mockups
│
├── SQLQuery1.sql                  # Script de BD (alteraciones)
├── esquemabbdd.pdf                # Diagrama ER de la BD
├── ReVuelo.sln                    # Solution Visual Studio
├── .gitignore
└── README.md                      # Este archivo
```

---

## 🔧 Instalación y Setup

### Requisitos Previos
```
Visual Studio 2015+ (recomendado 2019 o 2022)
.NET Framework 4.7.2
SQL Server 2014+ / LocalDB
IIS Express (incluido con Visual Studio)
```

### Pasos de Instalación

#### 1. **Clonar el repositorio**
```bash
git clone https://github.com/AdrianRCV/Web-Agencia-Viajes.git
cd Web-Agencia-Viajes
```

#### 2. **Restaurar dependencias NuGet**
```bash
# En Visual Studio: Herramientas → Administrador de paquetes NuGet → Restaurar paquetes
# O desde la consola:
nuget restore Web-Agencia-Viajes.sln
```

#### 3. **Configurar la base de datos**

**Opción A: SQL Server Management Studio**
```sql
-- Ejecutar en SQL Server
USE master;
GO
CREATE DATABASE AgenciaViajesBD;
GO
USE AgenciaViajesBD;
GO
-- Ejecutar el script de esquema (contactar al autor)
```

**Opción B: LocalDB (Recomendado para desarrollo)**
```bash
# Visual Studio configura LocalDB automáticamente
# Usar Entity Framework o SQL Server Object Explorer
```

#### 4. **Configurar Stripe**
Editar `WebRevuelo/Web.config`:
```xml
<configuration>
  <appSettings>
    <add key="StripePublishableKey" value="pk_test_xxxxx" />
    <add key="StripeSecretKey" value="sk_test_xxxxx" />
  </appSettings>
</configuration>
```

#### 5. **Configurar OAuth2 (Google)**
En `WebRevuelo/App_Start/Startup.cs`:
```csharp
app.UseGoogleAuthentication(new GoogleOAuth2AuthenticationOptions()
{
    ClientId = "your-google-client-id.apps.googleusercontent.com",
    ClientSecret = "your-google-client-secret"
});
```

#### 6. **Ejecutar la aplicación**
```bash
# Visual Studio: F5 o Ctrl+F5
# La aplicación se abrirá en https://localhost:44375/
```

---

## 📊 Configuración de Base de Datos

### Tablas Principales

| Tabla | Descripción |
|-------|-------------|
| `Usuario` | Registro de usuarios con autenticación local y OAuth |
| `Billete` | Catálogo de vuelos y transporte |
| `CategoriaViaje` | Clasificación de viajes (Aventura, Placer, etc.) |
| `Ruta` | Rutas disponibles (origen ↔ destino) |
| `Factura` | Pedidos completados |
| `LineaFactura` | Detalles de cada línea de pedido |
| `CarritoCompra` | Artículos temporales del carrito por usuario |
| `Favorito` | Viajes marcados como favoritos |
| `Valoracion` | Reseñas y ratings |
| `Reclamacion` | Sistema de feedback de usuarios |
| `Oferta` | Promociones activas |

### Diagrama ER
Consultar `esquemabbdd.pdf` para visualización completa de relaciones.

---

## 🔐 Consideraciones de Seguridad

### ✅ Implementadas
- ✓ Autenticación con hash de contraseñas (Microsoft.AspNet.Identity)
- ✓ Cookies de sesión seguras (HttpOnly, Secure)
- ✓ HTTPS en producción (IIS con certificados)
- ✓ Queries parametrizadas (prevención de SQL Injection)
- ✓ Sanitización de entrada de usuario
- ✓ API Key de Stripe en `Web.config` (nunca en código)
- ✓ CORS y validación de origen
- ✓ Timeout de sesión configurable

### ⚠️ Mejoras Futuras
- Implementar MFA (Multi-Factor Authentication)
- Rate limiting en endpoints de login
- Auditoría de acciones administrativas
- Encriptación de datos sensibles en BD
- WAF (Web Application Firewall) en producción

---

## 💡 Decisiones Arquitectónicas

### 1. **ASP.NET Web Forms en lugar de MVC/Core**
**Justificación**:
- Proyecto educativo para aprender patrones empresariales tradicionales
- Compatibilidad con sistemas legacy en producción
- Control fino sobre ciclo de vida de página

### 2. **Arquitectura en Capas (N-Tier)**
**Justificación**:
- Separación clara de responsabilidades
- Facilita testing y mantenimiento
- Escalabilidad de componentes individuales

### 3. **SQL Server en lugar de ORM completo**
**Justificación**:
- Requisitos de asignatura originales
- Aprendizaje profundo de queries SQL
- Rendimiento predecible en operaciones complejas

### 4. **Stripe Checkout sobre API directo**
**Justificación**:
- Seguridad: PCI compliance delegado a Stripe
- UX: Checkout hosted evita exposición de tarjetas
- Mantenibilidad: Menos código de seguridad crítica

---

## 📈 Métricas y Rendimiento

### Optimizaciones Implementadas
- **Lazy Loading**: Imágenes de destino bajo demanda
- **Caching**: DataTable con datos de BD
- **Índices DB**: En columnas de búsqueda frecuente
- **HTTPS**: Encryption en tránsito
- **Responsive**: CSS Media Queries para todos los dispositivos

---

## 🎓 Conceptos Aplicados

### Patrones de Diseño
- [x] DAO (Data Access Object)
- [x] Entity Pattern
- [x] Repository Pattern (conceptual)
- [x] Singleton (Conexión a BD)
- [x] Factory (Crear sesiones de Stripe)

### Buenas Prácticas
- [x] Separation of Concerns
- [x] DRY (Don't Repeat Yourself)
- [x] SOLID Principles (parcialmente)
- [x] Exception Handling
- [x] Code Comments (Español)

### Tecnologías Web
- [x] HTTP/HTTPS
- [x] HTML5 Semántico
- [x] CSS Flexbox/Grid
- [x] JavaScript ES6
- [x] AJAX (jQuery)
- [x] RESTful conventions

---

## 🚢 Deployment

### Ambiente Actualmente Soportado
- **Local**: IIS Express + LocalDB
- **Testing**: SQL Server Development Edition
- **Producción**: Requiere configuración adicional

### Pasos para Producción
1. Cambiar `Web.config` a modo Release
2. Desactivar debug mode
3. Configurar certificado SSL/TLS válido
4. Migrar a SQL Server en producción
5. Configurar Stripe en modo live (no test)
6. Usar CDN para Assets estáticos
7. Configurar backups automáticos de BD

---

## 👤 Autor

**Adrián Campos Vargas**
- GitHub: [@AdrianRCV](https://github.com/AdrianRCV)
- Email: [adriancamposvargas4@gmail.com]
- Portafolio: [www.adrianrcv.com]

### Contexto del Proyecto
- **Institución**: Proyecto de formación
- **Duración**: [30 dias]
- **Objetivos de Aprendizaje**:
  - Arquitectura web enterprise (N-Tier)
  - Integración de APIs (Stripe, OAuth2)
  - Seguridad en aplicaciones web
  - Gestión de bases de datos relacionales
  - Mejores prácticas en desarrollo

---

## 📚 Referencias y Recursos

### Documentación Oficial
- [Microsoft ASP.NET Web Forms](https://learn.microsoft.com/aspnet)
- [Stripe .NET API](https://stripe.com/docs/libraries/net)
- [OWIN Authentication](https://owin.org/)
- [Bootstrap 5](https://getbootstrap.com/docs/5.0)

### Herramientas Utilizadas
- Visual Studio 2019 / 2022
- SQL Server Management Studio
- Git / GitHub
- NuGet Package Manager

---

## ⭐ Agradecimientos

Gracias a:
- La comunidad de .NET por las librerías excelentes
- Stripe por la API de pagos robusta
- Bootstrap por el framework CSS
- Todos los docentes que contribuyeron a este aprendizaje

---

## 📞 Soporte

Si encuentras problemas o tienes preguntas:
1. Consulta la documentación en `esquemabbdd.pdf`
2. Revisa los comentarios en el código
3. Abre un issue en GitHub (si es público)
4. Contacta directamente al autor

---

**¡Gracias por revisar este proyecto!** 🚀

*Desarrollado con ❤️ como demostración de competencias en desarrollo web full-stack.*
