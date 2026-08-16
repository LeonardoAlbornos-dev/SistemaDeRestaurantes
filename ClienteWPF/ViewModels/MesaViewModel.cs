using System.Collections.ObjectModel;
using BibliotecaCompartida.DTOs;
using BibliotecaCompartida.Network;
using BibliotecaCompartida.Services;
using ClienteWPF.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using UICompartida.ViewModels;

namespace ClienteWPF.ViewModels;

public partial class MesaViewModel : StatusViewModel
{
    private readonly SocketClient _socket;

    private List<ProductoDTO> _todosLosProductos = [];

    public ObservableCollection<string> Categorias { get; } = new();

    public ObservableCollection<ProductoDTO> ProductosFiltrados { get; } = new();

    public ObservableCollection<CarritoItemModel> Carrito { get; } = new();

    public ObservableCollection<ItemCuentaDTO> MiCuenta { get; } = new();

    [ObservableProperty]
    private string? categoriaSeleccionada;

    [ObservableProperty]
    private int? idCuentaActiva;

    [ObservableProperty]
    private int numeroMesa;

    [ObservableProperty]
    private decimal subTotalCuenta;

    [ObservableProperty]
    private int cantidadAgregar = 1;

    [ObservableProperty]
    private string notasProducto = string.Empty;

    public bool PuedeOrdenar => IdCuentaActiva.HasValue;

    private bool PuedeEnviarPedido() =>
        PuedeOrdenar && Carrito.Count > 0;

    public MesaViewModel(SocketClient socket)
    {
        _socket = socket;
        NumeroMesa = MesaSession.NumeroMesa;
        IdCuentaActiva = MesaSession.IdCuentaActiva;
    }

    public async Task InicializarAsync()
    {
        await CargarMenuAsync();
        await ActualizarCuentaAsync();
    }

    private async Task CargarMenuAsync()
    {
        var productos = await SocketHelper.EnviarYObtener<
            List<ProductoDTO>>(
            _socket,
            TiposMensaje.OBTENER_PRODUCTOS,
            null,
            TiposMensaje.OBTENER_PRODUCTOS);

        if (productos == null)
        {
            MostrarError("No se pudo cargar el menú.");
            return;
        }

        _todosLosProductos = productos
            .Where(p => p.Estado)
            .OrderBy(p => p.NombreCategoria)
            .ThenBy(p => p.Nombre)
            .ToList();

        Categorias.Clear();

        foreach (var categoria in _todosLosProductos
                     .Select(p => p.NombreCategoria)
                     .Distinct())
        {
            Categorias.Add(categoria);
        }

        if (Categorias.Count > 0)
            CategoriaSeleccionada = Categorias[0];
    }

    partial void OnCategoriaSeleccionadaChanged(string? value)
    {
        FiltrarProductos();
    }

    private void FiltrarProductos()
    {
        ProductosFiltrados.Clear();

        if (string.IsNullOrEmpty(CategoriaSeleccionada))
            return;

        foreach (var producto in _todosLosProductos
                     .Where(p => p.NombreCategoria == CategoriaSeleccionada))
        {
            ProductosFiltrados.Add(producto);
        }
    }

    [RelayCommand]
    private void AgregarProducto(ProductoDTO? producto)
    {
        if (producto == null || !PuedeOrdenar)
            return;

        if (CantidadAgregar < 1)
        {
            MostrarAdvertencia("La cantidad debe ser al menos 1.");
            return;
        }

        Carrito.Add(new CarritoItemModel
        {
            IdProducto = producto.IdProducto,
            Nombre = producto.Nombre,
            Cantidad = CantidadAgregar,
            Precio = producto.Precio,
            Notas = NotasProducto
        });

        CantidadAgregar = 1;
        NotasProducto = string.Empty;
        EnviarPedidoCommand.NotifyCanExecuteChanged();
    }

    [RelayCommand]
    private void QuitarDelCarrito(CarritoItemModel? item)
    {
        if (item != null)
            Carrito.Remove(item);

        EnviarPedidoCommand.NotifyCanExecuteChanged();
    }

