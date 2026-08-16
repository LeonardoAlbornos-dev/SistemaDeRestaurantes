namespace BibliotecaCompartida.Models;

public class Usuario
{
    public int IdUsuario { get; set; }

    public int IdSucursal { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string NombreUsuario { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public string Rol { get; set; } = string.Empty;

    public bool Estado { get; set; }
}
