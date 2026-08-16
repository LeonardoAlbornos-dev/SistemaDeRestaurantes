namespace BibliotecaCompartida.DTOs;

public class VentaResumenSemanalDTO
{
    public string Semana { get; set; } = string.Empty;

    public string NombreSucursal { get; set; } = string.Empty;

    public int IdSucursal { get; set; }

    public decimal TotalVentas { get; set; }

    public int CantidadVentas { get; set; }

    public decimal TotalPropinas { get; set; }
}
