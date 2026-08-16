using System.Collections.ObjectModel;
using BibliotecaCompartida.Config;
using BibliotecaCompartida.DTOs;
using BibliotecaCompartida.Network;
using BibliotecaCompartida.Services;
using ClienteWPF.Models;
using ClienteWPF.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Windows;

namespace ClienteWPF.ViewModels;

public partial class MesaInicioViewModel : ObservableObject
{
    public ObservableCollection<MesaModel> Mesas { get; } = new();

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(ComenzarCommand))]
    private MesaModel? mesaSeleccionada;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(ComenzarCommand))]
    [NotifyCanExecuteChangedFor(nameof(ActualizarMesasCommand))]
    private bool isBusy;

    [ObservableProperty]
    private string mensajeError = string.Empty;

    [ObservableProperty]
    private bool cargandoMesas;

    [ObservableProperty]
    private string nombreSucursal = string.Empty;

    private SocketClient? _socket;
    private readonly int _idSucursal;
    private readonly Window _ventana;
    private readonly bool _tieneSeleccionSucursal;

    // Constructor con sucursal pre-seleccionada (desde SucursalSelectionView)
    public MesaInicioViewModel(
        Window ventana,
        SocketClient socket,
        int idSucursal,
        string nombreSucursalParam)
    {
        _ventana = ventana;
        _socket = socket;
        _idSucursal = idSucursal;
        NombreSucursal = nombreSucursalParam;
        _tieneSeleccionSucursal = true;
    }

    // Constructor por defecto (usa MesaConfig)
    public MesaInicioViewModel(Window ventana)
    {
        _ventana = ventana;
        _idSucursal = MesaConfig.IdSucursal;
        NombreSucursal = $"Sucursal {_idSucursal}";
        _tieneSeleccionSucursal = false;
    }

    partial void OnMesaSeleccionadaChanged(MesaModel? value)
    {
        MensajeError = string.Empty;

        if (value != null && !value.TieneCuentaAbierta)
        {
            MensajeError =
                "Esta mesa no tiene cuenta abierta. Pida al mesero que la habilite.";
        }
    }

    public async Task InicializarAsync()
    {
        await CargarMesasAsync();
    }

    private bool PuedeComenzar() =>
        !IsBusy
        && MesaSeleccionada != null
        && MesaSeleccionada.TieneCuentaAbierta;

    private bool PuedeActualizar() => !IsBusy;

    [RelayCommand(CanExecute = nameof(PuedeActualizar))]
    private async Task ActualizarMesas()
    {
        await CargarMesasAsync();
    }

    [RelayCommand]
    private void Volver()
    {
        var seleccion = new SucursalSelectionView();
        seleccion.Show();
        _ventana.Close();
    }

    private async Task CargarMesasAsync()
    {
        MensajeError = string.Empty;
        IsBusy = true;
        CargandoMesas = true;

        var numeroPrevio = MesaSeleccionada?.NumeroMesa;

        try
        {
            if (_socket == null)
            {
                _socket = new SocketClient();
                await _socket.ConectarAsync();
                _socket.IniciarProcesamiento();
            }

            var mesas = await SocketHelper.EnviarYObtener<
                List<MesaDTO>>(
                _socket,
                TiposMensaje.OBTENER_MESAS,
                new ObtenerMesasRequest
                {
                    IdSucursal = _idSucursal
                },
                TiposMensaje.OBTENER_MESAS);

            if (mesas == null)
            {
                MensajeError =
                    "No se pudieron cargar las mesas. Verifique que el servidor esté en ejecución.";

                Mesas.Clear();
                MesaSeleccionada = null;
                return;
            }

            Mesas.Clear();

            foreach (var mesa in mesas.OrderBy(m => m.NumeroMesa))
            {
                Mesas.Add(new MesaModel
                {
                    IdMesa = mesa.IdMesa,
                    NumeroMesa = mesa.NumeroMesa,
                    Estado = mesa.Estado == "Ocupada" ? "Abierta" : mesa.Estado,
                    IdCuenta = mesa.IdCuenta
                });
            }

            MesaSeleccionada = numeroPrevio.HasValue
                ? Mesas.FirstOrDefault(m => m.NumeroMesa == numeroPrevio.Value)
                : null;
        }
        catch (Exception ex)
        {
            MensajeError = ex.Message.Contains(
                    "connect",
                    StringComparison.OrdinalIgnoreCase)
                ? "No se pudo conectar con el servidor. Verifique que esté en ejecución."
                : ex.Message;

            Mesas.Clear();
            MesaSeleccionada = null;
        }
        finally
        {
            CargandoMesas = false;
            IsBusy = false;
        }
    }

    [RelayCommand(CanExecute = nameof(PuedeComenzar))]
    private async Task Comenzar()
    {
        if (MesaSeleccionada == null || _socket == null)
            return;

        MensajeError = string.Empty;
        IsBusy = true;

        try
        {
            var respuesta = await SocketHelper.EnviarYObtener<
                ObtenerCuentaPorMesaResponse>(
                _socket,
                TiposMensaje.OBTENER_CUENTA_POR_MESA,
                new ObtenerCuentaPorMesaRequest
                {
                    IdSucursal = _idSucursal,
                    NumeroMesa = MesaSeleccionada.NumeroMesa
                },
                TiposMensaje.OBTENER_CUENTA_POR_MESA);

            if (respuesta == null || !respuesta.Exito)
            {
                MensajeError = respuesta?.Mensaje
                    ?? "No hay cuenta abierta en esta mesa. Pida al mesero que la abra.";

                await CargarMesasAsync();
                return;
            }

            MesaSession.IdSucursal = _idSucursal;
            MesaSession.NumeroMesa = MesaSeleccionada.NumeroMesa;
            MesaSession.IdCuentaActiva = respuesta.Cuenta!.IdCuenta;

            var mesaView = new MesaView(_socket);
            _socket = null;
            mesaView.Show();
            _ventana.Close();
        }
        catch (Exception ex)
        {
            MensajeError = ex.Message.Contains(
                    "connect",
                    StringComparison.OrdinalIgnoreCase)
                ? "No se pudo conectar con el servidor. Verifique que esté en ejecución."
                : ex.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }
}
