using AccesoDatos.Entidades;
using AccesoDatos.Repositories;
using BibliotecaCompartida.DTOs;

namespace ServidorCentral.Services;

public class CategoriaService
{
    private readonly CategoriaRepository
        _repo = new();

    public async Task<List<CategoriaDTO>>
        ObtenerTodosAsync()
    {
        var items =
            await _repo.ObtenerTodosAdminAsync();

        return items
            .Select(x =>
                new CategoriaDTO
                {
                    IdCategoria = x.IdCategoria,
                    Nombre = x.Nombre,
                    Estado = x.Estado
                })
            .ToList();
    }

    public async Task CrearAsync(
        CategoriaDTO dto)
    {
        await _repo.CrearAsync(
            new CategoriaEntity
            {
                Nombre = dto.Nombre,
                Estado = true
            });
    }

    public async Task EditarAsync(
        CategoriaDTO dto)
    {
        await _repo.EditarAsync(
            new CategoriaEntity
            {
                IdCategoria = dto.IdCategoria,
                Nombre = dto.Nombre,
                Estado = dto.Estado
            });
    }

    public async Task EliminarAsync(
        int idCategoria)
    {
        await _repo.EliminarAsync(idCategoria);
    }
}
