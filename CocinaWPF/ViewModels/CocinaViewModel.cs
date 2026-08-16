using System.Collections.ObjectModel;
using System.Text.Json;
using System.Windows;
using BibliotecaCompartida.Constants;
using BibliotecaCompartida.DTOs;
using BibliotecaCompartida.Network;
using BibliotecaCompartida.Services;
using CocinaWPF.Models;
using CommunityToolkit.Mvvm.Input;
using UICompartida.ViewModels;

namespace CocinaWPF.ViewModels;

public partial class CocinaViewModel
    : StatusViewModel
{
    private readonly SocketClient _socket;

    private readonly Dictionary<int, PedidoCocinaItemModel>
        _pedidos = new();

    public ObservableCollection<PedidoCocinaItemModel>
        PedidosPendientes { get; } = new();

    public ObservableCollection<PedidoCocinaItemModel>
        PedidosPreparacion { get; } = new();

    public ObservableCollection<PedidoCocinaItemModel>
        PedidosListos { get; } = new();

    public CocinaViewModel(SocketClient socket)
    {
        _socket = socket;
        _socket.IniciarProcesamiento();
        _socket.MensajePushRecibido +=
            ProcesarMensajePushAsync;
    }

    public async Task InicializarAsync()
    {
        await CargarPedidosAsync();
    }

    public async Task CargarPedidosAsync()
    {
        var pedidos = await SocketHelper.EnviarYObtener<
            List<PedidoCocinaDTO>>(
            _socket,
            TiposMensaje.OBTENER_PEDIDOS_PENDIENTES,
            new ObtenerPedidosPendientesRequest
            {
                IdSucursal = SesionActual.IdSucursal
            },
            TiposMensaje.OBTENER_PEDIDOS_PENDIENTES);

        if (pedidos == null)
            return;

        _pedidos.Clear();
        PedidosPendientes.Clear();
        PedidosPreparacion.Clear();
        PedidosListos.Clear();

        foreach (var pedido in pedidos)
            AgregarOActualizarPedido(pedido);
    }

    private async Task ProcesarMensajePushAsync(
        MensajeSocket mensaje)
    {
        if (mensaje.Tipo != TiposMensaje.NUEVO_PEDIDO_COCINA)
            return;

        var pedido = JsonSerializer
            .Deserialize<PedidoCocinaDTO>(mensaje.Datos);

        if (pedido == null)
            return;

        await Application.Current.Dispatcher
            .InvokeAsync(() =>
            {
                AgregarOActualizarPedido(pedido);
            });
    }

    private void AgregarOActualizarPedido(
        PedidoCocinaDTO pedido)
    {
        if (!_pedidos.TryGetValue(
                pedido.IdPedido,
                out var item))
        {
            item = new PedidoCocinaItemModel(pedido);
            _pedidos[pedido.IdPedido] = item;
        }
        else
        {
            item.ActualizarEstado(pedido.Estado);
        }

        item.EstablecerProductos(pedido);
        UbicarEnColumna(item);
    }

    private void UbicarEnColumna(
        PedidoCocinaItemModel item)
    {
        PedidosPendientes.Remove(item);
        PedidosPreparacion.Remove(item);
        PedidosListos.Remove(item);

        switch (item.Estado)
        {
            case EstadosPedido.Pendiente:
                if (!PedidosPendientes.Contains(item))
                    PedidosPendientes.Add(item);
                break;

            case EstadosPedido.Preparacion:
                if (!PedidosPreparacion.Contains(item))
                    PedidosPreparacion.Add(item);
                break;

            case EstadosPedido.Listo:
                if (!PedidosListos.Contains(item))
                    PedidosListos.Add(item);
                break;

            default:
                _pedidos.Remove(item.IdPedido);
                break;
        }
    }

    [RelayCommand]
    private async Task TomarPedido(
        PedidoCocinaItemModel? pedido)
    {
        await EjecutarSeguroAsync(() =>
            CambiarEstadoAsync(pedido, EstadosPedido.Preparacion));
    }

    [RelayCommand]
    private async Task MarcarListo(
        PedidoCocinaItemModel? pedido)
    {
        await EjecutarSeguroAsync(() =>
            CambiarEstadoAsync(pedido, EstadosPedido.Listo));
    }

    [RelayCommand]
    private async Task MarcarEntregado(
        PedidoCocinaItemModel? pedido)
    {
        await EjecutarSeguroAsync(() =>
            CambiarEstadoAsync(pedido, EstadosPedido.Entregado));
    }

    private async Task CambiarEstadoAsync(
        PedidoCocinaItemModel? pedido,
        string estadoNuevo)
    {
        if (pedido == null)
            return;

        var exito = await SocketHelper.EnviarComando(
            _socket,
            TiposMensaje.CAMBIAR_ESTADO_PEDIDO,
            new CambiarEstadoPedidoRequest
            {
                IdPedido = pedido.IdPedido,
                EstadoNuevo = estadoNuevo
            });

        if (!exito)
        {
            MostrarError("No se pudo actualizar el estado del pedido.");
            return;
        }

        pedido.ActualizarEstado(estadoNuevo);
        UbicarEnColumna(pedido);
        MostrarExito($"Pedido #{pedido.IdPedido} → {estadoNuevo}");
    }
}
