using AccesoDatos.Repositories;
using BibliotecaCompartida.DTOs;

namespace ServidorCentral.Services;

public class MesaService
{
    private readonly MesaRepository _repo = new();

    private readonly CuentaRepository _cuentaRepo = new();

    public async Task<List<MesaDTO>>
        ObtenerMesasAsync(int idSucursal)
    {
        var mesas =
            await _repo.ObtenerPorSucursalAsync(idSucursal);

        var cuentasAbiertas =
            await _cuentaRepo
                .ObtenerCuentasAbiertasPorMesasAsync(
                    mesas.Select(m => m.IdMesa));

        return mesas.Select(x =>
        {
            int? cuentaId = cuentasAbiertas
                .TryGetValue(x.IdMesa, out var idCuenta)
                ? idCuenta
                : null;

            var estado = cuentaId.HasValue
                ? "Ocupada"
                : "Libre";

            return new MesaDTO
            {
                IdMesa = x.IdMesa,
                NumeroMesa = x.NumeroMesa,
                Estado = estado,
                IdCuenta = cuentaId
            };
        }).ToList();
    }
}
