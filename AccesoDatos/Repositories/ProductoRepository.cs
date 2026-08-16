using AccesoDatos.Entidades;
using AccesoDatos.Factory;
using Microsoft.EntityFrameworkCore;

namespace AccesoDatos.Repositories;

public class ProductoRepository
{
    public async Task<List<ProductoEntity>>
        ObtenerTodosAsync()
    {
        using var db =
            DbContextFactory.Crear();

        return await db.Productos
            .Where(x => x.Estado)
            .OrderBy(x => x.Nombre)
            .ToListAsync();
    }

    public async Task<List<ProductoEntity>>
        ObtenerTodosAdminAsync()
    {
        using var db =
            DbContextFactory.Crear();

        return await db.Productos
            .OrderBy(x => x.Nombre)
            .ToListAsync();
    }

    public async Task CrearAsync(
        ProductoEntity producto,
        int idUsuario)
    {
        using var db =
            DbContextFactory.Crear();

        db.Productos.Add(producto);
        await db.SaveChangesAsync();

        db.AuditoriaProductos.Add(
            new AuditoriaProductoEntity
            {
                IdProducto = producto.IdProducto,
                IdUsuario = idUsuario,
                Accion = "CREAR",
                ValorAnterior = string.Empty,
                ValorNuevo = producto.Precio.ToString(),
                Fecha = DateTime.Now
            });

        await db.SaveChangesAsync();
    }

    public async Task EditarAsync(
        ProductoEntity producto,
        int idUsuario)
    {
        using var db =
            DbContextFactory.Crear();

        var anterior =
            await db.Productos
                .AsNoTracking()
                .FirstAsync(x =>
                    x.IdProducto ==
                    producto.IdProducto);

        db.Productos.Update(producto);

        if (anterior.Precio != producto.Precio)
        {
            db.AuditoriaProductos.Add(
                new AuditoriaProductoEntity
                {
                    IdProducto =
                        producto.IdProducto,
                    IdUsuario = idUsuario,
                    Accion = "MODIFICAR",
                    ValorAnterior =
                        anterior.Precio.ToString(),
                    ValorNuevo =
                        producto.Precio.ToString(),
                    Fecha = DateTime.Now
                });
        }

        await db.SaveChangesAsync();
    }

    public async Task EliminarAsync(
        int idProducto,
        int idUsuario)
    {
        using var db =
            DbContextFactory.Crear();

        var producto =
            await db.Productos
                .FirstAsync(x =>
                    x.IdProducto ==
                    idProducto);

        producto.Estado = false;

        db.AuditoriaProductos.Add(
            new AuditoriaProductoEntity
            {
                IdProducto = idProducto,
                IdUsuario = idUsuario,
                Accion = "ELIMINAR",
                ValorAnterior = "Activo",
                ValorNuevo = "Inactivo",
                Fecha = DateTime.Now
            });

        await db.SaveChangesAsync();
    }
}
