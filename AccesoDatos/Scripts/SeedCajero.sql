-- Base de datos: RestauranteCadena
-- Usuario cajero para probar CajeroWPF

USE RestauranteCadena;
GO

IF NOT EXISTS (SELECT 1 FROM Sucursal WHERE IdSucursal = 1)
BEGIN
    SET IDENTITY_INSERT Sucursal ON;

    INSERT INTO Sucursal (IdSucursal, Nombre, Direccion, Telefono, Estado)
    VALUES (1, 'Sucursal Central', 'La Paz', '77777777', 1);

    SET IDENTITY_INSERT Sucursal OFF;
END
GO

IF NOT EXISTS (SELECT 1 FROM Usuario WHERE Usuario = 'cajero')
BEGIN
    INSERT INTO Usuario
    (
        IdSucursal,
        Nombre,
        Usuario,
        PasswordHash,
        Rol,
        Estado
    )
    VALUES
    (
        1,
        'Cajero Central',
        'cajero',
        'A665A45920422F9D417E4867EFDC4FB8A04A1F3FFF1FA07E998E86F7F7A27AE3',
        'Cajero',
        1
    );
END
GO

-- Credenciales: usuario cajero / contraseña 123

-- Mesas de ejemplo (opcional, sucursal 1)
IF NOT EXISTS (SELECT 1 FROM Mesa WHERE IdSucursal = 1)
BEGIN
    INSERT INTO Mesa (IdSucursal, NumeroMesa, Estado)
    VALUES
        (1, 1, 'Libre'),
        (1, 2, 'Libre'),
        (1, 3, 'Libre'),
        (1, 4, 'Libre');
END
GO
