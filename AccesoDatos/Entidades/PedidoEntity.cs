namespace AccesoDatos.Entidades;

public class PedidoEntity
{
    public int IdPedido { get; set; }

    public int IdCuenta { get; set; }

    public int IdUsuario { get; set; }

    public int NumeroComanda { get; set; }

    public string Estado { get; set; } = string.Empty;

    public DateTime Fecha { get; set; }

    public CuentaEntity? Cuenta { get; set; }

    public ICollection<DetallePedidoEntity> Detalles { get; set; }
        = new List<DetallePedidoEntity>();
}
