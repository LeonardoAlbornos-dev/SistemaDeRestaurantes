using System.Text.Json;
using BibliotecaCompartida.DTOs;
using BibliotecaCompartida.Network;
using ServidorCentral.Network;
using ServidorCentral.Services;

namespace ServidorCentral.Handlers;

public static class UsuarioAdminHandler
{
    public static async Task ObtenerUsuarios(
        ClienteConectado cliente,
        MensajeSocket mensaje)
    {
        var usuarios =
            await new UsuarioAdminService()
                .ObtenerTodosAsync();

        await Enviar(
            cliente,
            TiposMensaje.OBTENER_USUARIOS,
            usuarios);
    }

    public static async Task CrearUsuario(
        ClienteConectado cliente,
        MensajeSocket mensaje)
    {
        var dto =
            JsonSerializer
                .Deserialize<UsuarioDTO>(
                    mensaje.Datos);

        if (dto == null)
            return;

        await new UsuarioAdminService()
            .CrearAsync(dto);

        await EnviarOk(
            cliente,
            TiposMensaje.CREAR_USUARIO);
    }

    public static async Task EditarUsuario(
        ClienteConectado cliente,
        MensajeSocket mensaje)
    {
        var dto =
            JsonSerializer
                .Deserialize<UsuarioDTO>(
                    mensaje.Datos);

        if (dto == null)
            return;

        await new UsuarioAdminService()
            .EditarAsync(dto);

        await EnviarOk(
            cliente,
            TiposMensaje.EDITAR_USUARIO);
    }

    public static async Task EliminarUsuario(
        ClienteConectado cliente,
        MensajeSocket mensaje)
    {
        var request =
            JsonSerializer
                .Deserialize<IdUsuarioRequest>(
                    mensaje.Datos);

        if (request == null)
            return;

        await new UsuarioAdminService()
            .EliminarAsync(
                request.IdUsuario);

        await EnviarOk(
            cliente,
            TiposMensaje.ELIMINAR_USUARIO);
    }

    private static async Task Enviar(
        ClienteConectado cliente,
        string tipo,
        object datos)
    {
        var respuesta =
            new MensajeSocket
            {
                Tipo = tipo,
                Datos =
                    JsonSerializer
                        .Serialize(datos)
            };

        await SocketSender
            .Enviar(cliente, respuesta);
    }

    private static async Task EnviarOk(
        ClienteConectado cliente,
        string tipo)
    {
        await Enviar(
            cliente,
            tipo,
            new { Exito = true });
    }
}
