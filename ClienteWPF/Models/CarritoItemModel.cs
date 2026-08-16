using CommunityToolkit.Mvvm.ComponentModel;

namespace ClienteWPF.Models;

public partial class CarritoItemModel
    : ObservableObject
{
    public int IdProducto { get; set; }

    [ObservableProperty]
    private string nombre = string.Empty;

    [ObservableProperty]
    private int cantidad;

    [ObservableProperty]
    private decimal precio;

    [ObservableProperty]
    private string notas = string.Empty;

    public decimal Subtotal => Cantidad * Precio;
}
