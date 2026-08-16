using System.IO;
using System.Net.Sockets;
using System.Text.Json;
using BibliotecaCompartida.Network;

namespace BibliotecaCompartida.Services;

public static class SocketHelper
{
    public static async Task<T?> EnviarYObtener<T>(
        SocketClient socket,
        string tipoEnvio,
        object? request,
        string tipoRespuesta)
    {
        try
        {
            var mensaje = new MensajeSocket
            {
                Tipo = tipoEnvio,
                Datos = request == null
                    ? string.Empty
                    : JsonSerializer.Serialize(request)
            };

            var json = JsonSerializer.Serialize(mensaje);

            var respuestaJson = socket.ProcesamientoActivo
                ? await socket.EnviarYEsperarAsync(json)
                : await EnviarYRecibir(socket, json);

            if (string.IsNullOrWhiteSpace(respuestaJson))
                return default;

            var respuesta = JsonSerializer
                .Deserialize<MensajeSocket>(respuestaJson);

            if (respuesta == null)
                return default;

            if (respuesta.Tipo == TiposMensaje.ERROR)
                return default;

            if (respuesta.Tipo != tipoRespuesta)
                return default;

            if (string.IsNullOrWhiteSpace(respuesta.Datos))
                return default;

            return JsonSerializer.Deserialize<T>(respuesta.Datos);
        }
        catch (OperationCanceledException)
        {
            return default;
        }
        catch (IOException)
        {
            return default;
        }
        catch (SocketException)
        {
            return default;
        }
        catch (JsonException)
        {
            return default;
        }
        catch (InvalidOperationException)
        {
            return default;
        }
    }

    public static async Task<bool> EnviarComando(
        SocketClient socket,
        string tipo,
        object request,
        string? tipoRespuesta = null)
    {
        try
        {
            var mensaje = new MensajeSocket
            {
                Tipo = tipo,
                Datos = JsonSerializer.Serialize(request)
            };

            var json = JsonSerializer.Serialize(mensaje);

            var respuestaJson = socket.ProcesamientoActivo
                ? await socket.EnviarYEsperarAsync(json)
                : await EnviarYRecibir(socket, json);

            if (string.IsNullOrWhiteSpace(respuestaJson))
                return false;

            var respuesta = JsonSerializer
                .Deserialize<MensajeSocket>(respuestaJson);

            return respuesta?.Tipo == (tipoRespuesta ?? tipo);
        }
        catch (OperationCanceledException)
        {
            return false;
        }
        catch (IOException)
        {
            return false;
        }
        catch (SocketException)
        {
            return false;
        }
        catch (JsonException)
        {
            return false;
        }
        catch (InvalidOperationException)
        {
            return false;
        }
    }

    public static async Task<string?> ObtenerMensajeError(
        SocketClient socket,
        string tipoEnvio,
        object? request)
    {
        try
        {
            var mensaje = new MensajeSocket
            {
                Tipo = tipoEnvio,
                Datos = request == null
                    ? string.Empty
                    : JsonSerializer.Serialize(request)
            };

            var json = JsonSerializer.Serialize(mensaje);

            var respuestaJson = socket.ProcesamientoActivo
                ? await socket.EnviarYEsperarAsync(json)
                : await EnviarYRecibir(socket, json);

            if (string.IsNullOrWhiteSpace(respuestaJson))
                return "Sin respuesta del servidor. Verifique la conexión.";

            var respuesta = JsonSerializer
                .Deserialize<MensajeSocket>(respuestaJson);

            if (respuesta?.Tipo == TiposMensaje.ERROR)
            {
                var error = JsonSerializer
                    .Deserialize<DTOs.ErrorResponse>(
                        respuesta.Datos);

                return error?.Mensaje
                    ?? "Operación rechazada por el servidor.";
            }

            return null;
        }
        catch (OperationCanceledException)
        {
            return "Tiempo de espera agotado. Verifique la conexión.";
        }
        catch (Exception ex) when (
            ex is IOException or SocketException)
        {
            return "Error de conexión con el servidor.";
        }
        catch (JsonException)
        {
            return "Respuesta inválida del servidor.";
        }
    }

    private static async Task<string?> EnviarYRecibir(
        SocketClient socket,
        string json)
    {
        await socket.EnviarAsync(json);
        return await socket.RecibirAsync();
    }
}
