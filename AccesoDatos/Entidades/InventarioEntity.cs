namespace AccesoDatos.Entidades;

public class InventarioEntity
{
    public int IdInventario { get; set; }

    public int IdSucursal { get; set; }

    public int IdProducto { get; set; }

    public decimal StockActual { get; set; }

    public decimal StockMinimo { get; set; }

    public ProductoEntity? Producto { get; set; }

    public SucursalEntity? Sucursal { get; set; }
}
