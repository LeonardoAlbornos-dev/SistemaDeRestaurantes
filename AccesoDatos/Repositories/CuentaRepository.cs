using AccesoDatos.Entidades;
using AccesoDatos.Factory;
using BibliotecaCompartida.DTOs;
using Microsoft.EntityFrameworkCore;

namespace AccesoDatos.Repositories;

public class CuentaRepository
{
    public async Task<int>
        AbrirCuentaAsync(int idMesa)
    {
        using var db =
            DbContextFactory.Crear();

        var existe =
            await db.Cuentas.AnyAsync(
                x =>
                    x.IdMesa == idMesa &&
                    x.Estado == "Abierta");

        if (existe)
            return -1;

        var mesa =
            await db.Mesas
                .FirstAsync(
                    x => x.IdMesa == idMesa);

        if (mesa.Estado != "Libre")
            mesa.Estado = "Libre";

        var cuenta =
            new CuentaEntity
            {
                IdMesa = idMesa,
                FechaApertura = DateTime.Now,
                Estado = "Abierta"
            };

        db.Cuentas.Add(cuenta);

        mesa.Estado = "Ocupada";

        await db.SaveChangesAsync();

        return cuenta.IdCuenta;
    }

    public async Task<Dictionary<int, int>>
        ObtenerCuentasAbiertasPorMesasAsync(
            IEnumerable<int> idMesas)
    {
        using var db = DbContextFactory.Crear();

        var ids = idMesas.ToList();

        return await db.Cuentas
            .Where(c =>
                ids.Contains(c.IdMesa) &&
                c.Estado == "Abierta")
            .ToDictionaryAsync(
                c => c.IdMesa,
                c => c.IdCuenta);
    }

    public async Task<CuentaDetalleDTO?>
        ObtenerCuentaAbiertaPorMesaAsync(
            int idSucursal,
            int numeroMesa)
    {
        using var db = DbContextFactory.Crear();

        var cuenta = await db.Cuentas
            .Include(c => c.Mesa)
            .FirstOrDefaultAsync(c =>
                c.Estado == "Abierta" &&
                c.Mesa!.IdSucursal == idSucursal &&
                c.Mesa.NumeroMesa == numeroMesa);

        if (cuenta == null)
            return null;

        return await ObtenerCuentaAsync(cuenta.IdCuenta);
    }

    public async Task<CuentaDetalleDTO>
        ObtenerCuentaAsync(int idCuenta)
    {
        using var db =
            DbContextFactory.Crear();

        var cuenta =
            await db.Cuentas
                .Include(c => c.Mesa)
                .FirstAsync(x =>
                    x.IdCuenta == idCuenta);

        var items =
            await db.DetallePedidos
                .Include(x => x.Producto)
                .Include(x => x.Pedido)
                .Where(x =>
                    x.Pedido!.IdCuenta ==
                    idCuenta)
                .ToListAsync();

        var detalle =
            items.Select(x =>
                new ItemCuentaDTO
                {
                    Producto =
                        x.Producto!.Nombre,

                    Cantidad =
                        x.Cantidad,

                    PrecioUnitario =
                        x.PrecioUnitario,

                    Total =
                        x.Cantidad *
                        x.PrecioUnitario
                })
                .ToList();

        var subtotal =
            detalle.Sum(x => x.Total);

        return new CuentaDetalleDTO
        {
            IdCuenta = idCuenta,
            NumeroMesa =
                cuenta.Mesa!.NumeroMesa,
            Items = detalle,
            SubTotal = subtotal,
            Total = subtotal
        };
    }

    public async Task<int>
        CerrarCuentaAsync(
            CerrarCuentaRequest request)
    {
        using var db =
            DbContextFactory.Crear();

        using var trx =
            await db.Database
                .BeginTransactionAsync();

        var cuenta =
            await db.Cuentas
                .Include(x => x.Mesa)
                .FirstAsync(x =>
                    x.IdCuenta ==
                    request.IdCuenta);

        var detalles =
            await db.DetallePedidos
                .Include(x => x.Pedido)
                .Where(x =>
                    x.Pedido!.IdCuenta ==
                    request.IdCuenta)
                .ToListAsync();

        var subtotal =
            detalles.Sum(x =>
                x.Cantidad *
                x.PrecioUnitario);

        var total =
            subtotal +
            request.Propina;

        var venta =
            new VentaEntity
            {
                IdCuenta =
                    request.IdCuenta,

                Total =
                    total,

                Propina =
                    request.Propina,

                MetodoPago =
                    request.MetodoPago,

                NitCliente =
                    request.NitCliente,

                NombreCliente =
                    request.NombreCliente,

                Fecha =
                    DateTime.Now
            };

        db.Ventas.Add(venta);

        cuenta.Estado =
            "Pagada";

        cuenta.FechaCierre =
            DateTime.Now;

        cuenta.Mesa!.Estado =
            "Libre";

        await db.SaveChangesAsync();

        await trx.CommitAsync();

        return venta.IdVenta;
    }
}
