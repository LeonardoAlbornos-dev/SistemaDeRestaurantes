namespace AccesoDatos.Entidades;

public class CuentaEntity
{
    public int IdCuenta { get; set; }

    public int IdMesa { get; set; }

    public DateTime FechaApertura { get; set; }

    public DateTime? FechaCierre { get; set; }

    public string Estado { get; set; } = string.Empty;

    public MesaEntity? Mesa { get; set; }
}
