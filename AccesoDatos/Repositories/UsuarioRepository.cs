using AccesoDatos.Entidades;
using AccesoDatos.Factory;
using Microsoft.EntityFrameworkCore;

namespace AccesoDatos.Repositories;

public class UsuarioRepository
{
    public async Task<UsuarioEntity?>
        ObtenerPorUsuario(string usuario)
    {
        using var db =
            DbContextFactory.Crear();

        return await db.Usuarios
            .FirstOrDefaultAsync(
                x =>
                    x.Usuario == usuario &&
                    x.Estado);
    }

    public async Task<UsuarioEntity?>
        ObtenerPorIdAsync(int idUsuario)
    {
        using var db =
            DbContextFactory.Crear();

        return await db.Usuarios
            .FirstOrDefaultAsync(x =>
                x.IdUsuario == idUsuario);
    }

    public async Task<List<UsuarioEntity>>
        ObtenerTodosAsync()
    {
        using var db =
            DbContextFactory.Crear();

        return await db.Usuarios
            .Include(x => x.Sucursal)
            .OrderBy(x => x.Nombre)
            .ToListAsync();
    }

    public async Task CrearAsync(
        UsuarioEntity usuario)
    {
        using var db =
            DbContextFactory.Crear();

        db.Usuarios.Add(usuario);
        await db.SaveChangesAsync();
    }

    public async Task EditarAsync(
        UsuarioEntity usuario)
    {
        using var db =
            DbContextFactory.Crear();

        db.Usuarios.Update(usuario);
        await db.SaveChangesAsync();
    }

    public async Task EliminarAsync(
        int idUsuario)
    {
        using var db =
            DbContextFactory.Crear();

        var usuario =
            await db.Usuarios
                .FirstAsync(x =>
                    x.IdUsuario ==
                    idUsuario);

        usuario.Estado = false;
        await db.SaveChangesAsync();
    }
}
