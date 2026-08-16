using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;

namespace UICompartida.ViewModels;

public partial class StatusViewModel : ObservableObject
{
    private CancellationTokenSource? _mensajeCts;

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private string mensajeEstado = string.Empty;

    [ObservableProperty]
    private string tipoMensaje = "Info";

    protected void MostrarMensajeConTemporizador(string mensaje, string tipo, int delayMs = 4000)
    {
        MensajeEstado = mensaje;
        TipoMensaje = tipo;

        _mensajeCts?.Cancel();
        _mensajeCts = new CancellationTokenSource();

        var token = _mensajeCts.Token;

        Task.Run(async () =>
        {
            try
            {
                await Task.Delay(delayMs, token);
                if (!token.IsCancellationRequested)
                {
                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        LimpiarMensaje();
                    });
                }
            }
            catch (TaskCanceledException) { }
        });
    }

    protected void MostrarInfo(string mensaje)
    {
        MostrarMensajeConTemporizador(mensaje, "Info");
    }

    protected void MostrarExito(string mensaje)
    {
        MostrarMensajeConTemporizador(mensaje, "Success");
    }

    protected void MostrarAdvertencia(string mensaje)
    {
        MostrarMensajeConTemporizador(mensaje, "Warning");
    }

    protected void MostrarError(string mensaje)
    {
        MostrarMensajeConTemporizador(mensaje, "Error", 6000);
    }

    protected void LimpiarMensaje()
    {
        MensajeEstado = string.Empty;
        TipoMensaje = "Info";
    }

    protected async Task EjecutarSeguroAsync(
        Func<Task> accion)
    {
        if (IsBusy)
            return;

        IsBusy = true;

        try
        {
            await accion();
        }
        catch (OperationCanceledException)
        {
            MostrarError(
                "Tiempo de espera agotado. Verifique la conexión con el servidor.");
        }
        catch (IOException)
        {
            MostrarError(
                "Error de conexión con el servidor.");
        }
        catch (System.Net.Sockets.SocketException)
        {
            MostrarError(
                "No se pudo comunicar con el servidor.");
        }
        catch (Exception ex)
        {
            MostrarError($"Error inesperado: {ex.Message}");
        }
        finally
        {
            IsBusy = false;
        }
    }
}
