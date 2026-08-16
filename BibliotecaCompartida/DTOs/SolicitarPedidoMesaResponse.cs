namespace BibliotecaCompartida.DTOs;

public class SolicitarPedidoMesaResponse
{
    public bool Exito { get; set; }

    public int IdSolicitud { get; set; }

    public string Mensaje { get; set; } = string.Empty;
}
