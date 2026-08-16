namespace BibliotecaCompartida.Config;

public static class MesaConfig
{
    public const int IdSucursalPorDefecto = 1;

    public static int IdSucursal
    {
        get
        {
            var env = Environment.GetEnvironmentVariable(
                "RESTAURANTE_ID_SUCURSAL");

            return int.TryParse(env, out var id)
                ? id
                : IdSucursalPorDefecto;
        }
    }
}
