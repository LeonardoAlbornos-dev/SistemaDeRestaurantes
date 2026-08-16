using AccesoDatos.Entidades;
using AccesoDatos.Repositories;
using BibliotecaCompartida.DTOs;

namespace ServidorCentral.Services;

public class InventarioService
{
    private readonly InventarioRepository
        _repo = new();

    public async Task<List<InventarioDTO>>
        ObtenerPorSucursalAsync(
            int idSucursal)
    {
        var items =
            await _repo
                .ObtenerPorSucursalAsync(
                    idSucursal);

        return items
            .Select(x =>
                new InventarioDTO
                {
                    IdInventario =
                        x.IdInventario,
                    IdSucursal =
                        x.IdSucursal,
                    IdProducto =
                        x.IdProducto,
                    StockActual =
                        x.StockActual,
                    StockMinimo =
                        x.StockMinimo,
                    NombreProducto =
                        x.Producto?.Nombre ?? "",
                    NombreSucursal =
                        x.Sucursal?.Nombre ?? ""
                })
            .ToList();
    }

    public async Task CrearAsync(
        InventarioDTO dto)
    {
        await _repo.CrearAsync(
            new InventarioEntity
            {
                IdSucursal = dto.IdSucursal,
                IdProducto = dto.IdProducto,
                StockActual = dto.StockActual,
                StockMinimo = dto.StockMinimo
            });
    }

    public async Task EditarAsync(
        InventarioDTO dto)
    {
        await _repo.EditarAsync(
            new InventarioEntity
            {
                IdInventario =
                    dto.IdInventario,
                IdSucursal =
                    dto.IdSucursal,
                IdProducto =
                    dto.IdProducto,
                StockActual =
                    dto.StockActual,
                StockMinimo =
                    dto.StockMinimo
            });
    }
}
