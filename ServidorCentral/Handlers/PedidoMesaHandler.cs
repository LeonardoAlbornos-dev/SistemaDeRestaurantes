using System.Text.Json;
using AccesoDatos.Repositories;
using BibliotecaCompartida.DTOs;
using BibliotecaCompartida.Network;
using BibliotecaCompartida.Validation;
using ServidorCentral.Network;
using ServidorCentral.Services;

namespace ServidorCentral.Handlers;

public static class PedidoMesaHandler
{
    public static async Task SolicitarPedido(
        ClienteConectado cliente,
        MensajeSocket mensaje)
    {
        SolicitarPedidoMesaRequest? request = null;

        try
        {
            request = JsonSerializer
                .Deserialize<SolicitarPedidoMesaRequest>(
                    mensaje.Datos);
        }
        catch (JsonException)
        {
            await SocketSender.EnviarError(
                cliente,
                "Formato de pedido inválido.");

            return;
        }

        var error = PedidoValidator.ValidarSolicitudMesa(request);

        if (error != null)
        {
            await EnviarRespuesta(cliente, new SolicitarPedidoMesaResponse
            {
                Exito = false,
                Mensaje = error
            });

            return;
        }

        var cuentaRepo = new CuentaRepository();

        var cuenta = await cuentaRepo.ObtenerCuentaAsync(
            request!.IdCuenta);

        if (cuenta.NumeroMesa != request.NumeroMesa)
        {
            await EnviarRespuesta(cliente, new SolicitarPedidoMesaResponse
            {
                Exito = false,
                Mensaje = "La cuenta no corresponde a esta mesa."
            });

            return;
        }

        var solicitud = PedidoMesaPendienteStore.Instance
            .Agregar(request);

        await EnviarRespuesta(cliente, new SolicitarPedidoMesaResponse
        {
            Exito = true,
            IdSolicitud = solicitud.IdSolicitud,
            Mensaje = "Pedido enviado a caja para confirmación."
        });

        await NotificarCajeros(solicitud);
    }

    public static async Task ObtenerPendientes(
        ClienteConectado cliente,
        MensajeSocket mensaje)
    {
        var request = JsonSerializer
            .Deserialize<ObtenerPedidosMesaPendientesRequest>(
                mensaje.Datos);

        if (request == null)
            return;

        var pendientes = PedidoMesaPendienteStore.Instance
            .ObtenerPorSucursal(request.IdSucursal);

        var respuesta = new MensajeSocket
        {
            Tipo = TiposMensaje.OBTENER_PEDIDOS_MESA_PENDIENTES,
            Datos = JsonSerializer.Serialize(pendientes)
        };

        await SocketSender.Enviar(cliente, respuesta);
    }

    public static async Task AprobarPedido(
        ClienteConectado cliente,
        MensajeSocket mensaje)
    {
        var request = JsonSerializer
            .Deserialize<AprobarPedidoMesaRequest>(
                mensaje.Datos);

        if (request == null)
        {
            await SocketSender.EnviarError(
                cliente,
                "Solicitud inválida.");

            return;
        }

        var solicitud = PedidoMesaPendienteStore.Instance
            .Obtener(request.IdSolicitud);

        if (solicitud == null)
        {
            await SocketSender.EnviarError(
                cliente,
                "La solicitud ya no está pendiente.");

            return;
        }

        var service = new PedidoService();

        var response = await service.CrearPedidoAsync(
            new CrearPedidoRequest
            {
                IdCuenta = solicitud.IdCuenta,
                IdUsuario = request.IdUsuario,
                Detalles = solicitud.Detalles
            });

        var respuesta = new MensajeSocket
        {
            Tipo = TiposMensaje.APROBAR_PEDIDO,
            Datos = JsonSerializer.Serialize(response)
        };

        await SocketSender.Enviar(cliente, respuesta);

        if (!response.Exito)
            return;

        PedidoMesaPendienteStore.Instance
            .Eliminar(request.IdSolicitud);

        await PedidoHandler.NotificarCocinaNuevoPedido(
            solicitud.IdSucursal,
            response.IdPedido);
    }

    public static async Task RechazarPedido(
        ClienteConectado cliente,
        MensajeSocket mensaje)
    {
        var request = JsonSerializer
            .Deserialize<RechazarPedidoMesaRequest>(
                mensaje.Datos);

        if (request == null)
        {
            await SocketSender.EnviarError(
                cliente,
                "Solicitud inválida.");

            return;
        }

        if (!PedidoMesaPendienteStore.Instance
                .Eliminar(request.IdSolicitud))
        {
            await SocketSender.EnviarError(
                cliente,
                "La solicitud ya no está pendiente.");

            return;
        }

        var respuesta = new MensajeSocket
        {
            Tipo = TiposMensaje.RECHAZAR_PEDIDO,
            Datos = JsonSerializer.Serialize(new { Exito = true })
        };

        await SocketSender.Enviar(cliente, respuesta);
    }

    public static async Task SolicitarCuenta(
        ClienteConectado cliente,
        MensajeSocket mensaje)
    {
        var request = JsonSerializer
            .Deserialize<SolicitarCuentaMesaRequest>(
                mensaje.Datos);

        if (request == null)
        {
            await SocketSender.EnviarError(
                cliente,
                "Solicitud inválida.");

            return;
        }

        var cajeros = ClienteManager.Instance
            .ObtenerPorRolYSucursal(
                "Cajero",
                request.IdSucursal);

        foreach (var cajero in cajeros)
        {
            var push = new MensajeSocket
            {
                Tipo = TiposMensaje.SOLICITAR_CUENTA,
                Datos = JsonSerializer.Serialize(request)
            };

            await SocketSender.Enviar(cajero, push);
        }

        var respuesta = new MensajeSocket
        {
            Tipo = TiposMensaje.SOLICITAR_CUENTA_MESA,
            Datos = JsonSerializer.Serialize(new { Exito = true })
        };

        await SocketSender.Enviar(cliente, respuesta);
    }

    private static async Task EnviarRespuesta(
        ClienteConectado cliente,
        SolicitarPedidoMesaResponse response)
    {
        var respuesta = new MensajeSocket
        {
            Tipo = TiposMensaje.SOLICITAR_PEDIDO_MESA,
            Datos = JsonSerializer.Serialize(response)
        };

        await SocketSender.Enviar(cliente, respuesta);
    }

    private static async Task NotificarCajeros(
        SolicitudPedidoMesaDTO solicitud)
    {
        var cajeros = ClienteManager.Instance
            .ObtenerPorRolYSucursal(
                "Cajero",
                solicitud.IdSucursal);

        foreach (var cajero in cajeros)
        {
            var mensaje = new MensajeSocket
            {
                Tipo = TiposMensaje.NUEVO_PEDIDO,
                Datos = JsonSerializer.Serialize(solicitud)
            };

            await SocketSender.Enviar(cajero, mensaje);
        }
    }
}
