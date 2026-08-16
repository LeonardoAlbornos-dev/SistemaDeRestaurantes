using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using BibliotecaCompartida.Config;

namespace BibliotecaCompartida.Network;

public class SocketClient
{
    private static readonly HashSet<string> TiposPush =
    [
        TiposMensaje.PEDIDO_ACTUALIZADO,
        TiposMensaje.NUEVO_PEDIDO_COCINA,
        TiposMensaje.NUEVO_PEDIDO,
        TiposMensaje.SOLICITAR_CUENTA
    ];

    private TcpClient? _cliente;

    private StreamReader? _reader;

    private StreamWriter? _writer;

    private readonly SemaphoreSlim _escritura = new(1, 1);

    private readonly SemaphoreSlim _esperaLock = new(1, 1);

    private TaskCompletionSource<string>? _respuestaPendiente;

    public bool ProcesamientoActivo { get; private set; }

    public event Func<MensajeSocket, Task>? MensajePushRecibido;

    public async Task ConectarAsync(
        string? host = null,
        int? puerto = null)
    {
        _cliente = new TcpClient();

        await _cliente.ConnectAsync(
            host ?? ServerConfig.Host,
            puerto ?? ServerConfig.Puerto);

        var stream = _cliente.GetStream();

        _reader = new StreamReader(stream, Encoding.UTF8);

        _writer = new StreamWriter(stream, Encoding.UTF8)
        {
            AutoFlush = true
        };
    }

    public void IniciarProcesamiento()
    {
        if (ProcesamientoActivo)
            return;

        ProcesamientoActivo = true;

        _ = Task.Run(ProcesarMensajesAsync);
    }

    public void IniciarEscucha(
        Func<string, Task> onMensajeRecibido)
    {
        MensajePushRecibido += async mensaje =>
        {
            await onMensajeRecibido(
                JsonSerializer.Serialize(mensaje));
        };

        IniciarProcesamiento();
    }

    public async Task EnviarAsync(string mensaje)
    {
        if (_writer == null)
            throw new InvalidOperationException(
                "No hay conexión activa con el servidor.");

        await _escritura.WaitAsync();
        try
        {
            await _writer.WriteLineAsync(mensaje);
        }
        finally
        {
            _escritura.Release();
        }
    }

    public async Task<string?> RecibirAsync()
    {
        if (_reader == null)
            return null;

        return await _reader.ReadLineAsync();
    }

    public async Task<string?> EnviarYEsperarAsync(
        string mensaje,
        TimeSpan? timeout = null)
    {
        if (!ProcesamientoActivo)
            throw new InvalidOperationException(
                "Debe llamar IniciarProcesamiento antes de usar EnviarYEsperarAsync.");

        var tcs = new TaskCompletionSource<string>(
            TaskCreationOptions.RunContinuationsAsynchronously);

        await _esperaLock.WaitAsync();
        _respuestaPendiente = tcs;
        _esperaLock.Release();

        await EnviarAsync(mensaje);

        using var cts = new CancellationTokenSource(
            timeout ?? TimeSpan.FromSeconds(30));

        await using var reg = cts.Token.Register(
            () => tcs.TrySetCanceled());

        try
        {
            return await tcs.Task;
        }
        catch (OperationCanceledException)
        {
            return null;
        }
    }

    private async Task ProcesarMensajesAsync()
    {
        try
        {
            while (_cliente?.Connected == true)
            {
                var linea = await _reader!.ReadLineAsync();

                if (linea == null)
                    break;

                await ProcesarLineaAsync(linea);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(
                $"Error en listener: {ex.Message}");
        }
    }

    private async Task ProcesarLineaAsync(string linea)
    {
        try
        {
        var mensaje = JsonSerializer
            .Deserialize<MensajeSocket>(linea);

        if (mensaje == null)
            return;

        if (TiposPush.Contains(mensaje.Tipo)
            && MensajePushRecibido != null)
        {
            await MensajePushRecibido.Invoke(mensaje);
            return;
        }

        TaskCompletionSource<string>? pendiente;

        await _esperaLock.WaitAsync();
        pendiente = _respuestaPendiente;
        _respuestaPendiente = null;
        _esperaLock.Release();

        pendiente?.TrySetResult(linea);
        }
        catch
        {
        }
    }
}
