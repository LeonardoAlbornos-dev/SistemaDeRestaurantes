using System.Collections.ObjectModel;
using BibliotecaCompartida.DTOs;
using BibliotecaCompartida.Network;
using BibliotecaCompartida.Services;
using ClienteWPF.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Windows;

namespace ClienteWPF.ViewModels;

public partial class SucursalSelectionViewModel
    : ObservableObject
{
    public ObservableCollection<SucursalDTO>
        Sucursales { get; } = new();

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(EntrarCommand))]
    private SucursalDTO? sucursalSeleccionada;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(EntrarCommand))]
    private bool isBusy;

    [ObservableProperty]
    private bool cargando;

    [ObservableProperty]
    private string mensajeError = string.Empty;

    private SocketClient? _socket;
    private readonly Window _ventana;

    public SucursalSelectionViewModel(Window ventana)
    {
        _ventana = ventana;
    }

    public async Task InicializarAsync()
    {
        await CargarSucursalesAsync();
    }

    private bool PuedeEntrar() =>
        !IsBusy &&
        SucursalSeleccionada != null;

    [RelayCommand]
    private async Task Actualizar()
    {
        await CargarSucursalesAsync();
    }

    private async Task CargarSucursalesAsync()
    {
        MensajeError = string.Empty;
        Cargando = true;
        IsBusy = true;

        try
        {
            if (_socket == null)
            {
                _socket = new SocketClient();
                await _socket.ConectarAsync();
                _socket.IniciarProcesamiento();
            }

            var lista =
                await SocketHelper
                    .EnviarYObtener<List<SucursalDTO>>(
                        _socket,
                        TiposMensaje.OBTENER_SUCURSALES,
                        null,
                        TiposMensaje.OBTENER_SUCURSALES);

            Sucursales.Clear();

            if (lista == null || lista.Count == 0)
            {
                MensajeError =
                    "No hay sucursales disponibles.";
                return;
            }

            foreach (var s in lista)
                Sucursales.Add(s);
        }
        catch (Exception ex)
        {
            MensajeError = ex.Message.Contains(
                    "connect",
                    StringComparison.OrdinalIgnoreCase)
                ? "No se pudo conectar con el servidor."
                : ex.Message;
        }
        finally
        {
            Cargando = false;
            IsBusy = false;
        }
    }

    [RelayCommand(CanExecute = nameof(PuedeEntrar))]
    private async Task Entrar()
    {
        if (SucursalSeleccionada == null ||
            _socket == null)
            return;

        MensajeError = string.Empty;
        IsBusy = true;

        try
        {
            MesaSession.IdSucursal =
                SucursalSeleccionada.IdSucursal;

            var mesaView = new MesaInicioView(
                _socket,
                SucursalSeleccionada.IdSucursal,
                SucursalSeleccionada.Nombre);

            _socket = null;
            mesaView.Show();
            _ventana.Close();
        }
        catch (Exception ex)
        {
            MensajeError = ex.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }
}
