using System.Text.Json;
using BibliotecaCompartida.DTOs;
using BibliotecaCompartida.Network;
using ServidorCentral.Network;
using ServidorCentral.Services;

namespace ServidorCentral.Handlers;

public static class LoginHandler
{
    public static async Task Procesar(
        ClienteConectado cliente,
        MensajeSocket mensaje)
    {
        var request =
            JsonSerializer
            .Deserialize<LoginRequest>(
                mensaje.Datos);

        if (request == null)
            return;

        var service =
            new LoginService();

        var response =
            await service.Login(request);

        if (response.Exito)
        {
            cliente.Autenticado = true;
            cliente.IdUsuario = response.IdUsuario;
            cliente.IdSucursal = response.IdSucursal;
            cliente.Rol = response.Rol;
            cliente.Usuario = request.Usuario;
        }

        var respuesta =
            new MensajeSocket
            {
                Tipo = TiposMensaje.LOGIN,
                Datos =
                    JsonSerializer
                    .Serialize(response)
            };

        await SocketSender.Enviar(cliente, respuesta);
    }
}
