using AccesoDatos.Repositories;
using BibliotecaCompartida.DTOs;

namespace ServidorCentral.Services;

public class VentaService
{
    private readonly CuentaRepository
        _repo = new();

    public async Task<CerrarCuentaResponse>
        CerrarCuentaAsync(
            CerrarCuentaRequest request)
    {
        var id =
            await _repo
                .CerrarCuentaAsync(
                    request);

        var cuenta =
            await _repo
                .ObtenerCuentaAsync(
                    request.IdCuenta);

        return new CerrarCuentaResponse
        {
            Exito = true,
            IdVenta = id,
            Total =
                cuenta.Total +
                request.Propina
        };
    }
}
