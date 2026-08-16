namespace BibliotecaCompartida.DTOs;

public class SolicitarCuentaMesaRequest
{
    public int IdSucursal { get; set; }

    public int NumeroMesa { get; set; }

    public decimal SubTotal { get; set; }
}
