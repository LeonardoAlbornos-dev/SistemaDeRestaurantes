using BibliotecaCompartida.DTOs;

namespace ServidorCentral.Services;

public class PedidoMesaPendienteStore
{
    private static PedidoMesaPendienteStore? _instance;

    public static PedidoMesaPendienteStore Instance =>
        _instance ??= new PedidoMesaPendienteStore();

    private readonly object _lock = new();

    private int _nextId = 1;

    private readonly List<SolicitudPedidoMesaDTO> _pendientes = [];

    public SolicitudPedidoMesaDTO Agregar(
        SolicitarPedidoMesaRequest request)
    {
        var solicitud = new SolicitudPedidoMesaDTO
        {
            IdSolicitud = _nextId++,
            IdCuenta = request.IdCuenta,
            NumeroMesa = request.NumeroMesa,
            IdSucursal = request.IdSucursal,
            Detalles = request.Detalles,
            Fecha = DateTime.Now,
            Resumen = string.IsNullOrWhiteSpace(request.Resumen)
                ? ConstruirResumen(request.Detalles)
                : request.Resumen
        };

        lock (_lock)
        {
            _pendientes.Add(solicitud);
        }

        return solicitud;
    }

    public List<SolicitudPedidoMesaDTO> ObtenerPorSucursal(
        int idSucursal)
    {
        lock (_lock)
        {
            return _pendientes
                .Where(x => x.IdSucursal == idSucursal)
                .OrderBy(x => x.Fecha)
                .ToList();
        }
    }

    public SolicitudPedidoMesaDTO? Obtener(int idSolicitud)
    {
        lock (_lock)
        {
            return _pendientes
                .FirstOrDefault(x => x.IdSolicitud == idSolicitud);
        }
    }

    public bool Eliminar(int idSolicitud)
    {
        lock (_lock)
        {
            var index = _pendientes.FindIndex(
                x => x.IdSolicitud == idSolicitud);

            if (index < 0)
                return false;

            _pendientes.RemoveAt(index);
            return true;
        }
    }

    private static string ConstruirResumen(
        List<DetallePedidoDTO> detalles)
    {
        return string.Join(
            ", ",
            detalles.Select(d => $"{d.Cantidad}x prod. #{d.IdProducto}"));
    }
}
