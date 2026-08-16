using System.Text.Json;
using BibliotecaCompartida.DTOs;
using BibliotecaCompartida.Network;

namespace ServidorCentral.Network;

public static class SocketSender
{
    public static async Task Enviar(
        ClienteConectado cliente,
        object objeto)
    {
        var json = JsonSerializer.Serialize(objeto);

        await cliente.Escritura.WaitAsync();
        try
        {
            await cliente.Writer.WriteLineAsync(json);
        }
        finally
        {
            cliente.Escritura.Release();
        }
    }

    public static async Task EnviarError(
        ClienteConectado cliente,
        string mensaje)
    {
        var respuesta = new MensajeSocket
        {
            Tipo = TiposMensaje.ERROR,
            Datos = JsonSerializer.Serialize(
                new ErrorResponse { Mensaje = mensaje })
        };

        await Enviar(cliente, respuesta);
    }
}
