using System.IO;
using System.Text.Json;
using BibliotecaCompartida.DTOs;
using BibliotecaCompartida.Network;
using BibliotecaCompartida.Validation;

namespace BibliotecaCompartida.Services;

public static class AuthHelper
{
    public static async Task<(SocketClient? Socket, LoginResponse? Login, string? Error)>
        IntentarLoginAsync(string usuario, string password)
    {
        var validacion = SesionValidator.ValidarLogin(
            usuario,
            password);

        if (validacion != null)
            return (null, null, validacion);

        try
        {
            var socket = new SocketClient();
            await socket.ConectarAsync();

            var request = new LoginRequest
            {
                Usuario = usuario,
                Password = password
            };

            var mensaje = new MensajeSocket
            {
                Tipo = TiposMensaje.LOGIN,
                Datos = JsonSerializer.Serialize(request)
            };

            await socket.EnviarAsync(
                JsonSerializer.Serialize(mensaje));

            var respuestaJson = await socket.RecibirAsync();

            if (string.IsNullOrWhiteSpace(respuestaJson))
            {
                return (null, null,
                    "Sin respuesta del servidor. Verifique que esté en ejecución.");
            }

            MensajeSocket? respuesta;

            try
            {
                respuesta = JsonSerializer
                    .Deserialize<MensajeSocket>(respuestaJson);
            }
            catch (JsonException)
            {
                return (null, null,
                    "Respuesta inválida del servidor.");
            }

            if (respuesta == null)
            {
                return (null, null,
                    "Respuesta inválida del servidor.");
            }

            if (respuesta.Tipo == TiposMensaje.ERROR)
            {
                var error = JsonSerializer
                    .Deserialize<ErrorResponse>(respuesta.Datos);

                return (null, null,
                    error?.Mensaje ?? "Credenciales incorrectas.");
            }

            LoginResponse? login;

            try
            {
                login = JsonSerializer
                    .Deserialize<LoginResponse>(respuesta.Datos);
            }
            catch (JsonException)
            {
                return (null, null,
                    "Respuesta inválida del servidor.");
            }

            if (login == null)
            {
                return (null, null,
                    "Respuesta inválida del servidor.");
            }

            if (!login.Exito)
                return (null, null, login.Mensaje);

            return (socket, login, null);
        }
        catch (System.Net.Sockets.SocketException)
        {
            return (null, null,
                "No se pudo conectar con el servidor. Verifique que esté en ejecución.");
        }
        catch (IOException)
        {
            return (null, null,
                "Error de conexión con el servidor.");
        }
        catch (OperationCanceledException)
        {
            return (null, null,
                "Tiempo de espera agotado. Verifique la conexión.");
        }
        catch (Exception ex)
        {
            return (null, null, ex.Message);
        }
    }
}
