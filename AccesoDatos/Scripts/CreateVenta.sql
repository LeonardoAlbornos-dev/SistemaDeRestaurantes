USE RestauranteCadena;
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.tables
    WHERE name = 'Venta')
BEGIN
    CREATE TABLE Venta (
        IdVenta INT IDENTITY PRIMARY KEY,
        IdCuenta INT NOT NULL,
        Total DECIMAL(10,2) NOT NULL,
        Propina DECIMAL(10,2) NOT NULL DEFAULT 0,
        MetodoPago NVARCHAR(50) NOT NULL,
        NitCliente NVARCHAR(20) NULL,
        NombreCliente NVARCHAR(100) NULL,
        Fecha DATETIME NOT NULL
    );
END
GO
