namespace AccesoDatos.Entidades;

public class ProductoEntity
{
    public int IdProducto { get; set; }

    public int IdCategoria { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string? Descripcion { get; set; }

    public decimal Precio { get; set; }

    public bool Estado { get; set; }
}
