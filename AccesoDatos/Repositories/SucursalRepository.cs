using AccesoDatos.Entidades;
using AccesoDatos.Factory;
using Microsoft.EntityFrameworkCore;

namespace AccesoDatos.Repositories;

public class SucursalRepository
{
    public async Task<List<SucursalEntity>>
        ObtenerTodasAsync()
    {
        using var db =
            DbContextFactory.Crear();

        return await db.Sucursales
            .Where(x => x.Estado)
            .OrderBy(x => x.Nombre)
            .ToListAsync();
    }

    public async Task<SucursalEntity?>
        ObtenerPorIdAsync(int idSucursal)
    {
        using var db =
            DbContextFactory.Crear();

        return await db.Sucursales
            .FirstOrDefaultAsync(x =>
                x.IdSucursal == idSucursal);
    }

    public async Task<int> CrearAsync(
        SucursalEntity sucursal)
    {
        using var db =
            DbContextFactory.Crear();

        db.Sucursales.Add(sucursal);
        await db.SaveChangesAsync();

        return sucursal.IdSucursal;
    }

    public async Task EditarAsync(
        SucursalEntity sucursal)
    {
        using var db =
            DbContextFactory.Crear();

        var existente = await db.Sucursales
            .FirstAsync(x =>
                x.IdSucursal ==
                sucursal.IdSucursal);

        existente.Nombre = sucursal.Nombre;
        existente.Direccion = sucursal.Direccion;
        existente.Telefono = sucursal.Telefono;

        await db.SaveChangesAsync();
    }

    public async Task<int> ContarMesasAsync(
        int idSucursal)
    {
        using var db =
            DbContextFactory.Crear();

        return await db.Mesas
            .CountAsync(x =>
                x.IdSucursal == idSucursal);
    }

    public async Task<int> ContarUsuariosPorRolAsync(
        int idSucursal, string rol)
    {
        using var db =
            DbContextFactory.Crear();

        return await db.Usuarios
            .CountAsync(x =>
                x.IdSucursal == idSucursal &&
                x.Rol == rol &&
                x.Estado);
    }
}
