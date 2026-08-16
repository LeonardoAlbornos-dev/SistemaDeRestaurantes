namespace BibliotecaCompartida.DTOs;

public class CuentaDetalleDTO
{
    public int IdCuenta { get; set; }

    public int NumeroMesa { get; set; }

    public List<ItemCuentaDTO> Items { get; set; }
        = new();

    public decimal SubTotal { get; set; }

    public decimal Propina { get; set; }

    public decimal Total { get; set; }
}
