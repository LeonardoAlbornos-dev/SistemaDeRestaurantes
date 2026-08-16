using System.IO;
using System.Windows;
using System.Windows.Threading;

namespace UICompartida;

public static class ManejadorExcepcionesApp
{
    public static void Configurar(Application app)
    {
        app.DispatcherUnhandledException +=
            OnDispatcherUnhandledException;

        AppDomain.CurrentDomain.UnhandledException +=
            OnUnhandledException;

        TaskScheduler.UnobservedTaskException +=
            OnUnobservedTaskException;
    }

    private static void OnDispatcherUnhandledException(
        object sender,
        DispatcherUnhandledExceptionEventArgs e)
    {
        MostrarError(e.Exception);
        e.Handled = true;
    }

    private static void OnUnhandledException(
        object sender,
        UnhandledExceptionEventArgs e)
    {
        if (e.ExceptionObject is Exception ex)
            MostrarError(ex);
    }

    private static void OnUnobservedTaskException(
        object? sender,
        UnobservedTaskExceptionEventArgs e)
    {
        e.SetObserved();

        var ex = e.Exception.InnerException
            ?? e.Exception;

        Application.Current?.Dispatcher.Invoke(() =>
            MostrarError(ex));
    }

    private static void MostrarError(Exception ex)
    {
        var mensaje = ex switch
        {
            OperationCanceledException =>
                "Tiempo de espera agotado. Verifique la conexión.",
            IOException =>
                "Error de conexión con el servidor.",
            System.Net.Sockets.SocketException =>
                "No se pudo comunicar con el servidor.",
            _ => $"Error inesperado: {ex.Message}"
        };

        MessageBox.Show(
            mensaje,
            "Error",
            MessageBoxButton.OK,
            MessageBoxImage.Warning);
    }
}
