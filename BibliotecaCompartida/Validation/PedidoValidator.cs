using BibliotecaCompartida.DTOs;

namespace BibliotecaCompartida.Validation;

public static class PedidoValidator
{
    public static string? ValidarCrear(CrearPedidoRequest? request)
    {
        if (request == null)
            return "Datos del pedido inválidos.";

        if (request.IdCuenta <= 0)
            return "Debe seleccionar una cuenta válida.";

        if (request.IdUsuario <= 0)
            return "Usuario de sesión inválido.";

        if (request.Detalles == null || request.Detalles.Count == 0)
            return "El pedido debe incluir al menos un producto.";

        foreach (var detalle in request.Detalles)
        {
            if (detalle.IdProducto <= 0)
                return "Hay un producto inválido en el pedido.";

            if (detalle.Cantidad < 1)
                return "Todas las cantidades deben ser al menos 1.";
        }

        return null;
    }

    public static string? ValidarSolicitudMesa(
        SolicitarPedidoMesaRequest? request)
    {
        if (request == null)
            return "Datos del pedido inválidos.";

        if (request.IdCuenta <= 0)
            return "Debe seleccionar una cuenta válida.";

        if (request.NumeroMesa < 1)
            return "Número de mesa inválido.";

        if (request.Detalles == null || request.Detalles.Count == 0)
            return "El pedido debe incluir al menos un producto.";

        foreach (var detalle in request.Detalles)
        {
            if (detalle.IdProducto <= 0)
                return "Hay un producto inválido en el pedido.";

            if (detalle.Cantidad < 1)
                return "Todas las cantidades deben ser al menos 1.";
        }

        return null;
    }

    public static string? ValidarCambioEstado(
        CambiarEstadoPedidoRequest? request)
    {
        if (request == null)
            return "Datos de cambio de estado inválidos.";

        if (request.IdPedido <= 0)
            return "Pedido inválido.";

        if (string.IsNullOrWhiteSpace(request.EstadoNuevo))
            return "Debe indicar el nuevo estado.";

        return null;
    }
}
