IF OBJECT_ID('Pedido') IS NOT NULL              DROP TABLE Pedido;
IF OBJECT_ID('Envio') IS NOT NULL               DROP TABLE Envio;
IF OBJECT_ID('CajaSorpresa') IS NOT NULL        DROP TABLE CajaSorpresa;
IF OBJECT_ID('Puja') IS NOT NULL                DROP TABLE Puja;
IF OBJECT_ID('Subasta') IS NOT NULL             DROP TABLE Subasta;
IF OBJECT_ID('Camiseta') IS NOT NULL            DROP TABLE Camiseta;
IF OBJECT_ID('Proveedor') IS NOT NULL           DROP TABLE Proveedor;
IF OBJECT_ID('CategoriaProveedor') IS NOT NULL  DROP TABLE CategoriaProveedor;
IF OBJECT_ID('Categoria') IS NOT NULL           DROP TABLE Categoria;
IF OBJECT_ID('Validacion') IS NOT NULL          DROP TABLE Validacion;
IF OBJECT_ID('UsuarioPublico') IS NOT NULL      DROP TABLE UsuarioPublico;
IF OBJECT_ID('UsuarioRegistrado') IS NOT NULL   DROP TABLE UsuarioRegistrado;
IF OBJECT_ID('Carrito') IS NOT NULL   DROP TABLE Carrito;
IF OBJECT_ID('Admin') IS NOT NULL   DROP TABLE Admin;

CREATE TABLE UsuarioRegistrado (
    id INT PRIMARY KEY IDENTITY,
    nombre NVARCHAR(100),
    email NVARCHAR(100) UNIQUE,
    contrasena NVARCHAR(64),
    direccion NVARCHAR(200),
    fechaRegistro DATETIME DEFAULT GETDATE()
);

CREATE TABLE UsuarioPublico (
    id INT IDENTITY(1,1) PRIMARY KEY
);

CREATE TABLE Validacion (
    id INT IDENTITY(1,1) PRIMARY KEY,
    idUsuario INT,
    CodigoValidacion VARCHAR(100),
    Validado BIT DEFAULT 0,
    FOREIGN KEY (idUsuario) REFERENCES UsuarioRegistrado(id)
);

-- Categorías principales (Ligas)
CREATE TABLE Categoria (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Liga NVARCHAR(100) NOT NULL
);

-- Categorías de proveedores
CREATE TABLE CategoriaProveedor (
    id INT IDENTITY(1,1) PRIMARY KEY,
    nombre NVARCHAR(100) NOT NULL
);

CREATE TABLE Proveedor (
    id INT IDENTITY(1,1) PRIMARY KEY,
    nombre NVARCHAR(100),
    direccion NVARCHAR(255),
    telefono NVARCHAR(20),
    email NVARCHAR(100),
    terminos TEXT,
    contrasenya NVARCHAR(64) COLLATE SQL_Latin1_General_CP1_CI_AS,
    estaActivo BIT DEFAULT 1,
    descripcion TEXT,
    fechaRegistro DATETIME DEFAULT GETDATE(),
    categoria NVARCHAR(100),  -- Mantenido de la primera base
    idCategoria INT,
    FOREIGN KEY (idCategoria) REFERENCES CategoriaProveedor(id)
    ON DELETE SET NULL
    ON UPDATE CASCADE
);

-- 9) Crear tabla Camiseta vinculada a Categoria (ligas)
CREATE TABLE Camiseta (
    id INT IDENTITY(1,1) PRIMARY KEY,
    nombre NVARCHAR(100),
    talla NVARCHAR(10),
    precio DECIMAL(10, 2),
    stock INT,
    categoria INT,
    imagen_url NVARCHAR(255),
    idProveedor INT,
    FOREIGN KEY (idProveedor) REFERENCES Proveedor(id),
    FOREIGN KEY (categoria) REFERENCES Categoria(id)
);
GO

-- Resto de tablas manteniendo estructura original
CREATE TABLE Subasta (
    id INT IDENTITY(1,1) PRIMARY KEY,
    Inicio DATETIME,
    Fin DATETIME,
    PrecioInicial DECIMAL(10,2),
    PrecioActual DECIMAL(10,2),
    Estado NVARCHAR(50),
    idCamiseta INT,
    FOREIGN KEY (idCamiseta) REFERENCES Camiseta(id)
);

