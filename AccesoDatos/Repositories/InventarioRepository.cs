using AccesoDatos.Entidades;
using AccesoDatos.Factory;
using Microsoft.EntityFrameworkCore;

namespace AccesoDatos.Repositories;

public class InventarioRepository
{
    public async Task<List<InventarioEntity>>
        ObtenerPorSucursalAsync(
            int idSucursal)
    {
        using var db =
            DbContextFactory.Crear();

        return await db.Inventarios
            .Include(x => x.Producto)
            .Include(x => x.Sucursal)
            .Where(x =>
                x.IdSucursal == idSucursal)
            .OrderBy(x =>
                x.Producto!.Nombre)
            .ToListAsync();
    }

    public async Task CrearAsync(
        InventarioEntity inventario)
    {
        using var db =
            DbContextFactory.Crear();

        db.Inventarios.Add(inventario);
        await db.SaveChangesAsync();
    }

    public async Task EditarAsync(
        InventarioEntity inventario)
    {
        using var db =
            DbContextFactory.Crear();

        db.Inventarios.Update(inventario);
        await db.SaveChangesAsync();
    }
}
