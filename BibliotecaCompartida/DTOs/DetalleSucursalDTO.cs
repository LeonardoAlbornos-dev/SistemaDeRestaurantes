namespace BibliotecaCompartida.DTOs;

public class DetalleSucursalDTO
{
    public int IdSucursal { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string? Direccion { get; set; }

    public string? Telefono { get; set; }

    public List<MesaDTO> Mesas { get; set; } = new();

    public List<UsuarioDTO> Cajeros { get; set; } = new();

    public List<UsuarioDTO> Cocineros { get; set; } = new();
}
