namespace AccesoDatos.Entidades;

public class SucursalEntity
{
    public int IdSucursal { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string? Direccion { get; set; }

    public string? Telefono { get; set; }

    public bool Estado { get; set; }

    public ICollection<UsuarioEntity> Usuarios { get; set; }
        = new List<UsuarioEntity>();
}
