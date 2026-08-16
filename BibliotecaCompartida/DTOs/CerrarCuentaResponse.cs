namespace BibliotecaCompartida.DTOs;

public class CerrarCuentaResponse
{
    public bool Exito { get; set; }

    public int IdVenta { get; set; }

    public decimal Total { get; set; }

    public string Mensaje { get; set; } = string.Empty;
}
