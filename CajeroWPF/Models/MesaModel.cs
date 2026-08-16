using CommunityToolkit.Mvvm.ComponentModel;

namespace CajeroWPF.Models;

public partial class MesaModel
    : ObservableObject
{
    [ObservableProperty]
    private int idMesa;

    [ObservableProperty]
    private int numeroMesa;

    [ObservableProperty]
    private string estado = string.Empty;

    [ObservableProperty]
    private int? idCuenta;
}
