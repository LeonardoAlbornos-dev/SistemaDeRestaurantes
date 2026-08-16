using System.Text.Json;
using BibliotecaCompartida.DTOs;
using BibliotecaCompartida.Network;
using ServidorCentral.Network;
using ServidorCentral.Services;

namespace ServidorCentral.Handlers;

public static class ProductoHandler
{
    public static async Task ObtenerProductos(
        ClienteConectado cliente,
        MensajeSocket mensaje)
    {
        var service =
            new ProductoService();

        var productos =
            await service
                .ObtenerTodosAsync();

        await Enviar(
            cliente,
            TiposMensaje.OBTENER_PRODUCTOS,
            productos);
    }

    public static async Task
        ObtenerProductosAdmin(
            ClienteConectado cliente,
            MensajeSocket mensaje)
    {
        var service =
            new ProductoService();

        var productos =
            await service
                .ObtenerTodosAdminAsync();

        await Enviar(
            cliente,
            TiposMensaje
                .OBTENER_PRODUCTOS_ADMIN,
            productos);
    }

    public static async Task CrearProducto(
        ClienteConectado cliente,
        MensajeSocket mensaje)
    {
        var dto =
            JsonSerializer
                .Deserialize<ProductoDTO>(
                    mensaje.Datos);

        if (dto == null)
            return;

        dto.Estado = true;

        var service =
            new ProductoService();

        await service.CrearAsync(
            dto,
            cliente.IdUsuario);

        await EnviarOk(
            cliente,
            TiposMensaje.CREAR_PRODUCTO);
    }

    public static async Task EditarProducto(
        ClienteConectado cliente,
        MensajeSocket mensaje)
    {
        var dto =
            JsonSerializer
                .Deserialize<ProductoDTO>(
                    mensaje.Datos);

        if (dto == null)
            return;

        var service =
            new ProductoService();

        await service.EditarAsync(
            dto,
            cliente.IdUsuario);

        await EnviarOk(
            cliente,
            TiposMensaje.EDITAR_PRODUCTO);
    }

    public static async Task EliminarProducto(
        ClienteConectado cliente,
        MensajeSocket mensaje)
    {
        var request =
            JsonSerializer
                .Deserialize<IdProductoRequest>(
                    mensaje.Datos);

        if (request == null)
            return;

        var service =
            new ProductoService();

        await service.EliminarAsync(
            request.IdProducto,
            cliente.IdUsuario);

        await EnviarOk(
            cliente,
            TiposMensaje.ELIMINAR_PRODUCTO);
    }

    private static async Task Enviar(
        ClienteConectado cliente,
        string tipo,
        object datos)
    {
        var respuesta =
            new MensajeSocket
            {
                Tipo = tipo,
                Datos =
                    JsonSerializer
                        .Serialize(datos)
            };

        await SocketSender
            .Enviar(cliente, respuesta);
    }

    private static async Task EnviarOk(
        ClienteConectado cliente,
        string tipo)
    {
        await Enviar(
            cliente,
            tipo,
            new { Exito = true });
    }
}
