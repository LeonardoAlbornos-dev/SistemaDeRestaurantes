namespace BibliotecaCompartida.DTOs;

public class LoginResponse
{
    public bool Exito { get; set; }

    public int IdUsuario { get; set; }

    public int IdSucursal { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string Rol { get; set; } = string.Empty;

    public string Mensaje { get; set; } = string.Empty;
}
