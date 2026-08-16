using System.Text.Json;
using BibliotecaCompartida.DTOs;
using BibliotecaCompartida.Network;
using ServidorCentral.Network;
using ServidorCentral.Services;

namespace ServidorCentral.Handlers;

public static class PedidoHandler
{
    public static async Task CrearPedido(
        ClienteConectado cliente,
        MensajeSocket mensaje)
    {
        CrearPedidoRequest? request = null;

        try
        {
            request = JsonSerializer
                .Deserialize<CrearPedidoRequest>(
                    mensaje.Datos);
        }
        catch (JsonException)
        {
            await SocketSender.EnviarError(
                cliente,
                "Formato de pedido inválido.");

            return;
        }

        if (request == null)
        {
            await SocketSender.EnviarError(
                cliente,
                "Datos del pedido inválidos.");

            return;
        }

        var service = new PedidoService();

        var response = await service
            .CrearPedidoAsync(request);

        var respuesta = new MensajeSocket
        {
            Tipo = TiposMensaje.CREAR_PEDIDO,
            Datos = JsonSerializer.Serialize(response)
        };

        await SocketSender.Enviar(cliente, respuesta);

        if (!response.Exito)
            return;

        await NotificarCocinaNuevoPedido(
            cliente.IdSucursal,
            response.IdPedido);
    }

    public static async Task NotificarCocinaNuevoPedido(
        int idSucursal,
        int idPedido)
    {
        try
        {
            var service = new PedidoService();

            var pedidoCompleto = await service
                .ObtenerPedidoCocinaAsync(idPedido);

            var cocinas = ClienteManager.Instance
                .ObtenerCocinas(idSucursal);

            foreach (var cocina in cocinas)
            {
                var mensajeCocina = new MensajeSocket
                {
                    Tipo = TiposMensaje.NUEVO_PEDIDO_COCINA,
                    Datos = JsonSerializer.Serialize(
                        pedidoCompleto)
                };

                await SocketSender.Enviar(
                    cocina,
                    mensajeCocina);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(
                $"Error al notificar cocina: {ex.Message}");
        }
    }

    public static async Task CambiarEstado(
        ClienteConectado cliente,
        MensajeSocket mensaje)
    {
        CambiarEstadoPedidoRequest? request = null;

        try
        {
            request = JsonSerializer
                .Deserialize<CambiarEstadoPedidoRequest>(
                    mensaje.Datos);
        }
        catch (JsonException)
        {
            await SocketSender.EnviarError(
                cliente,
                "Formato de cambio de estado inválido.");

            return;
        }

        if (request == null)
        {
            await SocketSender.EnviarError(
                cliente,
                "Datos de cambio de estado inválidos.");

            return;
        }

        var service = new PedidoService();

        var resultado = await service
            .CambiarEstadoAsync(request);

        if (!resultado.Exito)
        {
            await SocketSender.EnviarError(
                cliente,
                resultado.Mensaje);

            return;
        }

        var respuesta = new MensajeSocket
        {
            Tipo = TiposMensaje.CAMBIAR_ESTADO_PEDIDO,
            Datos = JsonSerializer.Serialize(request)
        };

        await SocketSender.Enviar(cliente, respuesta);

        await NotificarCajero(
            cliente.IdSucursal,
            request);
    }

    private static async Task NotificarCajero(
        int idSucursal,
        CambiarEstadoPedidoRequest request)
    {
        var cajeros = ClienteManager.Instance
            .ObtenerPorRolYSucursal(
                "Cajero",
                idSucursal);

        foreach (var cajero in cajeros)
        {
            var mensaje = new MensajeSocket
            {
                Tipo = TiposMensaje.PEDIDO_ACTUALIZADO,
                Datos = JsonSerializer.Serialize(request)
            };

            await SocketSender.Enviar(cajero, mensaje);
        }
    }

    public static async Task ObtenerPedidosPendientes(
        ClienteConectado cliente,
        MensajeSocket mensaje)
    {
        try
        {
            var request = JsonSerializer
                .Deserialize<ObtenerPedidosPendientesRequest>(
                    mensaje.Datos);

            if (request == null)
            {
                await SocketSender.EnviarError(
                    cliente,
                    "Solicitud inválida.");

                return;
            }

            var service = new PedidoService();

            var pedidos = await service
                .ObtenerPedidosActivosCocinaAsync(
                    request.IdSucursal);

            var respuesta = new MensajeSocket
            {
                Tipo = TiposMensaje.OBTENER_PEDIDOS_PENDIENTES,
                Datos = JsonSerializer.Serialize(pedidos)
            };

            await SocketSender.Enviar(cliente, respuesta);
        }
        catch (Exception ex)
        {
            await SocketSender.EnviarError(
                cliente,
                ex.Message);
        }
    }
}
