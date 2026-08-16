using BibliotecaCompartida.Config;

namespace BibliotecaCompartida.Services;

public static class MesaSession
{
    public static int IdSucursal { get; set; } = MesaConfig.IdSucursal;

    public static int NumeroMesa { get; set; }

    public static int? IdCuentaActiva { get; set; }
}
