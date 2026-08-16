using System.Security.Cryptography;
using System.Text;

namespace BibliotecaCompartida.Utils;

public static class HashHelper
{
    public static string GenerarHash(
        string texto)
    {
        using var sha =
            SHA256.Create();

        var bytes =
            sha.ComputeHash(
                Encoding.UTF8.GetBytes(texto));

        return Convert.ToHexString(bytes);
    }
}
