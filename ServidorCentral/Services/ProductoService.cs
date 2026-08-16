using AccesoDatos.Entidades;
using AccesoDatos.Repositories;
using BibliotecaCompartida.DTOs;

namespace ServidorCentral.Services;

public class ProductoService
{
    private readonly ProductoRepository
        _repo = new();

    private readonly CategoriaRepository
        _categoriaRepo = new();

    public async Task<List<ProductoDTO>>
        ObtenerTodosAsync()
    {
        var productos =
            await _repo.ObtenerTodosAsync();

        var categorias =
            await _categoriaRepo
                .ObtenerTodosAsync();

        return productos
            .Select(p =>
            {
                var dto = MapToDto(p);
                dto.NombreCategoria =
                    categorias
                        .FirstOrDefault(c =>
                            c.IdCategoria ==
                            p.IdCategoria)
                        ?.Nombre ?? "";
                return dto;
            })
            .ToList();
    }

    public async Task<List<ProductoDTO>>
        ObtenerTodosAdminAsync()
    {
        var productos =
            await _repo
                .ObtenerTodosAdminAsync();

        var categorias =
            await _categoriaRepo
                .ObtenerTodosAdminAsync();

        return productos
            .Select(p =>
            {
                var dto = MapToDto(p);
                dto.NombreCategoria =
                    categorias
                        .FirstOrDefault(c =>
                            c.IdCategoria ==
                            p.IdCategoria)
                        ?.Nombre ?? "";
                return dto;
            })
            .ToList();
    }

    public async Task CrearAsync(
        ProductoDTO dto,
        int idUsuario)
    {
        await _repo.CrearAsync(
            MapToEntity(dto),
            idUsuario);
    }

    public async Task EditarAsync(
        ProductoDTO dto,
        int idUsuario)
    {
        await _repo.EditarAsync(
            MapToEntity(dto),
            idUsuario);
    }

    public async Task EliminarAsync(
        int idProducto,
        int idUsuario)
    {
        await _repo.EliminarAsync(
            idProducto,
            idUsuario);
    }

    private static ProductoDTO MapToDto(
        ProductoEntity x) =>
        new()
        {
            IdProducto = x.IdProducto,
            IdCategoria = x.IdCategoria,
            Nombre = x.Nombre,
            Descripcion = x.Descripcion ?? "",
            Precio = x.Precio,
            Estado = x.Estado
        };

    private static ProductoEntity MapToEntity(
        ProductoDTO dto) =>
        new()
        {
            IdProducto = dto.IdProducto,
            IdCategoria = dto.IdCategoria,
            Nombre = dto.Nombre,
            Descripcion = dto.Descripcion,
            Precio = dto.Precio,
            Estado = dto.Estado
        };
}
