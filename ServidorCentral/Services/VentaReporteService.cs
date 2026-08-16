using AccesoDatos.Repositories;
using BibliotecaCompartida.DTOs;

namespace ServidorCentral.Services;

public class VentaReporteService
{
    private readonly VentaRepository _repo = new();
    private readonly SucursalRepository _sucursalRepo = new();

    public async Task<List<VentaReporteDTO>>
        ObtenerVentasAsync(
            ObtenerVentasReporteRequest request)
    {
        var ventas =
            await _repo.ObtenerVentasConDetalleAsync(
                request.IdSucursal,
                request.FechaDesde,
                request.FechaHasta);

        return ventas.Select(v =>
            new VentaReporteDTO
            {
                IdVenta = v.IdVenta,
                NombreSucursal =
                    v.Cuenta?.Mesa?.IdSucursal != null
                        ? ObtenerNombreSucursalCache(
                            v.Cuenta.Mesa.IdSucursal)
                        : "—",
                NumeroMesa =
                    v.Cuenta?.Mesa?.NumeroMesa ?? 0,
                Total = v.Total,
                Propina = v.Propina,
                MetodoPago = v.MetodoPago,
                Fecha = v.Fecha
            }).ToList();
    }

    public async Task<List<VentaResumenSemanalDTO>>
        ObtenerResumenSemanalAsync(
            ObtenerVentasReporteRequest request)
    {
        var ventas =
            await _repo.ObtenerVentasConDetalleAsync(
                request.IdSucursal,
                request.FechaDesde,
                request.FechaHasta);

        var resultado = ventas
            .GroupBy(v => new
            {
                Semana = ObtenerSemana(v.Fecha),
                IdSucursal =
                    v.Cuenta?.Mesa?.IdSucursal ?? 0,
                NombreSucursal =
                    ObtenerNombreSucursalCache(
                        v.Cuenta?.Mesa?.IdSucursal ?? 0)
            })
            .Select(g =>
                new VentaResumenSemanalDTO
                {
                    Semana = g.Key.Semana,
                    IdSucursal = g.Key.IdSucursal,
                    NombreSucursal =
                        g.Key.NombreSucursal,
                    TotalVentas =
                        g.Sum(v => v.Total),
                    CantidadVentas = g.Count(),
                    TotalPropinas =
                        g.Sum(v => v.Propina)
                })
            .OrderByDescending(r => r.Semana)
            .ThenBy(r => r.NombreSucursal)
            .ToList();

        return resultado;
    }

    private static string ObtenerSemana(
        DateTime fecha)
    {
        var inicio = fecha.AddDays(
            -(int)fecha.DayOfWeek);

        return
            $"{inicio:dd/MM/yyyy} – " +
            $"{inicio.AddDays(6):dd/MM/yyyy}";
    }

    private static readonly Dictionary<int, string>
        _cacheSucursales = new();

    private static string ObtenerNombreSucursalCache(
        int idSucursal)
    {
        if (idSucursal == 0)
            return "—";

        if (_cacheSucursales
                .TryGetValue(
                    idSucursal, out var nombre))
            return nombre;

        return $"Sucursal {idSucursal}";
    }
}