    [RelayCommand(CanExecute = nameof(PuedeEnviarPedido))]
    private async Task EnviarPedido()
    {
        if (!IdCuentaActiva.HasValue)
            return;

        if (Carrito.Count == 0)
        {
            MostrarAdvertencia("Agregue productos a su pedido.");
            return;
        }

        await EjecutarSeguroAsync(async () =>
        {
            var respuesta = await SocketHelper.EnviarYObtener<
                SolicitarPedidoMesaResponse>(
                _socket,
                TiposMensaje.SOLICITAR_PEDIDO_MESA,
                new SolicitarPedidoMesaRequest
                {
                    IdCuenta = IdCuentaActiva.Value,
                    NumeroMesa = NumeroMesa,
                    IdSucursal = MesaSession.IdSucursal,
                    Resumen = string.Join(
                        ", ",
                        Carrito.Select(c => $"{c.Cantidad}x {c.Nombre}")),
                    Detalles = Carrito.Select(c =>
                        new DetallePedidoDTO
                        {
                            IdProducto = c.IdProducto,
                            Cantidad = c.Cantidad,
                            Notas = c.Notas
                        }).ToList()
                },
                TiposMensaje.SOLICITAR_PEDIDO_MESA);

            if (respuesta == null || !respuesta.Exito)
            {
                MostrarError(respuesta?.Mensaje
                    ?? "No se pudo enviar el pedido. Verifique la conexión.");
                return;
            }

            Carrito.Clear();
            EnviarPedidoCommand.NotifyCanExecuteChanged();
            MostrarExito(
                "Pedido enviado a caja. Un mesero lo confirmará en breve.");
        });
    }

    [RelayCommand]
    private async Task ActualizarCuenta()
    {
        await EjecutarSeguroAsync(ActualizarCuentaAsync);
    }

    [RelayCommand]
    private async Task SolicitarCuenta()
    {
        if (!IdCuentaActiva.HasValue)
            return;

        await EjecutarSeguroAsync(async () =>
        {
            var exito = await SocketHelper.EnviarComando(
                _socket,
                TiposMensaje.SOLICITAR_CUENTA_MESA,
                new SolicitarCuentaMesaRequest
                {
                    IdSucursal = MesaSession.IdSucursal,
                    NumeroMesa = NumeroMesa,
                    SubTotal = SubTotalCuenta
                },
                TiposMensaje.SOLICITAR_CUENTA_MESA);

            if (!exito)
            {
                MostrarError("No se pudo enviar la solicitud de cuenta.");
                return;
            }

            MostrarInfo(
                $"Solicitud enviada — Mesa {NumeroMesa}, total: {SubTotalCuenta:C2}. " +
                "Un mesero acudirá para cerrar su cuenta.");
        });
    }

    private async Task ActualizarCuentaAsync()
    {
        if (!IdCuentaActiva.HasValue)
            return;

        var cuenta = await SocketHelper.EnviarYObtener<
            CuentaDetalleDTO>(
            _socket,
            TiposMensaje.OBTENER_CUENTA,
            new ObtenerCuentaRequest
            {
                IdCuenta = IdCuentaActiva.Value
            },
            TiposMensaje.OBTENER_CUENTA);

        if (cuenta == null)
            return;

        AplicarCuenta(cuenta);
    }

    private void AplicarCuenta(CuentaDetalleDTO cuenta)
    {
        IdCuentaActiva = cuenta.IdCuenta;
        NumeroMesa = cuenta.NumeroMesa;
        SubTotalCuenta = cuenta.SubTotal;
        MesaSession.IdCuentaActiva = cuenta.IdCuenta;

        MiCuenta.Clear();

        foreach (var item in cuenta.Items)
            MiCuenta.Add(item);

        OnPropertyChanged(nameof(PuedeOrdenar));
        EnviarPedidoCommand.NotifyCanExecuteChanged();
    }
}
