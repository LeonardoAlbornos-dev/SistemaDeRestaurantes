namespace CajeroWPF.Models;

public class SolicitudPedidoMesaModel
{
    public int IdSolicitud { get; set; }

    public int NumeroMesa { get; set; }

    public string Resumen { get; set; } = string.Empty;

    public DateTime Fecha { get; set; }

    public string Hora =>
        Fecha.ToString("HH:mm");
}
