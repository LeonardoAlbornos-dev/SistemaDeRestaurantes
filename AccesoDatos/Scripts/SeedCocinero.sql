USE RestauranteCadena;
GO

IF NOT EXISTS (SELECT 1 FROM Usuario WHERE Usuario = 'cocinero')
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
        'Cocinero Central',
        'cocinero',
        'A665A45920422F9D417E4867EFDC4FB8A04A1F3FFF1FA07E998E86F7F7A27AE3',
        'Cocinero',
        1
    );
END
GO

-- Credenciales: usuario cocinero / contraseña 123
