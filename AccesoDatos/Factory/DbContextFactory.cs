using AccesoDatos.Config;
using AccesoDatos.Context;
using Microsoft.EntityFrameworkCore;

namespace AccesoDatos.Factory;

public static class DbContextFactory
{
    public static RestauranteDbContext Crear()
    {
        var options =
            new DbContextOptionsBuilder<RestauranteDbContext>()
                .UseSqlServer(DatabaseConfig.CadenaConexion)
                .Options;

        return new RestauranteDbContext(options);
    }
}
