
CREATE DATABASE RestauranteCadena;
GO

USE RestauranteCadena;
GO

/*====================================
  TABLA SUCURSAL
====================================*/

CREATE TABLE Sucursal
(
    IdSucursal INT IDENTITY(1,1) PRIMARY KEY,
    Nombre VARCHAR(100) NOT NULL,
    Direccion VARCHAR(200),
    Telefono VARCHAR(20),
    Estado BIT DEFAULT 1
);
GO

/*====================================
  TABLA USUARIO
====================================*/

CREATE TABLE Usuario
(
    IdUsuario INT IDENTITY(1,1) PRIMARY KEY,

    IdSucursal INT NOT NULL,

    Nombre VARCHAR(100) NOT NULL,

    Usuario VARCHAR(50) NOT NULL UNIQUE,

    PasswordHash VARCHAR(255) NOT NULL,

    Rol VARCHAR(30) NOT NULL,

    Estado BIT DEFAULT 1,

    CONSTRAINT FK_Usuario_Sucursal
        FOREIGN KEY(IdSucursal)
        REFERENCES Sucursal(IdSucursal)
);
GO

/*====================================
  TABLA CATEGORIA
====================================*/

CREATE TABLE Categoria
(
    IdCategoria INT IDENTITY(1,1) PRIMARY KEY,

    Nombre VARCHAR(50) NOT NULL UNIQUE,

    Estado BIT DEFAULT 1
);
GO

/*====================================
  TABLA PRODUCTO
====================================*/

CREATE TABLE Producto
(
    IdProducto INT IDENTITY(1,1) PRIMARY KEY,

    IdCategoria INT NOT NULL,

    Nombre VARCHAR(100) NOT NULL,

    Descripcion VARCHAR(300),

    Precio DECIMAL(10,2) NOT NULL,

    Estado BIT DEFAULT 1,

    CONSTRAINT FK_Producto_Categoria
        FOREIGN KEY(IdCategoria)
        REFERENCES Categoria(IdCategoria),

    CONSTRAINT CK_Producto_Precio
        CHECK (Precio >= 0)
);
GO

/*====================================
  INVENTARIO POR SUCURSAL
====================================*/

CREATE TABLE Inventario
(
    IdInventario INT IDENTITY(1,1) PRIMARY KEY,

    IdSucursal INT NOT NULL,

    IdProducto INT NOT NULL,

    StockActual DECIMAL(10,2) NOT NULL DEFAULT 0,

    StockMinimo DECIMAL(10,2) NOT NULL DEFAULT 0,

    CONSTRAINT FK_Inventario_Sucursal
        FOREIGN KEY(IdSucursal)
        REFERENCES Sucursal(IdSucursal),

    CONSTRAINT FK_Inventario_Producto
        FOREIGN KEY(IdProducto)
        REFERENCES Producto(IdProducto),

    CONSTRAINT UQ_Inventario
        UNIQUE(IdSucursal, IdProducto),

    CONSTRAINT CK_StockActual
        CHECK (StockActual >= 0)
);
GO

/*====================================
  TABLA MESA
====================================*/

CREATE TABLE Mesa
(
    IdMesa INT IDENTITY(1,1) PRIMARY KEY,

    IdSucursal INT NOT NULL,

    NumeroMesa INT NOT NULL,

    Estado VARCHAR(30) NOT NULL,

    CONSTRAINT FK_Mesa_Sucursal
        FOREIGN KEY(IdSucursal)
        REFERENCES Sucursal(IdSucursal),

    CONSTRAINT UQ_Mesa_Sucursal_Numero
        UNIQUE(IdSucursal, NumeroMesa)
);
GO

/*====================================
  TABLA RESERVA
====================================*/

CREATE TABLE Reserva
(
    IdReserva INT IDENTITY(1,1) PRIMARY KEY,

    IdMesa INT NOT NULL,

    NombreCliente VARCHAR(100) NOT NULL,

    Telefono VARCHAR(30),

    CantidadPersonas INT NOT NULL,

    FechaReserva DATETIME NOT NULL,

    Estado VARCHAR(30) DEFAULT 'Activa',

    CONSTRAINT FK_Reserva_Mesa
        FOREIGN KEY(IdMesa)
        REFERENCES Mesa(IdMesa)
);
GO

/*====================================
  TABLA CUENTA
====================================*/

