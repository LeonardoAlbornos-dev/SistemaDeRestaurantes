namespace AccesoDatos.Entidades;

public class UsuarioEntity
{
    public int IdUsuario { get; set; }

    public int IdSucursal { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string Usuario { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public string Rol { get; set; } = string.Empty;

    public bool Estado { get; set; }

    public SucursalEntity? Sucursal { get; set; }
}
