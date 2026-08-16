namespace BibliotecaCompartida.DTOs;

public class AbrirCuentaResponse
{
    public bool Exito { get; set; }

    public int IdCuenta { get; set; }

    public string Mensaje { get; set; } = string.Empty;
}
