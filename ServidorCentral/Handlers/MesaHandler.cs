using System.Text.Json;
using AccesoDatos.Entidades;
using BibliotecaCompartida.DTOs;
using BibliotecaCompartida.Network;
using ServidorCentral.Network;
using ServidorCentral.Services;

namespace ServidorCentral.Handlers;

public static class MesaHandler
{
    public static async Task ObtenerMesas(
        ClienteConectado cliente,
        MensajeSocket mensaje)
    {
        var request =
            JsonSerializer
            .Deserialize<ObtenerMesasRequest>(
                mensaje.Datos);

        if (request == null)
            return;

        var service = new MesaService();

        var mesas =
            await service
                .ObtenerMesasAsync(
                    request.IdSucursal);

        await Enviar(
            cliente,
            TiposMensaje.OBTENER_MESAS,
            mesas);
    }

    public static async Task ObtenerMesasAdmin(
        ClienteConectado cliente,
        MensajeSocket mensaje)
    {
        var request =
            JsonSerializer
            .Deserialize<ObtenerMesasRequest>(
                mensaje.Datos);

        if (request == null)
            return;

        var service = new MesaService();

        var mesas =
            await service
                .ObtenerMesasAsync(
                    request.IdSucursal);

        await Enviar(
            cliente,
            TiposMensaje.OBTENER_MESAS_ADMIN,
            mesas);
    }

    public static async Task CrearMesa(
        ClienteConectado cliente,
        MensajeSocket mensaje)
    {
        var request =
            JsonSerializer
                .Deserialize<CrearMesaRequest>(
                    mensaje.Datos);

        if (request == null)
            return;

        var (exito, msg) =
            await new AccesoDatos.Repositories
                .MesaRepository()
                .CrearAsync(new AccesoDatos.Entidades.MesaEntity
                {
                    IdSucursal = request.IdSucursal,
                    NumeroMesa = request.NumeroMesa,
                    Estado = "Libre"
                });

        await Enviar(
            cliente,
            TiposMensaje.CREAR_MESA,
            new { Exito = exito, Mensaje = msg });
    }

    public static async Task EliminarMesa(
        ClienteConectado cliente,
        MensajeSocket mensaje)
    {
        var request =
            JsonSerializer
                .Deserialize<EliminarMesaRequest>(
                    mensaje.Datos);

        if (request == null)
            return;

        var (exito, msg) =
            await new AccesoDatos.Repositories
                .MesaRepository()
                .EliminarAsync(request.IdMesa);

        await Enviar(
            cliente,
            TiposMensaje.ELIMINAR_MESA,
            new { Exito = exito, Mensaje = msg });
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

