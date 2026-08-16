USE RestauranteCadena;
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.tables
    WHERE name = 'HistorialPedido')
BEGIN
    CREATE TABLE HistorialPedido (
        IdHistorialPedido INT IDENTITY PRIMARY KEY,
        IdPedido INT NOT NULL,
        EstadoAnterior NVARCHAR(50) NOT NULL,
        EstadoNuevo NVARCHAR(50) NOT NULL,
        Fecha DATETIME NOT NULL
    );
END
GO
