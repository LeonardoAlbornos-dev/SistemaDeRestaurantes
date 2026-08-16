namespace BibliotecaCompartida.DTOs;

public class ObtenerCuentaPorMesaResponse
{
    public bool Exito { get; set; }

    public string Mensaje { get; set; } = string.Empty;

    public CuentaDetalleDTO? Cuenta { get; set; }
}
