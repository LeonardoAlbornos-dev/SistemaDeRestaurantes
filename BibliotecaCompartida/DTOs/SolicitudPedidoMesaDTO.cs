namespace BibliotecaCompartida.DTOs;

public class SolicitudPedidoMesaDTO
{
    public int IdSolicitud { get; set; }

    public int IdCuenta { get; set; }

    public int NumeroMesa { get; set; }

    public int IdSucursal { get; set; }

    public List<DetallePedidoDTO> Detalles { get; set; } = [];

    public DateTime Fecha { get; set; }

    public string Resumen { get; set; } = string.Empty;
}
