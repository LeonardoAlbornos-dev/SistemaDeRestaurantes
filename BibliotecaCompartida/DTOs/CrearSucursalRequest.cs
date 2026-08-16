namespace BibliotecaCompartida.DTOs;

public class CrearSucursalRequest
{
    public int IdSucursal { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string? Direccion { get; set; }

    public string? Telefono { get; set; }
}
