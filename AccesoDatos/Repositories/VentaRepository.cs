using AccesoDatos.Entidades;
using AccesoDatos.Factory;
using Microsoft.EntityFrameworkCore;

namespace AccesoDatos.Repositories;

public class VentaRepository
{
    public async Task<List<VentaEntity>>
        ObtenerVentasConDetalleAsync(
            int? idSucursal,
            DateTime desde,
            DateTime hasta)
    {
        using var db =
            DbContextFactory.Crear();

        var query = db.Ventas
            .Include(v => v.Cuenta)
            .ThenInclude(c => c!.Mesa)
            .Where(v =>
                v.Fecha >= desde &&
                v.Fecha <= hasta);

        if (idSucursal.HasValue)
        {
            query = query.Where(v =>
                v.Cuenta!.Mesa!.IdSucursal ==
                idSucursal.Value);
        }

        return await query
            .OrderByDescending(v => v.Fecha)
            .ToListAsync();
    }
}
