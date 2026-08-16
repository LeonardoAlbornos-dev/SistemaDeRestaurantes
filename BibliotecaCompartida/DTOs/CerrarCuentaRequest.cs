namespace BibliotecaCompartida.DTOs;

public class CerrarCuentaRequest
{
    public int IdCuenta { get; set; }

    public decimal Propina { get; set; }

    public string MetodoPago { get; set; } = string.Empty;

    public string? NitCliente { get; set; }

    public string? NombreCliente { get; set; }
}
