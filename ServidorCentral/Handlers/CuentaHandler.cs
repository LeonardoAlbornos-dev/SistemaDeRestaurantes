using System.Text.Json;
using BibliotecaCompartida.DTOs;
using BibliotecaCompartida.Network;
using ServidorCentral.Network;
using ServidorCentral.Services;

namespace ServidorCentral.Handlers;

public static class CuentaHandler
{
    public static async Task AbrirCuenta(
        ClienteConectado cliente,
        MensajeSocket mensaje)
    {
        var request =
            JsonSerializer
            .Deserialize<AbrirCuentaRequest>(
                mensaje.Datos);

        if (request == null)
            return;

        var service =
            new CuentaService();

        var response =
            await service
                .AbrirCuentaAsync(request);

        var respuesta =
            new MensajeSocket
            {
                Tipo =
                    TiposMensaje.ABRIR_CUENTA,
                Datos =
                    JsonSerializer
                        .Serialize(response)
            };

        await SocketSender
            .Enviar(
                cliente,
                respuesta);
    }

    public static async Task ObtenerCuenta(
        ClienteConectado cliente,
        MensajeSocket mensaje)
    {
        var request =
            JsonSerializer
            .Deserialize<ObtenerCuentaRequest>(
                mensaje.Datos);

        if (request == null)
            return;

        var service =
            new CuentaService();

        var cuenta =
            await service
                .ObtenerCuentaAsync(
                    request.IdCuenta);

        var respuesta =
            new MensajeSocket
            {
                Tipo =
                    TiposMensaje.OBTENER_CUENTA,
                Datos =
                    JsonSerializer
                        .Serialize(cuenta)
            };

        await SocketSender
            .Enviar(
                cliente,
                respuesta);
    }

    public static async Task ObtenerCuentaPorMesa(
        ClienteConectado cliente,
        MensajeSocket mensaje)
    {
        var request =
            JsonSerializer
                .Deserialize<ObtenerCuentaPorMesaRequest>(
                    mensaje.Datos);

        if (request == null)
            return;

        var service = new CuentaService();

        var response =
            await service.ObtenerCuentaPorMesaAsync(
                request);

        var respuesta =
            new MensajeSocket
            {
                Tipo = TiposMensaje.OBTENER_CUENTA_POR_MESA,
                Datos = JsonSerializer.Serialize(response)
            };

        await SocketSender.Enviar(cliente, respuesta);
    }

    public static async Task
        CerrarCuenta(
            ClienteConectado cliente,
            MensajeSocket mensaje)
    {
        var request =
            JsonSerializer
                .Deserialize<CerrarCuentaRequest>(
                    mensaje.Datos);

        if (request == null)
            return;

        var service =
            new VentaService();

        var response =
            await service
                .CerrarCuentaAsync(
                    request);

        var respuesta =
            new MensajeSocket
            {
                Tipo =
                    TiposMensaje
                        .CUENTA_CERRADA,

                Datos =
                    JsonSerializer
                        .Serialize(
                            response)
            };

        await SocketSender
            .Enviar(
                cliente,
                respuesta);
    }
}