CREATE TABLE Puja (
    id INT IDENTITY(1,1) PRIMARY KEY,
    idUsuario INT,
    idSubasta INT,
    Monto DECIMAL(10,2),
    FechaPuja DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (idUsuario) REFERENCES UsuarioRegistrado(id),
    FOREIGN KEY (idSubasta) REFERENCES Subasta(id)
);

CREATE TABLE CajaSorpresa (
    id INT PRIMARY KEY IDENTITY(1,1),
    Nombre NVARCHAR(100),
    Precio DECIMAL(10,2),
    ImagenUrl NVARCHAR(255)
);
CREATE TABLE Carrito (
    id INT PRIMARY KEY IDENTITY,
    idUsuario INT NOT NULL,
    idCamiseta INT NOT NULL,
    talla NVARCHAR(10) NOT NULL,
    cantidad INT NOT NULL DEFAULT 1,
    fechaAgregado DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (idUsuario) REFERENCES UsuarioRegistrado(id),
    FOREIGN KEY (idCamiseta) REFERENCES Camiseta(id)
);

CREATE TABLE Envio (
    idEnvio INT IDENTITY(1,1) PRIMARY KEY,
    nombreEnvio NVARCHAR(100),
    direccionEnvio NVARCHAR(255),
    ciudadEnvio NVARCHAR(100),
    paisEnvio NVARCHAR(100),
    fechaEnvio DATE
);

-- REVISAR
CREATE TABLE Pedido (
    id INT IDENTITY(1,1) PRIMARY KEY,
    precioTotal DECIMAL(10,2) NOT NULL,
    Usuario INT NOT NULL,
    FOREIGN KEY (Usuario) REFERENCES UsuarioRegistrado(id),
);

-- REVISAR
CREATE TABLE PedidoProducto (
    id INT IDENTITY(1,1) PRIMARY KEY,
    pedidoId INT NOT NULL,
    camisetaId INT NOT NULL,
    talla NVARCHAR(10),
    cantidad INT NOT NULL,
    precioUnitario DECIMAL(10,2) NOT NULL,

    FOREIGN KEY (pedidoId) REFERENCES Pedido(id),
    FOREIGN KEY (camisetaId) REFERENCES Camiseta(id)
);


CREATE TABLE Admin (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Usuario VARCHAR(50) NOT NULL,
    Contrasenya VARCHAR(255) NOT NULL 
);
GO
INSERT INTO UsuarioRegistrado (nombre, email, contrasena, direccion, fechaRegistro) 
VALUES 
('Carlos Martínez', 'carlos@example.com', 'pass123', 'Calle Fútbol 123, Madrid', '2024-01-10'),
('Lucía Gómez', 'lucia@example.com', 'clave456', 'Av. Gol 456, Sevilla', '2024-03-21');

-- Usuario público
INSERT INTO UsuarioPublico DEFAULT VALUES;

-- Validaciones
INSERT INTO Validacion (idUsuario, CodigoValidacion, Validado) VALUES
(1, 'ABC123', 1),
(2, 'XYZ789', 1);

INSERT INTO Categoria (Liga) VALUES
    ('LaLiga'),
    ('Premier League'),
    ('Serie A'),
    ('Bundesliga'),
    ('Ligue 1'),
    ('Scottish Premiereship');

-- Categorías de proveedores
INSERT INTO CategoriaProveedor (nombre) VALUES
('Fútbol');

-- Proveedores
INSERT INTO Proveedor (nombre, direccion, telefono, email, terminos, contrasenya, estaActivo, descripcion, fechaRegistro, categoria, idCategoria) VALUES
('Proveedor Madrid', 'Calle Mayor 100, Madrid', '911223344', 'contacto@proveedormad.es', 'Entrega en 5 días', 'passProveedor1', 1, 'Proveedor oficial de camisetas', '2024-01-01', 'Fútbol', 1),
('Proveedor Barça', 'Ronda Sant Pere 45, Barcelona', '934556677', 'info@proveedorbar.es', 'Entrega en 3 días', 'passProveedor2', 1, 'Proveedor oficial de camisetas', '2024-02-15', 'Fútbol', 1);

