namespace BibliotecaCompartida.Config;

public static class ServerConfig
{
    public static string Host =>
        Environment.GetEnvironmentVariable("RESTAURANTE_SERVER_IP") ?? "127.0.0.1";

    public const int Puerto = 5000;
}
