/*
  SeedDatosPrueba.sql
  -------------------
  Carga datos de prueba completos para RestauranteCadena.

  - Limpia datos transaccionales y reinicia identidades.
  - Inserta sucursal, usuarios, categorías, productos, inventario, mesas, etc.
  - Abre una cuenta activa en CADA mesa (listo para la app Mesa).

  Compatible con esquema legacy:
    DetallePedido.IdDetalle, HistorialPedido.IdHistorial, InventarioSucursal

  Credenciales (contraseña: 123):
    admin / cajero / cocinero

  Ejecutar en SQL Server Management Studio o:
    sqlcmd -S SERVIDOR -d RestauranteCadena -E -C -i SeedDatosPrueba.sql
*/

USE RestauranteCadena;

SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRANSACTION;

/* ========== LIMPIEZA (hijos primero) ========== */

DELETE FROM DetallePedido;
DELETE FROM HistorialPedido;
DELETE FROM Pedido;
DELETE FROM Venta;
DELETE FROM Cuenta;
DELETE FROM Reserva;
DELETE FROM AuditoriaProducto;

IF OBJECT_ID(N'dbo.InventarioSucursal', 'U') IS NOT NULL
    DELETE FROM InventarioSucursal;
ELSE IF OBJECT_ID(N'dbo.Inventario', 'U') IS NOT NULL
    DELETE FROM Inventario;

DELETE FROM Producto;
DELETE FROM Categoria;
DELETE FROM Mesa;
DELETE FROM Usuario;
DELETE FROM Sucursal;

/* Reseed identities */

DBCC CHECKIDENT ('DetallePedido', RESEED, 0);
DBCC CHECKIDENT ('HistorialPedido', RESEED, 0);
DBCC CHECKIDENT ('Pedido', RESEED, 0);
DBCC CHECKIDENT ('Venta', RESEED, 0);
DBCC CHECKIDENT ('Cuenta', RESEED, 0);
DBCC CHECKIDENT ('Reserva', RESEED, 0);
DBCC CHECKIDENT ('AuditoriaProducto', RESEED, 0);

IF OBJECT_ID(N'dbo.InventarioSucursal', 'U') IS NOT NULL
    DBCC CHECKIDENT ('InventarioSucursal', RESEED, 0);
ELSE IF OBJECT_ID(N'dbo.Inventario', 'U') IS NOT NULL
    DBCC CHECKIDENT ('Inventario', RESEED, 0);

DBCC CHECKIDENT ('Producto', RESEED, 0);
DBCC CHECKIDENT ('Categoria', RESEED, 0);
DBCC CHECKIDENT ('Mesa', RESEED, 0);
DBCC CHECKIDENT ('Usuario', RESEED, 0);
DBCC CHECKIDENT ('Sucursal', RESEED, 0);

/* ========== SUCURSAL ========== */

SET IDENTITY_INSERT Sucursal ON;

INSERT INTO Sucursal (IdSucursal, Nombre, Direccion, Telefono, Estado)
VALUES (1, N'Sucursal Central', N'Av. Principal 100, La Paz', N'2-7777777', 1);

SET IDENTITY_INSERT Sucursal OFF;

/* ========== USUARIOS (pass: 123) ========== */

DECLARE @Hash123 VARCHAR(255) =
    'A665A45920422F9D417E4867EFDC4FB8A04A1F3FFF1FA07E998E86F7F7A27AE3';

INSERT INTO Usuario (IdSucursal, Nombre, Usuario, PasswordHash, Rol, Estado)
VALUES
    (1, N'Administrador General', 'admin',    @Hash123, 'Administrador', 1),
    (1, N'Cajero Central',       'cajero',   @Hash123, 'Cajero',        1),
    (1, N'Cocinero Central',     'cocinero', @Hash123, 'Cocinero',      1);

DECLARE @IdAdmin   INT = (SELECT IdUsuario FROM Usuario WHERE Usuario = 'admin');
DECLARE @IdCajero  INT = (SELECT IdUsuario FROM Usuario WHERE Usuario = 'cajero');
DECLARE @IdCocinero INT = (SELECT IdUsuario FROM Usuario WHERE Usuario = 'cocinero');

/* ========== CATEGORÍAS ========== */

INSERT INTO Categoria (Nombre, Estado)
VALUES
    (N'Comidas',  1),
    (N'Bebidas',  1),
    (N'Postres',  1),
    (N'Combos',   1);

DECLARE @CatComidas  INT = (SELECT IdCategoria FROM Categoria WHERE Nombre = N'Comidas');
DECLARE @CatBebidas  INT = (SELECT IdCategoria FROM Categoria WHERE Nombre = N'Bebidas');
DECLARE @CatPostres  INT = (SELECT IdCategoria FROM Categoria WHERE Nombre = N'Postres');
DECLARE @CatCombos   INT = (SELECT IdCategoria FROM Categoria WHERE Nombre = N'Combos');

/* ========== PRODUCTOS ========== */

