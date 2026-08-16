using System.Net;
using System.Net.Sockets;
using System.Text;
using BibliotecaCompartida.Config;
using ServidorCentral.Handlers;

namespace ServidorCentral.Network;

public class TcpServer
{
    private readonly TcpListener _listener;

    private readonly ClienteManager _clienteManager =
        ClienteManager.Instance;

    public TcpServer()
    {
        _listener =
            new TcpListener(
                IPAddress.Any,
                ServerConfig.Puerto);
    }

    public async Task IniciarAsync()
    {
        _listener.Start();

        Console.WriteLine(
            $"Servidor iniciado en puerto {ServerConfig.Puerto}");

        while (true)
        {
            var tcpClient =
                await _listener.AcceptTcpClientAsync();

            _ = Task.Run(() =>
                ProcesarClienteAsync(tcpClient));
        }
    }

    private async Task ProcesarClienteAsync(
        TcpClient tcpClient)
    {
        var stream = tcpClient.GetStream();

        var cliente = new ClienteConectado
        {
            TcpClient = tcpClient,
            Stream = stream,
            Reader = new StreamReader(stream, Encoding.UTF8),
            Writer = new StreamWriter(stream, Encoding.UTF8)
            {
                AutoFlush = true
            }
        };

        _clienteManager.Agregar(cliente);

        Console.WriteLine("Nuevo cliente conectado");

        try
        {
            while (tcpClient.Connected)
            {
                var mensaje =
                    await cliente.Reader.ReadLineAsync();

                if (mensaje == null)
                    break;

                await MessageDispatcher
                    .ProcesarMensaje(cliente, mensaje);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
        finally
        {
            _clienteManager.Eliminar(cliente);

            tcpClient.Close();

            Console.WriteLine("Cliente desconectado");
        }
    }
}
