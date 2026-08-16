namespace AccesoDatos.Entidades;

public class VentaEntity
{
    public int IdVenta { get; set; }

    public int IdCuenta { get; set; }

    public decimal Total { get; set; }

    public decimal Propina { get; set; }

    public string MetodoPago { get; set; } = string.Empty;

    public string? NitCliente { get; set; }

    public string? NombreCliente { get; set; }

    public DateTime Fecha { get; set; }

    public CuentaEntity? Cuenta { get; set; }
}
