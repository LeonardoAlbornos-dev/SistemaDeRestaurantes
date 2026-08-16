namespace AccesoDatos.Entidades;

public class HistorialPedidoEntity
{
    public int IdHistorialPedido { get; set; }

    public int IdPedido { get; set; }

    public string EstadoAnterior { get; set; } = string.Empty;

    public string EstadoNuevo { get; set; } = string.Empty;

    public DateTime Fecha { get; set; }
}
