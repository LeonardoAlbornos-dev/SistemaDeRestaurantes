namespace BibliotecaCompartida.DTOs;

public class ProductoDTO
{
    public int IdProducto { get; set; }

    public int IdCategoria { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string Descripcion { get; set; } = string.Empty;

    public decimal Precio { get; set; }

    public bool Estado { get; set; }

    public string NombreCategoria { get; set; } = string.Empty;
}
