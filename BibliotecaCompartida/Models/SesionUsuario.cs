namespace BibliotecaCompartida.Models;

public class SesionUsuario
{
    public int IdUsuario { get; set; }

    public int IdSucursal { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string Rol { get; set; } = string.Empty;
}
