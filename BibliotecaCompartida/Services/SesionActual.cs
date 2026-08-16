namespace BibliotecaCompartida.Services;

public static class SesionActual
{
    public static int IdUsuario { get; set; }

    public static int IdSucursal { get; set; }

    public static string Nombre { get; set; } = string.Empty;

    public static string Rol { get; set; } = string.Empty;
}
