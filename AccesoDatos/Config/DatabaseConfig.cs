namespace AccesoDatos.Config;

public static class DatabaseConfig
{
    public const string CadenaPorDefecto =
        "Data Source=JorgeLuis;Initial Catalog=RestauranteCadena;Integrated Security=True;Trust Server Certificate=True";

    public static string CadenaConexion =>
        Environment.GetEnvironmentVariable(
            "RESTAURANTE_CONNECTION_STRING")
        ?? CadenaPorDefecto;
}
