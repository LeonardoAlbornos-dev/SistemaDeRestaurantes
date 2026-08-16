using AccesoDatos.Repositories;
using BibliotecaCompartida.DTOs;

namespace ServidorCentral.Services;

public class CuentaService
{
    private readonly CuentaRepository
        _repo = new();

    public async Task<AbrirCuentaResponse>
        AbrirCuentaAsync(
            AbrirCuentaRequest request)
    {
        var id =
            await _repo
                .AbrirCuentaAsync(
                    request.IdMesa);

        if (id == -1)
        {
            return new AbrirCuentaResponse
            {
                Exito = false,
                Mensaje =
                    "La mesa ya tiene una cuenta abierta."
            };
        }

        return new AbrirCuentaResponse
        {
            Exito = true,
            IdCuenta = id
        };
    }

    public async Task<CuentaDetalleDTO>
        ObtenerCuentaAsync(int idCuenta)
    {
        return await _repo
            .ObtenerCuentaAsync(idCuenta);
    }

    public async Task<ObtenerCuentaPorMesaResponse>
        ObtenerCuentaPorMesaAsync(
            ObtenerCuentaPorMesaRequest request)
    {
        var cuenta =
            await _repo.ObtenerCuentaAbiertaPorMesaAsync(
                request.IdSucursal,
                request.NumeroMesa);

        if (cuenta == null)
        {
            return new ObtenerCuentaPorMesaResponse
            {
                Exito = false,
                Mensaje =
                    "No hay cuenta abierta en esta mesa. " +
                    "Solicite al cajero que abra su mesa."
            };
        }

        return new ObtenerCuentaPorMesaResponse
        {
            Exito = true,
            Cuenta = cuenta
        };
    }
}
