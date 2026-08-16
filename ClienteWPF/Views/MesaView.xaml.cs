using System.Windows;
using BibliotecaCompartida.Network;
using ClienteWPF.ViewModels;

namespace ClienteWPF.Views;

public partial class MesaView : Window
{
    private readonly MesaViewModel _viewModel;

    public MesaView(SocketClient socket)
    {
        InitializeComponent();

        _viewModel = new MesaViewModel(socket);
        DataContext = _viewModel;
    }

    private async void Window_Loaded(
        object sender,
        RoutedEventArgs e)
    {
        await _viewModel.InicializarAsync();
    }
}
