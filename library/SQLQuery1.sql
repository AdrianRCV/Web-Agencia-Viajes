CREATE DATABASE AgenciaViajesBD;
GO
USE AgenciaViajesBD;
GO

CREATE TABLE Usuario (
    IdUsuario INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL,
    Apellidos NVARCHAR(150),
    Email NVARCHAR(100) UNIQUE NOT NULL,
    Password NVARCHAR(255) NOT NULL
    Rol INT NOT NULL,
);

CREATE TABLE Agencia (
    IdAgencia INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL
);

CREATE TABLE Ruta (
    IdRuta INT IDENTITY(1,1) PRIMARY KEY,
    Origen NVARCHAR(100) NOT NULL,
    Destino NVARCHAR(100) NOT NULL
);

CREATE TABLE Transporte (
    IdTransporte INT IDENTITY(1,1) PRIMARY KEY,
    Tipo NVARCHAR(50) NOT NULL, 
    Compania NVARCHAR(100)
);

CREATE TABLE CategoriaViaje (
    IdCategoria INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(50) NOT NULL 
);

CREATE TABLE Oferta (
    IdOferta INT IDENTITY(1,1) PRIMARY KEY,
    PorcentajeDescuento DECIMAL(5,2) NOT NULL,
    FechaFin DATETIME NOT NULL
);

CREATE TABLE Carrito (
    IdCarrito INT IDENTITY(1,1) PRIMARY KEY,
    FechaCreacion DATETIME DEFAULT GETDATE(),
    IdBillete INT NOT NULL,
    IdUsuario INT UNIQUE NOT NULL, 
    FOREIGN KEY (IdUsuario) REFERENCES Usuario(IdUsuario)
    FOREIGN KEY (IdBillete) REFERENCES Billete(IdBillete)
);

CREATE TABLE Factura (
    IdFactura INT IDENTITY(1,1) PRIMARY KEY,
    FechaEmision DATETIME DEFAULT GETDATE(),
    Total DECIMAL(10,2) NOT NULL,
    IdUsuario INT NOT NULL,
    FOREIGN KEY (IdUsuario) REFERENCES Usuario(IdUsuario)
);

CREATE TABLE Billete (
    IdBillete INT IDENTITY(1,1) PRIMARY KEY,
    PrecioBase DECIMAL(10,2) NOT NULL,
    FechaViaje DATETIME NOT NULL,
    IdAgencia INT NOT NULL,
    IdRuta INT NOT NULL,
    IdTransporte INT NOT NULL,
    IdCategoria INT NOT NULL,
    IdOferta INT NULL, 
    FOREIGN KEY (IdAgencia) REFERENCES Agencia(IdAgencia),
    FOREIGN KEY (IdRuta) REFERENCES Ruta(IdRuta),
    FOREIGN KEY (IdTransporte) REFERENCES Transporte(IdTransporte),
    FOREIGN KEY (IdCategoria) REFERENCES CategoriaViaje(IdCategoria),
    FOREIGN KEY (IdOferta) REFERENCES Oferta(IdOferta)
);

CREATE TABLE LineaCarrito (
    IdLinea INT IDENTITY(1,1) PRIMARY KEY,
    IdCarrito INT NOT NULL,
    IdBillete INT NOT NULL,
    Cantidad INT NOT NULL DEFAULT 1,
    FOREIGN KEY (IdCarrito) REFERENCES Carrito(IdCarrito),
    FOREIGN KEY (IdBillete) REFERENCES Billete(IdBillete)
);

CREATE TABLE LineaFactura (
    IdLinea INT IDENTITY(1,1) PRIMARY KEY,
    IdFactura INT NOT NULL,
    IdBillete INT NOT NULL,
    PrecioCompra DECIMAL(10,2) NOT NULL,
    Cantidad INT NOT NULL DEFAULT 1,
    FOREIGN KEY (IdFactura) REFERENCES Factura(IdFactura),
    FOREIGN KEY (IdBillete) REFERENCES Billete(IdBillete)
);

CREATE TABLE Valoracion (
    IdValoracion INT IDENTITY(1,1) PRIMARY KEY,
    Puntuacion INT CHECK(Puntuacion BETWEEN 1 AND 5),
    Comentario NVARCHAR(MAX),
    IdUsuario INT NOT NULL,
    IdBillete INT NOT NULL,
    FOREIGN KEY (IdUsuario) REFERENCES Usuario(IdUsuario),
    FOREIGN KEY (IdBillete) REFERENCES Billete(IdBillete)
);

CREATE TABLE Favorito (
    IdFavorito INT IDENTITY(1,1) PRIMARY KEY,
    FechaAgregado DATETIME DEFAULT GETDATE(),
    IdUsuario INT NOT NULL,
    IdBillete INT NOT NULL,
    FOREIGN KEY (IdUsuario) REFERENCES Usuario(IdUsuario),
    FOREIGN KEY (IdBillete) REFERENCES Billete(IdBillete)
);

INSERT INTO Usuario (Nombre, Apellidos, Email, Password) VALUES 
('Juan', 'Perez', 'juan@email.com', '12345'),
('Ana', 'Gomez', 'ana@email.com', '12345');

INSERT INTO Agencia (Nombre) VALUES ('Viajes El Corte Inglés'), ('Booking');
INSERT INTO Ruta (Origen, Destino) VALUES ('Madrid', 'Paris'), ('Barcelona', 'Roma');
INSERT INTO Transporte (Tipo, Compania) VALUES ('Avion', 'Iberia'), ('Tren', 'Renfe');
INSERT INTO CategoriaViaje (Nombre) VALUES ('Turista'), ('Business');

INSERT INTO Billete (PrecioBase, FechaViaje, IdAgencia, IdRuta, IdTransporte, IdCategoria) 
VALUES (150.00, '2026-06-15 10:00:00', 1, 1, 1, 1);
