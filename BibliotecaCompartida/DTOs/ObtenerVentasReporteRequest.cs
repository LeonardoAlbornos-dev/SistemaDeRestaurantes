namespace BibliotecaCompartida.DTOs;

public class ObtenerVentasReporteRequest
{
    public int? IdSucursal { get; set; }

    public DateTime FechaDesde { get; set; }

    public DateTime FechaHasta { get; set; }
}
