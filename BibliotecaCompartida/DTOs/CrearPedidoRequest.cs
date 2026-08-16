namespace BibliotecaCompartida.DTOs;

public class CrearPedidoRequest
{
    public int IdCuenta { get; set; }

    public int IdUsuario { get; set; }

    public List<DetallePedidoDTO>
        Detalles { get; set; }
        = new();
}
