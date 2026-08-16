using System.Windows;
using BibliotecaCompartida.Network;
using CajeroWPF.ViewModels;

namespace CajeroWPF.Views;

public partial class CajeroView : Window
{
    private readonly CajeroViewModel
        _viewModel;

    public CajeroView(SocketClient socket)
    {
        InitializeComponent();

        _viewModel =
            new CajeroViewModel(socket);

        DataContext =
            _viewModel;
    }

    private async void Window_Loaded(
        object sender,
        RoutedEventArgs e)
    {
        await _viewModel.InicializarAsync();
    }
}
