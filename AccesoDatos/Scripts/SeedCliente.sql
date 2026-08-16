USE RestauranteCadena;
GO

IF NOT EXISTS (SELECT 1 FROM Usuario WHERE Usuario = 'cliente')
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
        'Cliente Mesa',
        'cliente',
        'A665A45920422F9D417E4867EFDC4FB8A04A1F3FFF1FA07E998E86F7F7A27AE3',
        'Cliente',
        1
    );
END
GO

-- Credenciales: usuario cliente / contraseña 123
