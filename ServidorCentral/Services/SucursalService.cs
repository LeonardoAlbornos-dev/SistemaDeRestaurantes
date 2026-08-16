using AccesoDatos.Entidades;
using AccesoDatos.Repositories;
using BibliotecaCompartida.DTOs;

namespace ServidorCentral.Services;

public class SucursalService
{
    private readonly SucursalRepository _repo = new();
    private readonly MesaRepository _mesaRepo = new();
    private readonly UsuarioRepository _usuarioRepo = new();

    public async Task<List<SucursalDTO>>
        ObtenerTodasAsync()
    {
        var sucursales =
            await _repo.ObtenerTodasAsync();

        var lista = new List<SucursalDTO>();

        foreach (var s in sucursales)
        {
            lista.Add(new SucursalDTO
            {
                IdSucursal = s.IdSucursal,
                Nombre = s.Nombre,
                Direccion = s.Direccion,
                Telefono = s.Telefono,
                Estado = s.Estado,
                CantidadMesas =
                    await _repo.ContarMesasAsync(
                        s.IdSucursal),
                CantidadCajeros =
                    await _repo.ContarUsuariosPorRolAsync(
                        s.IdSucursal, "Cajero"),
                CantidadCocineros =
                    await _repo.ContarUsuariosPorRolAsync(
                        s.IdSucursal, "Cocinero")
            });
        }

        return lista;
    }

    public async Task<DetalleSucursalDTO?>
        ObtenerDetalleAsync(int idSucursal)
    {
        var sucursal =
            await _repo.ObtenerPorIdAsync(
                idSucursal);

        if (sucursal == null)
            return null;

        var todos =
            await _usuarioRepo.ObtenerTodosAsync();

        var mesas =
            await _mesaRepo
                .ObtenerPorSucursalAsync(
                    idSucursal);

        var cajeros = todos
            .Where(u =>
                u.IdSucursal == idSucursal &&
                u.Rol == "Cajero" &&
                u.Estado)
            .Select(u => new UsuarioDTO
            {
                IdUsuario = u.IdUsuario,
                Nombre = u.Nombre,
                Usuario = u.Usuario,
                Rol = u.Rol,
                IdSucursal = u.IdSucursal,
                Estado = u.Estado,
                NombreSucursal =
                    sucursal.Nombre
            }).ToList();

        var cocineros = todos
            .Where(u =>
                u.IdSucursal == idSucursal &&
                u.Rol == "Cocinero" &&
                u.Estado)
            .Select(u => new UsuarioDTO
            {
                IdUsuario = u.IdUsuario,
                Nombre = u.Nombre,
                Usuario = u.Usuario,
                Rol = u.Rol,
                IdSucursal = u.IdSucursal,
                Estado = u.Estado,
                NombreSucursal =
                    sucursal.Nombre
            }).ToList();

        return new DetalleSucursalDTO
        {
            IdSucursal = sucursal.IdSucursal,
            Nombre = sucursal.Nombre,
            Direccion = sucursal.Direccion,
            Telefono = sucursal.Telefono,
            Mesas = mesas.Select(m =>
                new MesaDTO
                {
                    IdMesa = m.IdMesa,
                    NumeroMesa = m.NumeroMesa,
                    Estado = m.Estado
                }).ToList(),
            Cajeros = cajeros,
            Cocineros = cocineros
        };
    }

    public async Task<(bool Exito, string Mensaje, int IdSucursal)>
        CrearAsync(CrearSucursalRequest request)
    {
        var id = await _repo.CrearAsync(
            new SucursalEntity
            {
                Nombre = request.Nombre,
                Direccion = request.Direccion,
                Telefono = request.Telefono,
                Estado = true
            });

        return (true, string.Empty, id);
    }

    public async Task<bool> EditarAsync(
        CrearSucursalRequest request)
    {
        var existente =
            await _repo.ObtenerPorIdAsync(
                request.IdSucursal);

        if (existente == null)
            return false;

        existente.Nombre = request.Nombre;
        existente.Direccion = request.Direccion;
        existente.Telefono = request.Telefono;

        await _repo.EditarAsync(existente);
        return true;
    }
}
