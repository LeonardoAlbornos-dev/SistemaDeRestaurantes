namespace AccesoDatos.Entidades;

public class DetallePedidoEntity
{
    public int IdDetallePedido { get; set; }

    public int IdPedido { get; set; }

    public int IdProducto { get; set; }

    public int Cantidad { get; set; }

    public decimal PrecioUnitario { get; set; }

    public string? Notas { get; set; }

    public ProductoEntity? Producto { get; set; }

    public PedidoEntity? Pedido { get; set; }
}
