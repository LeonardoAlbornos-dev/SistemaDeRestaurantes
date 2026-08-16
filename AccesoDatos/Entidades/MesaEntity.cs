namespace AccesoDatos.Entidades;

public class MesaEntity
{
    public int IdMesa { get; set; }

    public int IdSucursal { get; set; }

    public int NumeroMesa { get; set; }

    public string Estado { get; set; } = string.Empty;
}
