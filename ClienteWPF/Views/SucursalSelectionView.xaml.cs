using System.Windows;
using ClienteWPF.ViewModels;

namespace ClienteWPF.Views;

public partial class SucursalSelectionView : Window
{
    private readonly SucursalSelectionViewModel _viewModel;

    public SucursalSelectionView()
    {
        InitializeComponent();
        _viewModel = new SucursalSelectionViewModel(this);
        DataContext = _viewModel;
    }

    private async void Window_Loaded(
        object sender, RoutedEventArgs e)
    {
        await _viewModel.InicializarAsync();
    }
}
