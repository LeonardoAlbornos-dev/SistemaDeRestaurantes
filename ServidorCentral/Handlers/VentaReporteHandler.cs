using System.Text.Json;
using BibliotecaCompartida.DTOs;
using BibliotecaCompartida.Network;
using ServidorCentral.Network;
using ServidorCentral.Services;

namespace ServidorCentral.Handlers;

public static class VentaReporteHandler
{
    public static async Task ObtenerVentas(
        ClienteConectado cliente,
        MensajeSocket mensaje)
    {
        var request =
            JsonSerializer
                .Deserialize<ObtenerVentasReporteRequest>(
                    mensaje.Datos);

        if (request == null) return;

        var service = new VentaReporteService();
        var ventas =
            await service.ObtenerVentasAsync(request);

        await Enviar(
            cliente,
            TiposMensaje.OBTENER_VENTAS_REPORTE,
            ventas);
    }

    public static async Task ObtenerResumen(
        ClienteConectado cliente,
        MensajeSocket mensaje)
    {
        var request =
            JsonSerializer
                .Deserialize<ObtenerVentasReporteRequest>(
                    mensaje.Datos);

        if (request == null) return;

        var service = new VentaReporteService();
        var resumen =
            await service.ObtenerResumenSemanalAsync(
                request);

        await Enviar(
            cliente,
            TiposMensaje.OBTENER_VENTAS_RESUMEN,
            resumen);
    }

    private static async Task Enviar(
        ClienteConectado cliente,
        string tipo,
        object datos)
    {
        var respuesta = new MensajeSocket
        {
            Tipo = tipo,
            Datos = JsonSerializer.Serialize(datos)
        };

        await SocketSender.Enviar(
            cliente, respuesta);
    }
}
