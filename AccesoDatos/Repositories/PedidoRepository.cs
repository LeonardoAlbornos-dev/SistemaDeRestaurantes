using AccesoDatos.Entidades;
using AccesoDatos.Factory;
using BibliotecaCompartida.DTOs;
using Microsoft.EntityFrameworkCore;

namespace AccesoDatos.Repositories;

public class PedidoRepository
{
    public async Task<int>
        CrearPedidoAsync(
            CrearPedidoRequest request)
    {
        using var db =
            DbContextFactory.Crear();

        var ultimaComanda =
            await db.Pedidos
                .Where(x =>
                    x.IdCuenta ==
                    request.IdCuenta)
                .MaxAsync(x =>
                    (int?)x.NumeroComanda);

        var numeroComanda =
            (ultimaComanda ?? 0) + 1;

        var pedido =
            new PedidoEntity
            {
                IdCuenta =
                    request.IdCuenta,

                IdUsuario =
                    request.IdUsuario,

                NumeroComanda =
                    numeroComanda,

                Estado =
                    "Pendiente",

                Fecha =
                    DateTime.Now
            };

        db.Pedidos.Add(pedido);

        await db.SaveChangesAsync();

        foreach (var item in request.Detalles)
        {
            var producto = await db.Productos
                .FirstOrDefaultAsync(x =>
                    x.IdProducto == item.IdProducto &&
                    x.Estado);

            if (producto == null)
                throw new InvalidOperationException(
                    $"El producto {item.IdProducto} no existe o no está disponible.");

            db.DetallePedidos.Add(
                new DetallePedidoEntity
                {
                    IdPedido =
                        pedido.IdPedido,

                    IdProducto =
                        item.IdProducto,

                    Cantidad =
                        item.Cantidad,

                    PrecioUnitario =
                        producto.Precio,

                    Notas =
                        item.Notas
                });
        }

        await db.SaveChangesAsync();

        return pedido.IdPedido;
    }

    public async Task<PedidoCocinaDTO>
        ObtenerPedidoCocinaAsync(
            int idPedido)
    {
        using var db =
            DbContextFactory.Crear();

        var pedido =
            await db.Pedidos
                .Include(x => x.Cuenta)
                    .ThenInclude(x => x!.Mesa)
                .Include(x => x.Detalles)
                    .ThenInclude(x => x.Producto)
                .FirstAsync(x =>
                    x.IdPedido == idPedido);

        return new PedidoCocinaDTO
        {
            IdPedido = pedido.IdPedido,
            NumeroComanda =
                pedido.NumeroComanda,
            IdCuenta =
                pedido.IdCuenta,
            NumeroMesa =
                pedido.Cuenta!.Mesa!.NumeroMesa,

            Estado = pedido.Estado,

            Productos =
                pedido.Detalles
                    .Select(d =>
                        new DetallePedidoCocinaDTO
                        {
                            Producto =
                                d.Producto!.Nombre,

                            Cantidad =
                                d.Cantidad,

                            Notas =
                                d.Notas
                        })
                    .ToList()
        };
    }

    public async Task CambiarEstadoAsync(
        int idPedido,
        string estadoNuevo)
    {
        using var db =
            DbContextFactory.Crear();

        var pedido =
            await db.Pedidos
                .FirstAsync(x =>
                    x.IdPedido == idPedido);

        var estadoAnterior =
            pedido.Estado;

        pedido.Estado =
            estadoNuevo;

        db.HistorialPedidos.Add(
            new HistorialPedidoEntity
            {
                IdPedido =
                    idPedido,

                EstadoAnterior =
                    estadoAnterior,

                EstadoNuevo =
                    estadoNuevo,

                Fecha =
                    DateTime.Now
            });

        await db.SaveChangesAsync();
    }

    public async Task<List<PedidoCocinaDTO>>
        ObtenerPedidosActivosCocinaAsync(
            int idSucursal)
    {
        using var db = DbContextFactory.Crear();

        var estadosActivos = new[]
        {
            "Pendiente",
            "Preparacion",
            "Listo"
        };

        var pedidos = await db.Pedidos
            .Include(x => x.Cuenta)
                .ThenInclude(c => c!.Mesa)
            .Include(x => x.Detalles)
                .ThenInclude(d => d.Producto)
            .Where(x =>
                x.Cuenta!.Mesa!.IdSucursal == idSucursal &&
                estadosActivos.Contains(x.Estado))
            .OrderBy(x => x.Fecha)
            .ToListAsync();

        return pedidos.Select(pedido => new PedidoCocinaDTO
        {
            IdPedido = pedido.IdPedido,
            NumeroComanda = pedido.NumeroComanda,
            IdCuenta = pedido.IdCuenta,
            NumeroMesa = pedido.Cuenta!.Mesa!.NumeroMesa,
            Estado = pedido.Estado,
            Productos = pedido.Detalles
                .Select(d => new DetallePedidoCocinaDTO
                {
                    Producto = d.Producto!.Nombre,
                    Cantidad = d.Cantidad,
                    Notas = d.Notas
                })
                .ToList()
        }).ToList();
    }
}
