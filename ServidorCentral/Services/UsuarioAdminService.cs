using AccesoDatos.Repositories;
using BibliotecaCompartida.DTOs;
using BibliotecaCompartida.Utils;

namespace ServidorCentral.Services;

public class UsuarioAdminService
{
    private readonly UsuarioRepository
        _repo = new();

    public async Task<List<UsuarioDTO>>
        ObtenerTodosAsync()
    {
        var usuarios =
            await _repo.ObtenerTodosAsync();

        return usuarios
            .Select(x =>
                new UsuarioDTO
                {
                    IdUsuario = x.IdUsuario,
                    IdSucursal = x.IdSucursal,
                    Nombre = x.Nombre,
                    Usuario = x.Usuario,
                    Rol = x.Rol,
                    Estado = x.Estado,
                    NombreSucursal =
                        x.Sucursal?.Nombre ?? ""
                })
            .ToList();
    }

    public async Task CrearAsync(
        UsuarioDTO dto)
    {
        await _repo.CrearAsync(
            new AccesoDatos.Entidades.UsuarioEntity
            {
                IdSucursal = dto.IdSucursal,
                Nombre = dto.Nombre,
                Usuario = dto.Usuario,
                PasswordHash =
                    HashHelper.GenerarHash(
                        dto.Password),
                Rol = dto.Rol,
                Estado = true
            });
    }

    public async Task EditarAsync(
        UsuarioDTO dto)
    {
        var usuario =
            await _repo
                .ObtenerPorIdAsync(
                    dto.IdUsuario);

        if (usuario == null)
            return;

        usuario.Nombre = dto.Nombre;
        usuario.Usuario = dto.Usuario;
        usuario.Rol = dto.Rol;
        usuario.IdSucursal = dto.IdSucursal;
        usuario.Estado = dto.Estado;

        if (!string.IsNullOrWhiteSpace(
                dto.Password))
        {
            usuario.PasswordHash =
                HashHelper.GenerarHash(
                    dto.Password);
        }

        await _repo.EditarAsync(usuario);
    }

    public async Task EliminarAsync(
        int idUsuario)
    {
        await _repo.EliminarAsync(idUsuario);
    }
}
