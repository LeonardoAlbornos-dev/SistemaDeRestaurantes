using System.Text.Json;
using BibliotecaCompartida.DTOs;
using BibliotecaCompartida.Network;
using ServidorCentral.Network;
using ServidorCentral.Services;

namespace ServidorCentral.Handlers;

public static class CategoriaHandler
{
    public static async Task ObtenerCategorias(
        ClienteConectado cliente,
        MensajeSocket mensaje)
    {
        var service =
            new CategoriaService();

        var categorias =
            await service.ObtenerTodosAsync();

        await Enviar(
            cliente,
            TiposMensaje.OBTENER_CATEGORIAS,
            categorias);
    }

    public static async Task CrearCategoria(
        ClienteConectado cliente,
        MensajeSocket mensaje)
    {
        var dto =
            JsonSerializer
                .Deserialize<CategoriaDTO>(
                    mensaje.Datos);

        if (dto == null)
            return;

        await new CategoriaService()
            .CrearAsync(dto);

        await EnviarOk(
            cliente,
            TiposMensaje.CREAR_CATEGORIA);
    }

    public static async Task EditarCategoria(
        ClienteConectado cliente,
        MensajeSocket mensaje)
    {
        var dto =
            JsonSerializer
                .Deserialize<CategoriaDTO>(
                    mensaje.Datos);

        if (dto == null)
            return;

        await new CategoriaService()
            .EditarAsync(dto);

        await EnviarOk(
            cliente,
            TiposMensaje.EDITAR_CATEGORIA);
    }

    public static async Task EliminarCategoria(
        ClienteConectado cliente,
        MensajeSocket mensaje)
    {
        var request =
            JsonSerializer
                .Deserialize<IdCategoriaRequest>(
                    mensaje.Datos);

        if (request == null)
            return;

        await new CategoriaService()
            .EliminarAsync(
                request.IdCategoria);

        await EnviarOk(
            cliente,
            TiposMensaje.ELIMINAR_CATEGORIA);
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
