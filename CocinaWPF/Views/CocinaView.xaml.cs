using System.Windows;
using BibliotecaCompartida.Network;
using CocinaWPF.ViewModels;

namespace CocinaWPF.Views;

public partial class CocinaView : Window
{
    private readonly CocinaViewModel _viewModel;

    public CocinaView(SocketClient socket)
    {
        InitializeComponent();

        _viewModel = new CocinaViewModel(socket);
        DataContext = _viewModel;
    }

    private async void Window_Loaded(
        object sender,
        RoutedEventArgs e)
    {
        await _viewModel.InicializarAsync();
    }
}
