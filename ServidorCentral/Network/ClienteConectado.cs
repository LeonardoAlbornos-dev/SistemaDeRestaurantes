using System.Net.Sockets;
using System.IO;
using System.Text;
using System.Text.Json;
using BibliotecaCompartida.Config;
using BibliotecaCompartida.DTOs;
using BibliotecaCompartida.Network;

namespace ServidorCentral.Network;

public class ClienteConectado
{
    public TcpClient TcpClient { get; set; } = null!;

    public NetworkStream Stream { get; set; } = null!;

    public StreamReader Reader { get; set; } = null!;

    public StreamWriter Writer { get; set; } = null!;

    public readonly SemaphoreSlim Escritura = new(1, 1);

    public int IdUsuario { get; set; }

    public int IdSucursal { get; set; }

    public string Usuario { get; set; } = string.Empty;

    public string Rol { get; set; } = string.Empty;

    public bool Autenticado { get; set; }
}
