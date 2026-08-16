namespace BibliotecaCompartida.DTOs;

public class PedidoCocinaDTO
{
    public int IdPedido { get; set; }

    public int NumeroComanda { get; set; }

    public int IdCuenta { get; set; }

    public int NumeroMesa { get; set; }

    public string Estado { get; set; } = string.Empty;

    public List<DetallePedidoCocinaDTO>
        Productos { get; set; }
        = new();
}
