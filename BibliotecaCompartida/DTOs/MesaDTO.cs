namespace BibliotecaCompartida.DTOs;

public class MesaDTO
{
    public int IdMesa { get; set; }

    public int NumeroMesa { get; set; }

    public string Estado { get; set; } = string.Empty;

    public int? IdCuenta { get; set; }
}
