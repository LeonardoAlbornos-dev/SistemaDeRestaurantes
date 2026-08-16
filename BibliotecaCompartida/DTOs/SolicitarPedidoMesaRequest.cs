namespace BibliotecaCompartida.DTOs;

public class SolicitarPedidoMesaRequest
{
    public int IdCuenta { get; set; }

    public int NumeroMesa { get; set; }

    public int IdSucursal { get; set; }

    public List<DetallePedidoDTO> Detalles { get; set; } = [];

    public string? Resumen { get; set; }
}
