USE RestauranteCadena;
GO

/*
  Alinea esquemas antiguos con los nombres del script CreacionBasedeDatos.sql.
  Ejecutar solo si la BD se creó con nombres viejos y no se puede cambiar el código.
*/

-- DetallePedido: IdDetalle -> IdDetallePedido
IF EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID(N'dbo.DetallePedido')
      AND name = 'IdDetalle')
AND NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID(N'dbo.DetallePedido')
      AND name = 'IdDetallePedido')
BEGIN
    EXEC sp_rename
        'dbo.DetallePedido.IdDetalle',
        'IdDetallePedido',
        'COLUMN';
END
GO

-- HistorialPedido: IdHistorial -> IdHistorialPedido
IF EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID(N'dbo.HistorialPedido')
      AND name = 'IdHistorial')
AND NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID(N'dbo.HistorialPedido')
      AND name = 'IdHistorialPedido')
BEGIN
    EXEC sp_rename
        'dbo.HistorialPedido.IdHistorial',
        'IdHistorialPedido',
        'COLUMN';
END
GO

-- InventarioSucursal -> Inventario
IF OBJECT_ID(N'dbo.InventarioSucursal', 'U') IS NOT NULL
AND OBJECT_ID(N'dbo.Inventario', 'U') IS NULL
BEGIN
    EXEC sp_rename 'dbo.InventarioSucursal', 'Inventario';
END
GO
