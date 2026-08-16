using AccesoDatos.Entidades;
using AccesoDatos.Factory;
using Microsoft.EntityFrameworkCore;

namespace AccesoDatos.Repositories;

public class CategoriaRepository
{
    public async Task<List<CategoriaEntity>>
        ObtenerTodosAsync()
    {
        using var db =
            DbContextFactory.Crear();

        return await db.Categorias
            .Where(x => x.Estado)
            .OrderBy(x => x.Nombre)
            .ToListAsync();
    }

    public async Task<List<CategoriaEntity>>
        ObtenerTodosAdminAsync()
    {
        using var db =
            DbContextFactory.Crear();

        return await db.Categorias
            .OrderBy(x => x.Nombre)
            .ToListAsync();
    }

    public async Task CrearAsync(
        CategoriaEntity categoria)
    {
        using var db =
            DbContextFactory.Crear();

        db.Categorias.Add(categoria);
        await db.SaveChangesAsync();
    }

    public async Task EditarAsync(
        CategoriaEntity categoria)
    {
        using var db =
            DbContextFactory.Crear();

        db.Categorias.Update(categoria);
        await db.SaveChangesAsync();
    }

    public async Task EliminarAsync(
        int idCategoria)
    {
        using var db =
            DbContextFactory.Crear();

        var categoria =
            await db.Categorias
                .FirstAsync(x =>
                    x.IdCategoria ==
                    idCategoria);

        categoria.Estado = false;
        await db.SaveChangesAsync();
    }
}
