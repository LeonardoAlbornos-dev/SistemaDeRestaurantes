namespace BibliotecaCompartida.DTOs;

public class ItemCuentaDTO
{
    public string Producto { get; set; } = string.Empty;

    public int Cantidad { get; set; }

    public decimal PrecioUnitario { get; set; }

    public decimal Total { get; set; }
}
