namespace BibliotecaCompartida.DTOs;

public class SucursalDTO
{
    public int IdSucursal { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string? Direccion { get; set; }

    public string? Telefono { get; set; }

    public bool Estado { get; set; }

    public int CantidadMesas { get; set; }

    public int CantidadCajeros { get; set; }

    public int CantidadCocineros { get; set; }
}
