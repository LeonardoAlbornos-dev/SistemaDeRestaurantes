namespace AccesoDatos.Entidades;

public class AuditoriaProductoEntity
{
    public int IdAuditoria { get; set; }

    public int IdProducto { get; set; }

    public int IdUsuario { get; set; }

    public string Accion { get; set; } = string.Empty;

    public string ValorAnterior { get; set; } = string.Empty;

    public string ValorNuevo { get; set; } = string.Empty;

    public DateTime Fecha { get; set; }
}
