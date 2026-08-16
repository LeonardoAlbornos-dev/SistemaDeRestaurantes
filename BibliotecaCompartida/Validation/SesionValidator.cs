namespace BibliotecaCompartida.Validation;

public static class SesionValidator
{
    public static string? ValidarLogin(
        string? usuario,
        string? password)
    {
        if (string.IsNullOrWhiteSpace(usuario))
            return "Ingrese el usuario.";

        if (string.IsNullOrWhiteSpace(password))
            return "Ingrese la contraseña.";

        return null;
    }

    public static string? ValidarNumeroMesa(int numeroMesa)
    {
        if (numeroMesa < 1)
            return "Ingrese un número de mesa válido.";

        return null;
    }
}
