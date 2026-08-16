USE RestauranteCadena;
GO

IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'Categoria')
BEGIN
    CREATE TABLE Categoria (
        IdCategoria INT IDENTITY PRIMARY KEY,
        Nombre NVARCHAR(100) NOT NULL,
        Estado BIT NOT NULL DEFAULT 1
    );

    INSERT INTO Categoria (Nombre, Estado)
    VALUES ('Comidas', 1), ('Bebidas', 1), ('Postres', 1), ('Combos', 1);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'AuditoriaProducto')
BEGIN
    CREATE TABLE AuditoriaProducto (
        IdAuditoria INT IDENTITY PRIMARY KEY,
        IdProducto INT NOT NULL,
        IdUsuario INT NOT NULL,
        Accion NVARCHAR(50) NOT NULL,
        ValorAnterior NVARCHAR(100) NOT NULL,
        ValorNuevo NVARCHAR(100) NOT NULL,
        Fecha DATETIME NOT NULL
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'Inventario')
BEGIN
    CREATE TABLE Inventario (
        IdInventario INT IDENTITY PRIMARY KEY,
        IdSucursal INT NOT NULL,
        IdProducto INT NOT NULL,
        StockActual DECIMAL(10,2) NOT NULL,
        StockMinimo DECIMAL(10,2) NOT NULL DEFAULT 0
    );
END
GO
