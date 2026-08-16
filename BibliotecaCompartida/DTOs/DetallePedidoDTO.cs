namespace BibliotecaCompartida.DTOs;

public class DetallePedidoDTO
{
    public int IdProducto { get; set; }

    public int Cantidad { get; set; }

    public string Notas { get; set; } = string.Empty;
}
