using CommunityToolkit.Mvvm.ComponentModel;

namespace ClienteWPF.Models;

public partial class MesaModel : ObservableObject
{
    [ObservableProperty]
    private int idMesa;

    [ObservableProperty]
    private int numeroMesa;

    [ObservableProperty]
    private string estado = string.Empty;

    [ObservableProperty]
    private int? idCuenta;

    public bool TieneCuentaAbierta => IdCuenta.HasValue;
}
