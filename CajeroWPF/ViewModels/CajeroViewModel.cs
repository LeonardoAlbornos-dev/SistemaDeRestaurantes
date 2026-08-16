using System.Collections.ObjectModel;
using System.Text.Json;
using System.Windows;
using BibliotecaCompartida.DTOs;
using BibliotecaCompartida.Network;
using BibliotecaCompartida.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using UICompartida.ViewModels;
using CajeroWPF.Models;
using CommunityToolkit.Mvvm.Input;

namespace CajeroWPF.ViewModels;

public partial class CajeroViewModel
    : StatusViewModel
{
    private readonly SocketClient _socket;

    public ObservableCollection<MesaModel> Mesas { get; } = new();

    public ObservableCollection<ItemCuentaDTO> ItemsCuenta { get; } = new();

    public ObservableCollection<ProductoDTO> Productos { get; } = new();

    public ObservableCollection<CarritoItemModel> Carrito { get; } = new();

    public ObservableCollection<string> Notificaciones { get; } = new();

    public ObservableCollection<SolicitudPedidoMesaModel>
        PedidosMesaPendientes { get; } = new();

    public string[] MetodosPago { get; } =
        ["Efectivo", "Tarjeta", "Transferencia"];

    [ObservableProperty]
    private MesaModel? mesaSeleccionada;

    [ObservableProperty]
    private ProductoDTO? productoSeleccionado;

    [ObservableProperty]
    private int cantidadPedido = 1;

    [ObservableProperty]
    private string notasPedido = string.Empty;

    [ObservableProperty]
    private int? idCuentaActiva;

    [ObservableProperty]
    private int numeroMesaActiva;

    [ObservableProperty]
    private decimal subTotalCuenta;

    [ObservableProperty]
    private decimal propina;

    [ObservableProperty]
    private string metodoPago = "Efectivo";

    [ObservableProperty]
    private string? nitCliente;

    [ObservableProperty]
    private string? nombreCliente;

    [ObservableProperty]
    private SolicitudPedidoMesaModel? solicitudMesaSeleccionada;

    public bool TieneCuentaActiva =>
        IdCuentaActiva.HasValue;

    private bool PuedeEnviarPedido() =>
        TieneCuentaActiva && Carrito.Count > 0;

    public CajeroViewModel(SocketClient socket)
    {
        _socket = socket;
        _socket.IniciarProcesamiento();
        _socket.MensajePushRecibido +=
            ProcesarMensajePushAsync;
    }

    public async Task InicializarAsync()
    {
        await CargarMesas();
        await CargarProductos();
        await CargarPedidosMesaPendientesAsync();
    }

    partial void OnMesaSeleccionadaChanged(
        MesaModel? value)
    {
        _ = CargarCuentaMesaAsync();
    }

    public async Task CargarMesas()
    {
        var mesas = await SocketHelper.EnviarYObtener<
            List<MesaDTO>>(
            _socket,
            TiposMensaje.OBTENER_MESAS,
            new ObtenerMesasRequest
            {
                IdSucursal = SesionActual.IdSucursal
            },
            TiposMensaje.OBTENER_MESAS);

        if (mesas == null)
            return;

        Mesas.Clear();

        foreach (var mesa in mesas)
        {
            Mesas.Add(new MesaModel
            {
                IdMesa = mesa.IdMesa,
                NumeroMesa = mesa.NumeroMesa,
                Estado = mesa.Estado,
                IdCuenta = mesa.IdCuenta
            });
        }
    }

    private async Task CargarProductos()
    {
        var productos = await SocketHelper.EnviarYObtener<
            List<ProductoDTO>>(
            _socket,
            TiposMensaje.OBTENER_PRODUCTOS,
            null,
            TiposMensaje.OBTENER_PRODUCTOS);

        if (productos == null)
            return;

        Productos.Clear();

        foreach (var producto in productos
                     .Where(p => p.Estado)
                     .OrderBy(p => p.NombreCategoria)
                     .ThenBy(p => p.Nombre))
        {
            Productos.Add(producto);
        }
    }

    private async Task CargarCuentaMesaAsync()
    {
        LimpiarCuenta();

        if (MesaSeleccionada?.IdCuenta == null)
            return;

        await CargarCuentaAsync(
            MesaSeleccionada.IdCuenta.Value,
            MesaSeleccionada.NumeroMesa);
    }

    private async Task CargarCuentaAsync(
        int idCuenta,
        int numeroMesa)
    {
        var cuenta = await SocketHelper.EnviarYObtener<
            CuentaDetalleDTO>(
            _socket,
            TiposMensaje.OBTENER_CUENTA,
            new ObtenerCuentaRequest
            {
                IdCuenta = idCuenta
            },
            TiposMensaje.OBTENER_CUENTA);

        if (cuenta == null)
        {
            MostrarError(
                "No se pudo cargar la cuenta de la mesa. Verifique la conexión con el servidor.");
            return;
        }

        IdCuentaActiva = cuenta.IdCuenta;
        NumeroMesaActiva = numeroMesa;
        SubTotalCuenta = cuenta.SubTotal;

        ItemsCuenta.Clear();

        foreach (var item in cuenta.Items)
            ItemsCuenta.Add(item);

        OnPropertyChanged(nameof(TieneCuentaActiva));
    }

    [RelayCommand]
    private async Task AbrirCuenta()
    {
        if (MesaSeleccionada == null)
        {
            MostrarAdvertencia("Seleccione una mesa.");
            return;
        }

        if (MesaSeleccionada.Estado != "Libre")
        {
            MostrarAdvertencia("La mesa no está disponible.");
            return;
        }

        await EjecutarSeguroAsync(async () =>
        {
            var abrir = await SocketHelper.EnviarYObtener<
                AbrirCuentaResponse>(
                _socket,
                TiposMensaje.ABRIR_CUENTA,
                new AbrirCuentaRequest
                {
                    IdMesa = MesaSeleccionada.IdMesa,
                    IdUsuario = SesionActual.IdUsuario
                },
                TiposMensaje.ABRIR_CUENTA);

            if (abrir == null || !abrir.Exito)
            {
                MostrarError(abrir?.Mensaje ?? "Error al abrir cuenta.");
                return;
            }

            MostrarExito($"Cuenta #{abrir.IdCuenta} abierta en mesa {MesaSeleccionada.NumeroMesa}");

            await CargarMesas();

            MesaSeleccionada = Mesas.FirstOrDefault(
                m => m.IdMesa == MesaSeleccionada?.IdMesa);

            if (MesaSeleccionada != null)
            {
                MesaSeleccionada.IdCuenta = abrir.IdCuenta;
                await CargarCuentaAsync(
                    abrir.IdCuenta,
                    MesaSeleccionada.NumeroMesa);
            }

            EnviarPedidoCommand.NotifyCanExecuteChanged();
        });
    }

    [RelayCommand]
    private void AgregarAlCarrito()
    {
        if (ProductoSeleccionado == null)
            return;

        if (!IdCuentaActiva.HasValue)
        {
            MostrarAdvertencia("Seleccione una mesa con cuenta abierta.");
            return;
        }

        if (CantidadPedido < 1)
        {
            MostrarAdvertencia("La cantidad debe ser al menos 1.");
            return;
        }

        Carrito.Add(new CarritoItemModel
        {
            IdProducto = ProductoSeleccionado.IdProducto,
            Nombre = ProductoSeleccionado.Nombre,
            Cantidad = CantidadPedido,
            Precio = ProductoSeleccionado.Precio,
            Notas = NotasPedido
        });

        CantidadPedido = 1;
        NotasPedido = string.Empty;
        EnviarPedidoCommand.NotifyCanExecuteChanged();
    }

    [RelayCommand]
    private void QuitarDelCarrito(
        CarritoItemModel? item)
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
            MostrarAdvertencia("Agregue productos al pedido.");
            return;
        }

        await EjecutarSeguroAsync(async () =>
        {
            var request = new CrearPedidoRequest
            {
                IdCuenta = IdCuentaActiva.Value,
                IdUsuario = SesionActual.IdUsuario,
                Detalles = Carrito.Select(c =>
                    new DetallePedidoDTO
                    {
                        IdProducto = c.IdProducto,
                        Cantidad = c.Cantidad,
                        Notas = c.Notas
                    }).ToList()
            };

            var respuesta = await SocketHelper.EnviarYObtener<
                CrearPedidoResponse>(
                _socket,
                TiposMensaje.CREAR_PEDIDO,
                request,
                TiposMensaje.CREAR_PEDIDO);

            if (respuesta == null || !respuesta.Exito)
            {
                MostrarError(respuesta?.Mensaje ?? "Error al crear el pedido.");
                return;
            }

            Carrito.Clear();
            EnviarPedidoCommand.NotifyCanExecuteChanged();
            MostrarExito($"Pedido #{respuesta.IdPedido} enviado a cocina.");

            await CargarCuentaAsync(
                IdCuentaActiva.Value,
                NumeroMesaActiva);
        });
    }

    [RelayCommand]
    private async Task CerrarCuenta()
    {
        if (!IdCuentaActiva.HasValue)
            return;

        var confirmar = MessageBox.Show(
            $"¿Cerrar cuenta de mesa {NumeroMesaActiva}?\n" +
            $"Subtotal: {SubTotalCuenta:C2}\n" +
            $"Propina: {Propina:C2}\n" +
            $"Total: {SubTotalCuenta + Propina:C2}",
            "Confirmar cobro",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);

        if (confirmar != MessageBoxResult.Yes)
            return;

        await EjecutarSeguroAsync(async () =>
        {
            var respuesta = await SocketHelper.EnviarYObtener<
                CerrarCuentaResponse>(
                _socket,
                TiposMensaje.CERRAR_CUENTA,
                new CerrarCuentaRequest
                {
                    IdCuenta = IdCuentaActiva.Value,
                    Propina = Propina,
                    MetodoPago = MetodoPago,
                    NitCliente = NitCliente,
                    NombreCliente = NombreCliente
                },
                TiposMensaje.CUENTA_CERRADA);

            if (respuesta == null || !respuesta.Exito)
            {
                MostrarError(respuesta?.Mensaje ?? "Error al cerrar la cuenta.");
                return;
            }

            MostrarExito($"Venta #{respuesta.IdVenta} registrada. Total: {respuesta.Total:C2}");

            LimpiarCuenta();
            Propina = 0;
            NitCliente = null;
            NombreCliente = null;

            await CargarMesas();
            EnviarPedidoCommand.NotifyCanExecuteChanged();
        });
    }

    private async Task CargarPedidosMesaPendientesAsync()
    {
        var pendientes = await SocketHelper.EnviarYObtener<
            List<SolicitudPedidoMesaDTO>>(
            _socket,
            TiposMensaje.OBTENER_PEDIDOS_MESA_PENDIENTES,
            new ObtenerPedidosMesaPendientesRequest
            {
                IdSucursal = SesionActual.IdSucursal
            },
            TiposMensaje.OBTENER_PEDIDOS_MESA_PENDIENTES);

        if (pendientes == null)
            return;

        PedidosMesaPendientes.Clear();

        foreach (var item in pendientes)
        {
            PedidosMesaPendientes.Add(
                new SolicitudPedidoMesaModel
                {
                    IdSolicitud = item.IdSolicitud,
                    NumeroMesa = item.NumeroMesa,
                    Resumen = item.Resumen,
                    Fecha = item.Fecha
                });
        }
    }

    [RelayCommand]
    private async Task ConfirmarPedidoMesa(
        SolicitudPedidoMesaModel? solicitud)
    {
        solicitud ??= SolicitudMesaSeleccionada;

        if (solicitud == null)
        {
            MostrarAdvertencia("Seleccione un pedido de mesa.");
            return;
        }

        await EjecutarSeguroAsync(async () =>
        {
            var respuesta = await SocketHelper.EnviarYObtener<
                CrearPedidoResponse>(
                _socket,
                TiposMensaje.APROBAR_PEDIDO,
                new AprobarPedidoMesaRequest
                {
                    IdSolicitud = solicitud.IdSolicitud,
                    IdUsuario = SesionActual.IdUsuario
                },
                TiposMensaje.APROBAR_PEDIDO);

            if (respuesta == null || !respuesta.Exito)
            {
                MostrarError(respuesta?.Mensaje
                    ?? "No se pudo confirmar el pedido.");
                return;
            }

            PedidosMesaPendientes.Remove(solicitud);
            SolicitudMesaSeleccionada = null;

            MostrarExito(
                $"Pedido de mesa {solicitud.NumeroMesa} confirmado → cocina #{respuesta.IdPedido}");

            AgregarNotificacion(
                $"Mesa {solicitud.NumeroMesa}: pedido #{respuesta.IdPedido} enviado a cocina");

            if (MesaSeleccionada?.NumeroMesa == solicitud.NumeroMesa
                && IdCuentaActiva.HasValue)
            {
                await CargarCuentaAsync(
                    IdCuentaActiva.Value,
                    NumeroMesaActiva);
            }
        });
    }

    [RelayCommand]
    private async Task RechazarPedidoMesa(
        SolicitudPedidoMesaModel? solicitud)
    {
        solicitud ??= SolicitudMesaSeleccionada;

        if (solicitud == null)
        {
            MostrarAdvertencia("Seleccione un pedido de mesa.");
            return;
        }

        await EjecutarSeguroAsync(async () =>
        {
            var exito = await SocketHelper.EnviarComando(
                _socket,
                TiposMensaje.RECHAZAR_PEDIDO,
                new RechazarPedidoMesaRequest
                {
                    IdSolicitud = solicitud.IdSolicitud
                },
                TiposMensaje.RECHAZAR_PEDIDO);

            if (!exito)
            {
                MostrarError("No se pudo rechazar el pedido.");
                return;
            }

            PedidosMesaPendientes.Remove(solicitud);
            SolicitudMesaSeleccionada = null;
            MostrarInfo($"Pedido de mesa {solicitud.NumeroMesa} rechazado.");
        });
    }

    private async Task ProcesarMensajePushAsync(
        MensajeSocket mensaje)
    {
        await Application.Current.Dispatcher.InvokeAsync(async () =>
        {
            if (mensaje.Tipo == TiposMensaje.NUEVO_PEDIDO)
            {
                var solicitud = JsonSerializer
                    .Deserialize<SolicitudPedidoMesaDTO>(
                        mensaje.Datos);

                if (solicitud == null)
                    return;

                if (PedidosMesaPendientes.Any(
                        x => x.IdSolicitud == solicitud.IdSolicitud))
                    return;

                PedidosMesaPendientes.Insert(
                    0,
                    new SolicitudPedidoMesaModel
                    {
                        IdSolicitud = solicitud.IdSolicitud,
                        NumeroMesa = solicitud.NumeroMesa,
                        Resumen = solicitud.Resumen,
                        Fecha = solicitud.Fecha
                    });

                AgregarNotificacion(
                    $"Nuevo pedido — Mesa {solicitud.NumeroMesa}");

                MostrarAdvertencia(
                    $"Pedido pendiente de mesa {solicitud.NumeroMesa}");

                return;
            }

            if (mensaje.Tipo == TiposMensaje.SOLICITAR_CUENTA)
            {
                var solicitud = JsonSerializer
                    .Deserialize<SolicitarCuentaMesaRequest>(
                        mensaje.Datos);

                if (solicitud == null)
                    return;

                AgregarNotificacion(
                    $"Mesa {solicitud.NumeroMesa} solicita la cuenta — {solicitud.SubTotal:C2}");

                MostrarInfo(
                    $"Mesa {solicitud.NumeroMesa} solicita cerrar cuenta.");

                return;
            }

            if (mensaje.Tipo != TiposMensaje.PEDIDO_ACTUALIZADO)
                return;

            var actualizacion = JsonSerializer
                .Deserialize<CambiarEstadoPedidoRequest>(
                    mensaje.Datos);

            if (actualizacion == null)
                return;

            AgregarNotificacion(
                $"Pedido #{actualizacion.IdPedido} → {actualizacion.EstadoNuevo}");

            if (IdCuentaActiva.HasValue)
            {
                await CargarCuentaAsync(
                    IdCuentaActiva.Value,
                    NumeroMesaActiva);
            }
        });
    }

    private void AgregarNotificacion(string texto)
    {
        var hora = DateTime.Now.ToString("HH:mm");
        Notificaciones.Insert(0, $"[{hora}] {texto}");

        while (Notificaciones.Count > 20)
            Notificaciones.RemoveAt(Notificaciones.Count - 1);
    }

    private void LimpiarCuenta()
    {
        IdCuentaActiva = null;
        NumeroMesaActiva = 0;
        SubTotalCuenta = 0;
        ItemsCuenta.Clear();
        Carrito.Clear();
        OnPropertyChanged(nameof(TieneCuentaActiva));
        EnviarPedidoCommand.NotifyCanExecuteChanged();
    }
}