CREATE TABLE Cuenta
(
    IdCuenta INT IDENTITY(1,1) PRIMARY KEY,

    IdMesa INT NOT NULL,

    FechaApertura DATETIME DEFAULT GETDATE(),

    FechaCierre DATETIME NULL,

    Estado VARCHAR(30) NOT NULL,

    CONSTRAINT FK_Cuenta_Mesa
        FOREIGN KEY(IdMesa)
        REFERENCES Mesa(IdMesa)
);
GO

/*====================================
  TABLA PEDIDO
====================================*/

CREATE TABLE Pedido
(
    IdPedido INT IDENTITY(1,1) PRIMARY KEY,

    IdCuenta INT NOT NULL,

    IdUsuario INT NOT NULL,

    NumeroComanda INT DEFAULT 1,

    Fecha DATETIME DEFAULT GETDATE(),

    Estado VARCHAR(30) NOT NULL,

    CONSTRAINT FK_Pedido_Cuenta
        FOREIGN KEY(IdCuenta)
        REFERENCES Cuenta(IdCuenta),

    CONSTRAINT FK_Pedido_Usuario
        FOREIGN KEY(IdUsuario)
        REFERENCES Usuario(IdUsuario)
);
GO

/*====================================
  TABLA DETALLE PEDIDO
====================================*/

CREATE TABLE DetallePedido
(
    IdDetallePedido INT IDENTITY(1,1) PRIMARY KEY,

    IdPedido INT NOT NULL,

    IdProducto INT NOT NULL,

    Cantidad INT NOT NULL,

    PrecioUnitario DECIMAL(10,2) NOT NULL,

    Notas VARCHAR(200) NULL,

    CONSTRAINT FK_DetallePedido_Pedido
        FOREIGN KEY(IdPedido)
        REFERENCES Pedido(IdPedido),

    CONSTRAINT FK_DetallePedido_Producto
        FOREIGN KEY(IdProducto)
        REFERENCES Producto(IdProducto),

    CONSTRAINT CK_DetallePedido_Cantidad
        CHECK (Cantidad > 0)
);
GO

/*====================================
  HISTORIAL DE ESTADOS DEL PEDIDO
====================================*/

CREATE TABLE HistorialPedido
(
    IdHistorialPedido INT IDENTITY(1,1) PRIMARY KEY,

    IdPedido INT NOT NULL,

    EstadoAnterior NVARCHAR(50) NOT NULL,

    EstadoNuevo NVARCHAR(50) NOT NULL,

    Fecha DATETIME DEFAULT GETDATE(),

    CONSTRAINT FK_Historial_Pedido
        FOREIGN KEY(IdPedido)
        REFERENCES Pedido(IdPedido)
);
GO

/*====================================
  TABLA VENTA
====================================*/

CREATE TABLE Venta
(
    IdVenta INT IDENTITY(1,1) PRIMARY KEY,

    IdCuenta INT NOT NULL,

    Total DECIMAL(10,2) NOT NULL,

    Propina DECIMAL(10,2) DEFAULT 0,

    MetodoPago VARCHAR(50) NOT NULL,

    NitCliente VARCHAR(30) NULL,

    NombreCliente VARCHAR(150) NULL,

    Fecha DATETIME DEFAULT GETDATE(),

    CONSTRAINT FK_Venta_Cuenta
        FOREIGN KEY(IdCuenta)
        REFERENCES Cuenta(IdCuenta)
);
GO

/*====================================
  AUDITORÍA DE PRODUCTOS
====================================*/

CREATE TABLE AuditoriaProducto
(
    IdAuditoria INT IDENTITY(1,1) PRIMARY KEY,

    IdProducto INT,

    IdUsuario INT,

    Accion VARCHAR(50),

    ValorAnterior VARCHAR(500),

    ValorNuevo VARCHAR(500),

    Fecha DATETIME DEFAULT GETDATE(),

    CONSTRAINT FK_AuditoriaProducto_Producto
        FOREIGN KEY(IdProducto)
        REFERENCES Producto(IdProducto),

    CONSTRAINT FK_AuditoriaProducto_Usuario
        FOREIGN KEY(IdUsuario)
        REFERENCES Usuario(IdUsuario)
);
GO

/*====================================
  ÍNDICES
====================================*/

CREATE INDEX IX_Pedido_Cuenta
ON Pedido(IdCuenta);
GO

CREATE INDEX IX_DetallePedido_Pedido
ON DetallePedido(IdPedido);
GO

CREATE INDEX IX_Cuenta_Mesa
ON Cuenta(IdMesa);
GO

CREATE INDEX IX_Venta_Fecha
ON Venta(Fecha);
GO

CREATE INDEX IX_Pedido_Fecha
ON Pedido(Fecha);
GO