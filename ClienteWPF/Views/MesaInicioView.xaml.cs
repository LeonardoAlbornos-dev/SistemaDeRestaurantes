using System.Windows;
using BibliotecaCompartida.Network;
using BibliotecaCompartida.Services;
using ClienteWPF.ViewModels;

namespace ClienteWPF.Views;

public partial class MesaInicioView : Window
{
    private readonly MesaInicioViewModel _viewModel;

    // Constructor para cuando se llega desde la selección de sucursal
    public MesaInicioView(
        SocketClient socket,
        int idSucursal,
        string nombreSucursal)
    {
        InitializeComponent();
        _viewModel = new MesaInicioViewModel(
            this, socket, idSucursal, nombreSucursal);
        DataContext = _viewModel;
    }

    // Constructor por defecto (mantiene compatibilidad)
    public MesaInicioView()
    {
        InitializeComponent();
        _viewModel = new MesaInicioViewModel(this);
        DataContext = _viewModel;
    }

    private async void Window_Loaded(
        object sender,
        RoutedEventArgs e)
    {
        await _viewModel.InicializarAsync();
    }
}

