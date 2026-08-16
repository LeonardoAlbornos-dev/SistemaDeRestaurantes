namespace BibliotecaCompartida.DTOs;

public class InventarioDTO
{
    public int IdInventario { get; set; }

    public int IdSucursal { get; set; }

    public int IdProducto { get; set; }

    public decimal StockActual { get; set; }

    public decimal StockMinimo { get; set; }

    public string NombreProducto { get; set; } = string.Empty;

    public string NombreSucursal { get; set; } = string.Empty;

    public bool StockBajo =>
        StockActual <= StockMinimo;
}
