using System.Windows;
using System.Windows.Controls;
using AdministradorWPF.ViewModels;

namespace AdministradorWPF.Views;

public partial class LoginView : Window
{
    private readonly LoginViewModel _viewModel;

    public LoginView()
    {
        InitializeComponent();
        _viewModel = new LoginViewModel(this);
        DataContext = _viewModel;
    }

    private void txtPassword_PasswordChanged(
        object sender, RoutedEventArgs e)
    {
        _viewModel.Password = txtPassword.Password;
    }
}
