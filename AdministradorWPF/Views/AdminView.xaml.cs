using System.Windows;
using BibliotecaCompartida.Network;
using AdministradorWPF.ViewModels;

namespace AdministradorWPF.Views;

public partial class AdminView : Window
{
    private readonly AdminViewModel _viewModel;

    public AdminView(SocketClient socket)
    {
        InitializeComponent();
        _viewModel = new AdminViewModel(socket);
        DataContext = _viewModel;
    }

    private async void Window_Loaded(
        object sender, RoutedEventArgs e)
    {
        await _viewModel.CargarTodo();
    }
}
