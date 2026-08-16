-- Base de datos: RestauranteCadena
-- Ejecutar después de crear las tablas Sucursal y Usuario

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

IF NOT EXISTS (SELECT 1 FROM Usuario WHERE Usuario = 'admin')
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
        'Administrador General',
        'admin',
        'A665A45920422F9D417E4867EFDC4FB8A04A1F3FFF1FA07E998E86F7F7A27AE3',
        'Administrador',
        1
    );
END
GO

-- Credenciales: usuario admin / contraseña 123
