namespace BibliotecaCompartida.DTOs;

public class UsuarioDTO
{
    public int IdUsuario { get; set; }

    public int IdSucursal { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string Usuario { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;

    public string Rol { get; set; } = string.Empty;

    public bool Estado { get; set; }

    public string NombreSucursal { get; set; } = string.Empty;
}
