using BibliotecaCompartida.Validation;
using AccesoDatos.Repositories;
using BibliotecaCompartida.DTOs;

namespace ServidorCentral.Services;

public class PedidoService
{
    private readonly PedidoRepository
        _repo = new();

    public async Task<CrearPedidoResponse>
        CrearPedidoAsync(CrearPedidoRequest request)
    {
        var error = PedidoValidator.ValidarCrear(request);

        if (error != null)
        {
            return new CrearPedidoResponse
            {
                Exito = false,
                Mensaje = error
            };
        }

        try
        {
            var id = await _repo.CrearPedidoAsync(request);

            return new CrearPedidoResponse
            {
                Exito = true,
                IdPedido = id
            };
        }
        catch (Exception ex)
        {
            return new CrearPedidoResponse
            {
                Exito = false,
                Mensaje = ex.Message
            };
        }
    }

    public async Task<PedidoCocinaDTO>
        ObtenerPedidoCocinaAsync(int idPedido)
    {
        return await _repo
            .ObtenerPedidoCocinaAsync(idPedido);
    }

    public async Task<(bool Exito, string Mensaje)>
        CambiarEstadoAsync(
            CambiarEstadoPedidoRequest request)
    {
        var error = PedidoValidator
            .ValidarCambioEstado(request);

        if (error != null)
            return (false, error);

        try
        {
            await _repo.CambiarEstadoAsync(
                request.IdPedido,
                request.EstadoNuevo);

            return (true, string.Empty);
        }
        catch (Exception ex)
        {
            return (false, ex.Message);
        }
    }

    public async Task<List<PedidoCocinaDTO>>
        ObtenerPedidosActivosCocinaAsync(
            int idSucursal)
    {
        return await _repo
            .ObtenerPedidosActivosCocinaAsync(
                idSucursal);
    }
}
