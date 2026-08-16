namespace BibliotecaCompartida.DTOs;

public class CambiarEstadoPedidoRequest
{
    public int IdPedido { get; set; }

    public string EstadoNuevo { get; set; } = string.Empty;
}