INSERT INTO Producto (IdCategoria, Nombre, Descripcion, Precio, Estado)
VALUES
    (@CatComidas, N'Hamburguesa clásica',  N'Carne, lechuga, tomate y queso',       45.00, 1),
    (@CatComidas, N'Pizza margarita',     N'Mozzarella, tomate y albahaca',         55.00, 1),
    (@CatComidas, N'Pollo a la plancha',  N'Con arroz y ensalada',                 42.00, 1),
    (@CatComidas, N'Ensalada César',      N'Lechuga, crutones, aderezo César',     28.00, 1),
    (@CatComidas, N'Pasta boloñesa',      N'Pasta con salsa de carne',             48.00, 1),
    (@CatBebidas, N'Coca-Cola',           N'Refresco 500 ml',                      12.00, 1),
    (@CatBebidas, N'Agua mineral',        N'Botella 500 ml',                        8.00, 1),
    (@CatBebidas, N'Limonada natural',    N'Limonada recién preparada',            15.00, 1),
    (@CatBebidas, N'Cerveza nacional',    N'Botella 330 ml',                       18.00, 1),
    (@CatPostres, N'Brownie con helado',  N'Brownie tibio con bola de vainilla',   22.00, 1),
    (@CatPostres, N'Flan casero',         N'Flan de caramelo',                     18.00, 1),
    (@CatCombos,  N'Combo hamburguesa',   N'Hamburguesa + papas + gaseosa',        58.00, 1),
    (@CatCombos,  N'Combo familiar',      N'Pizza mediana + 2 gaseosas',           95.00, 1);

/* ========== INVENTARIO ========== */

IF OBJECT_ID(N'dbo.InventarioSucursal', 'U') IS NOT NULL
BEGIN
    INSERT INTO InventarioSucursal (IdSucursal, IdProducto, StockActual, StockMinimo)
    SELECT 1, IdProducto,
           CASE IdProducto % 5 WHEN 0 THEN 3 ELSE 25 END,
           5
    FROM Producto;
END
ELSE
BEGIN
    INSERT INTO Inventario (IdSucursal, IdProducto, StockActual, StockMinimo)
    SELECT 1, IdProducto,
           CASE IdProducto % 5 WHEN 0 THEN 3 ELSE 25 END,
           5
    FROM Producto;
END

/* ========== MESAS (8 mesas, todas ocupadas con cuenta abierta) ========== */

INSERT INTO Mesa (IdSucursal, NumeroMesa, Estado)
VALUES
    (1, 1, 'Ocupada'),
    (1, 2, 'Ocupada'),
    (1, 3, 'Ocupada'),
    (1, 4, 'Ocupada'),
    (1, 5, 'Ocupada'),
    (1, 6, 'Ocupada'),
    (1, 7, 'Ocupada'),
    (1, 8, 'Ocupada');

DECLARE @Ahora DATETIME = GETDATE();

INSERT INTO Cuenta (IdMesa, FechaApertura, FechaCierre, Estado)
SELECT IdMesa, @Ahora, NULL, 'Abierta'
FROM Mesa
WHERE IdSucursal = 1;

/* ========== PEDIDOS DE EJEMPLO (mesas 1, 3 y 5) ========== */

DECLARE @CuentaMesa1 INT = (SELECT c.IdCuenta FROM Cuenta c JOIN Mesa m ON c.IdMesa = m.IdMesa WHERE m.NumeroMesa = 1 AND c.Estado = 'Abierta');
DECLARE @CuentaMesa3 INT = (SELECT c.IdCuenta FROM Cuenta c JOIN Mesa m ON c.IdMesa = m.IdMesa WHERE m.NumeroMesa = 3 AND c.Estado = 'Abierta');
DECLARE @CuentaMesa5 INT = (SELECT c.IdCuenta FROM Cuenta c JOIN Mesa m ON c.IdMesa = m.IdMesa WHERE m.NumeroMesa = 5 AND c.Estado = 'Abierta');

INSERT INTO Pedido (IdCuenta, IdUsuario, NumeroComanda, Fecha, Estado)
VALUES
    (@CuentaMesa1, @IdCajero, 1, DATEADD(MINUTE, -40, @Ahora), 'Entregado'),
    (@CuentaMesa1, @IdCajero, 2, DATEADD(MINUTE, -15, @Ahora), 'Preparacion'),
    (@CuentaMesa3, @IdCajero, 1, DATEADD(MINUTE, -25, @Ahora), 'Pendiente'),
    (@CuentaMesa5, @IdCajero, 1, DATEADD(MINUTE, -10, @Ahora), 'Listo');

DECLARE @Ped1 INT = 1;
DECLARE @Ped2 INT = 2;
DECLARE @Ped3 INT = 3;
DECLARE @Ped4 INT = 4;

INSERT INTO DetallePedido (IdPedido, IdProducto, Cantidad, PrecioUnitario, Notas)
VALUES
    (@Ped1, 1, 2, 45.00, NULL),
    (@Ped1, 6, 2, 12.00, NULL),
    (@Ped2, 2, 1, 55.00, N'Sin cebolla'),
    (@Ped2, 8, 2, 15.00, NULL),
    (@Ped3, 12, 1, 58.00, NULL),
    (@Ped3, 7,  1,  8.00, NULL),
    (@Ped4, 3, 2, 42.00, NULL),
    (@Ped4, 9, 2, 18.00, NULL);

