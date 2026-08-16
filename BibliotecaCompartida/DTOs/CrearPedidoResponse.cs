namespace BibliotecaCompartida.DTOs;

public class CrearPedidoResponse
{
    public bool Exito { get; set; }

    public int IdPedido { get; set; }

    public string Mensaje { get; set; } = string.Empty;
}
