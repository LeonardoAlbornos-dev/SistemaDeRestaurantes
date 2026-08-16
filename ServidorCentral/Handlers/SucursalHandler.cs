using System.Text.Json;
using BibliotecaCompartida.DTOs;
using BibliotecaCompartida.Network;
using ServidorCentral.Network;
using ServidorCentral.Services;

namespace ServidorCentral.Handlers;

public static class SucursalHandler
{
    public static async Task ObtenerSucursales(
        ClienteConectado cliente,
        MensajeSocket _)
    {
        var service = new SucursalService();
        var lista = await service.ObtenerTodasAsync();
        await Enviar(
            cliente,
            TiposMensaje.OBTENER_SUCURSALES,
            lista);
    }

    public static async Task ObtenerDetalle(
        ClienteConectado cliente,
        MensajeSocket mensaje)
    {
        var request =
            JsonSerializer
                .Deserialize<IdSucursalRequest>(
                    mensaje.Datos);

        if (request == null) return;

        var service = new SucursalService();
        var detalle =
            await service.ObtenerDetalleAsync(
                request.IdSucursal);

        await Enviar(
            cliente,
            TiposMensaje.OBTENER_DETALLE_SUCURSAL,
            detalle!);
    }

    public static async Task CrearSucursal(
        ClienteConectado cliente,
        MensajeSocket mensaje)
    {
        var request =
            JsonSerializer
                .Deserialize<CrearSucursalRequest>(
                    mensaje.Datos);

        if (request == null) return;

        var service = new SucursalService();
        var (exito, msg, id) =
            await service.CrearAsync(request);

        await Enviar(
            cliente,
            TiposMensaje.CREAR_SUCURSAL,
            new { Exito = exito, Mensaje = msg, IdSucursal = id });
    }

    public static async Task EditarSucursal(
        ClienteConectado cliente,
        MensajeSocket mensaje)
    {
        var request =
            JsonSerializer
                .Deserialize<CrearSucursalRequest>(
                    mensaje.Datos);

        if (request == null) return;

        var service = new SucursalService();
        var exito =
            await service.EditarAsync(request);

        await Enviar(
            cliente,
            TiposMensaje.EDITAR_SUCURSAL,
            new { Exito = exito });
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