/* ========== HISTORIAL DE PEDIDOS ========== */

INSERT INTO HistorialPedido (IdPedido, EstadoAnterior, EstadoNuevo, Fecha)
VALUES
    (@Ped1, 'Pendiente',   'Preparacion', DATEADD(MINUTE, -35, @Ahora)),
    (@Ped1, 'Preparacion', 'Listo',       DATEADD(MINUTE, -30, @Ahora)),
    (@Ped1, 'Listo',       'Entregado',   DATEADD(MINUTE, -25, @Ahora)),
    (@Ped2, 'Pendiente',   'Preparacion', DATEADD(MINUTE, -12, @Ahora)),
    (@Ped3, 'Pendiente',   'Pendiente',   DATEADD(MINUTE, -25, @Ahora)),
    (@Ped4, 'Pendiente',   'Preparacion', DATEADD(MINUTE,  -8, @Ahora)),
    (@Ped4, 'Preparacion', 'Listo',       DATEADD(MINUTE,  -5, @Ahora));

/* ========== VENTA DE EJEMPLO (cuenta cerrada ayer, mesa 1) ========== */

DECLARE @IdMesa1 INT = (SELECT IdMesa FROM Mesa WHERE NumeroMesa = 1);

INSERT INTO Cuenta (IdMesa, FechaApertura, FechaCierre, Estado)
VALUES (
    @IdMesa1,
    DATEADD(DAY, -1, @Ahora),
    DATEADD(DAY, -1, DATEADD(HOUR, 2, @Ahora)),
    'Pagada');

DECLARE @CuentaCerrada INT = SCOPE_IDENTITY();

INSERT INTO Pedido (IdCuenta, IdUsuario, NumeroComanda, Fecha, Estado)
VALUES (@CuentaCerrada, @IdCajero, 1, DATEADD(DAY, -1, @Ahora), 'Entregado');

DECLARE @PedCerrado INT = SCOPE_IDENTITY();

INSERT INTO DetallePedido (IdPedido, IdProducto, Cantidad, PrecioUnitario, Notas)
VALUES (@PedCerrado, 5, 1, 48.00, NULL), (@PedCerrado, 6, 1, 12.00, NULL);

INSERT INTO Venta (IdCuenta, Total, Propina, MetodoPago, NitCliente, NombreCliente, Fecha)
VALUES (
    @CuentaCerrada,
    72.00,
    8.00,
    'Efectivo',
    NULL,
    N'Cliente walk-in',
    DATEADD(DAY, -1, DATEADD(HOUR, 2, @Ahora)));

/* ========== RESERVAS ========== */

DECLARE @IdMesa4 INT = (SELECT IdMesa FROM Mesa WHERE NumeroMesa = 4);

INSERT INTO Reserva (IdMesa, NombreCliente, Telefono, CantidadPersonas, FechaReserva, Estado)
VALUES
    (@IdMesa4, N'Carlos Mendoza', N'70012345', 4, DATEADD(DAY, 1, @Ahora), 'Activa'),
    ((SELECT IdMesa FROM Mesa WHERE NumeroMesa = 6), N'Ana Torrez', N'70198765', 2, DATEADD(DAY, 2, @Ahora), 'Activa');

/* ========== AUDITORÍA DE PRODUCTOS ========== */

INSERT INTO AuditoriaProducto (IdProducto, IdUsuario, Accion, ValorAnterior, ValorNuevo, Fecha)
VALUES
    (1, @IdAdmin, 'Precio', '40.00', '45.00', DATEADD(DAY, -7, @Ahora)),
    (6, @IdAdmin, 'Estado', 'Inactivo', 'Activo', DATEADD(DAY, -3, @Ahora));

COMMIT TRANSACTION;

PRINT 'SeedDatosPrueba completado.';
PRINT '';
PRINT 'Usuarios (contraseña 123): admin, cajero, cocinero';
PRINT 'Mesas 1-8: cuenta ABIERTA en cada una';
PRINT 'Mesas 1,3,5: pedidos de ejemplo';
PRINT 'Mesas 2,4,6,7: cuenta abierta sin pedidos (ideal para probar app Mesa)';
GO

/* Verificación rápida */
SELECT m.NumeroMesa, m.Estado AS MesaEstado, c.IdCuenta, c.Estado AS CuentaEstado
FROM Mesa m
LEFT JOIN Cuenta c ON c.IdMesa = m.IdMesa AND c.Estado = 'Abierta'
ORDER BY m.NumeroMesa;

SELECT COUNT(*) AS TotalProductos FROM Producto;

IF OBJECT_ID(N'dbo.InventarioSucursal', 'U') IS NOT NULL
    SELECT COUNT(*) AS TotalInventario FROM InventarioSucursal;
ELSE
    SELECT COUNT(*) AS TotalInventario FROM Inventario;
GO
