using AccesoDatos.Entidades;
using AccesoDatos.Factory;
using Microsoft.EntityFrameworkCore;

namespace AccesoDatos.Repositories;

public class MesaRepository
{
    public async Task<List<MesaEntity>>
        ObtenerPorSucursalAsync(
            int idSucursal)
    {
        using var db =
            DbContextFactory.Crear();

        return await db.Mesas
            .Where(x =>
                x.IdSucursal == idSucursal)
            .OrderBy(x =>
                x.NumeroMesa)
            .ToListAsync();
    }

    public async Task<(bool Exito, string Mensaje)>
        CrearAsync(MesaEntity mesa)
    {
        using var db =
            DbContextFactory.Crear();

        var existe = await db.Mesas
            .AnyAsync(x =>
                x.IdSucursal == mesa.IdSucursal &&
                x.NumeroMesa == mesa.NumeroMesa);

        if (existe)
            return (false,
                $"La mesa {mesa.NumeroMesa} ya existe en esta sucursal.");

        db.Mesas.Add(mesa);
        await db.SaveChangesAsync();

        return (true, string.Empty);
    }

    public async Task<(bool Exito, string Mensaje)>
        EliminarAsync(int idMesa)
    {
        using var db =
            DbContextFactory.Crear();

        var mesa = await db.Mesas
            .FirstOrDefaultAsync(x =>
                x.IdMesa == idMesa);

        if (mesa == null)
            return (false, "Mesa no encontrada.");

        var tieneCuentaAbierta =
            await db.Cuentas.AnyAsync(c =>
                c.IdMesa == idMesa &&
                c.Estado == "Abierta");

        if (tieneCuentaAbierta)
            return (false,
                "No se puede eliminar una mesa con una cuenta abierta.");

        db.Mesas.Remove(mesa);
        await db.SaveChangesAsync();

        return (true, string.Empty);
    }
}

