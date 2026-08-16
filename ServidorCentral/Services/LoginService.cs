using AccesoDatos.Repositories;
using BibliotecaCompartida.DTOs;
using BibliotecaCompartida.Utils;

namespace ServidorCentral.Services;

public class LoginService
{
    private readonly UsuarioRepository _repo =
        new();

    public async Task<LoginResponse>
        Login(LoginRequest request)
    {
        var usuario =
            await _repo.ObtenerPorUsuario(
                request.Usuario);

        if (usuario == null)
        {
            return new LoginResponse
            {
                Exito = false,
                Mensaje = "Usuario no existe"
            };
        }

        var hash =
            HashHelper.GenerarHash(
                request.Password);

        if (usuario.PasswordHash != hash)
        {
            return new LoginResponse
            {
                Exito = false,
                Mensaje = "Contraseña incorrecta"
            };
        }

        return new LoginResponse
        {
            Exito = true,
            IdUsuario = usuario.IdUsuario,
            IdSucursal = usuario.IdSucursal,
            Nombre = usuario.Nombre,
            Rol = usuario.Rol
        };
    }
}
