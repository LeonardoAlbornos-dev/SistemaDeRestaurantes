namespace BibliotecaCompartida.DTOs;

public class VentaReporteDTO
{
    public int IdVenta { get; set; }

    public string NombreSucursal { get; set; } = string.Empty;

    public int NumeroMesa { get; set; }

    public decimal Total { get; set; }

    public decimal Propina { get; set; }

    public string MetodoPago { get; set; } = string.Empty;

    public DateTime Fecha { get; set; }
}
