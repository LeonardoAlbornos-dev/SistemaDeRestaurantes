namespace BibliotecaCompartida.DTOs;

public class DetallePedidoCocinaDTO
{
    public string Producto { get; set; } = string.Empty;

    public int Cantidad { get; set; }

    public string? Notas { get; set; }
}