INSERT INTO Camiseta (nombre,talla,precio,stock,categoria,imagen_url,idProveedor) VALUES
('Camiseta Barcelona FC 24/25', 'M', 79.99, 10, 1, '/img/camisetas/barcelona.jpg', 1),
('Camiseta Real Madrid 25/26', 'L', 85.00, 10, 1, '/img/camisetas/madrid.jpg', 2),
('Camiseta Atlético de Madrid 25/26', 'S', 85.00, 10, 1, '/img/camisetas/atleticomadrid.jpg', 1),
('Camiseta Athletic Club Bilbao 24/25', 'M', 75.99, 10, 1, '/img/camisetas/atletibilbao.jpg', 2),
('Camiseta Real Sociedad 24/25', 'L', 75.99, 10, 1, '/img/camisetas/realsociedad.jpg', 1),
('Camiseta Valencia 24/25', 'XL', 70.99, 10, 1, '/img/camisetas/valencia.jpg', 2),
('Camiseta Arsenal FC 24/25', 'M', 73.99, 10, 2, '/img/camisetas/arsenal.jpg', 1),
('Camiseta Liverpool FC 24/25', 'L', 73.99, 10, 2, '/img/camisetas/liverpool.jpg', 2),
('Camiseta Chelsea FC 24/25', 'M', 85.00, 10, 2, '/img/camisetas/chelsea.jpg', 1),
('Camiseta West Ham United 24/25', 'S', 70.99, 10, 2, '/img/camisetas/westham.jpg', 1),
('Camiseta AC Milan 24/25', 'M', 73.99, 10, 3, '/img/camisetas/acmilan.jpg', 2),
('Camiseta Inter Milan 24/25', 'L', 73.99, 10, 3, '/img/camisetas/intermilan.jpg', 1),
('Camiseta AS Roma 24/25', 'M', 70.99, 10, 3, '/img/camisetas/roma.jpg', 1),
('Camiseta Atalanta BC 24/25', 'L', 70.99, 10, 3, '/img/camisetas/atalanta.jpg', 2),
('Camiseta SS Lazio 24/25', 'S', 70.99, 10, 3, '/img/camisetas/lazio.jpg', 2),
('Camiseta París Saint-Germain 24/25', 'M', 73.99, 10, 5, '/img/camisetas/psg.jpg', 1),
('Camiseta Bayer 04 Leverkusen 24/25', 'L', 70.99, 10, 4, '/img/camisetas/leverkusen.jpg', 2),
('Camiseta Bayern Munich 24/25', 'XL', 88.00, 10, 4, '/img/camisetas/munchen.jpg', 1),
('Camiseta Borussia Dortmund 24/25', 'M', 73.99, 10, 4, '/img/camisetas/bvb.jpg', 1),
('Camiseta Celtic FC 24/25', 'S', 70.99, 10, 6, '/img/camisetas/celtic.jpg', 1),
('Camiseta Elche CF 24/25', 'L', 73.99, 10, 1, '/img/camisetas/elche.jpg', 1);


-- Subastas
INSERT INTO Subasta (Inicio, Fin, PrecioInicial, PrecioActual, Estado, idCamiseta) VALUES
('2025-04-01 10:00:00', '2025-04-05 18:00:00', 50.00, 68.00, 'Activa', 1),
('2025-04-10 09:00:00', '2025-04-12 20:00:00', 60.00, 84.00, 'Finalizada', 2);

-- Pujas
INSERT INTO Puja (idUsuario, idSubasta, Monto, FechaPuja) VALUES
(1, 1, 55.00, '2025-04-02 12:00:00'),
(2, 1, 68.00, '2025-04-04 16:00:00'),
(1, 2, 84.00, '2025-04-11 15:30:00');

-- Cajas sorpresa
INSERT INTO CajaSorpresa (Nombre, Precio, ImagenUrl)
VALUES 
('Caja Pequeña', 10.00, '/img/Cajas/caja-pequena.jpg'),
('Caja Mediana', 25.00, '/img/Cajas/caja-mediana.jpg'),
('Caja Grande', 50.00, '/img/Cajas/caja-grande.jpg'),
('Super Caja', 100.00, '/img/Cajas/super-caja.jpg');


-- Envíos
INSERT INTO Envio (nombreEnvio, direccionEnvio, ciudadEnvio, paisEnvio, fechaEnvio) VALUES
('Carlos Martínez', 'Calle Fútbol 123', 'Madrid', 'España', '2025-04-07'),
('Lucía Gómez', 'Av. Gol 456', 'Sevilla', 'España', '2025-04-15');

-- Pedidos
INSERT INTO Pedido (productos, precioTotal, Usuario, envio) VALUES
('Camiseta Local RM 2024', 79.99, 1, 1),
('Caja Culer', 59.99, 2, 2);

--Admin
INSERT INTO Admin (usuario, contrasenya) VALUES
('admin', 'admin');