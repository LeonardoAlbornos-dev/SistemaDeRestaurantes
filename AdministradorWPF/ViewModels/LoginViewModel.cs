using System.Windows;
using BibliotecaCompartida.Services;
using AdministradorWPF.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AdministradorWPF.ViewModels;

public partial class LoginViewModel : ObservableObject
{
    [ObservableProperty]
    private string usuario = string.Empty;

    [ObservableProperty]
    private string password = string.Empty;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(LoginCommand))]
    private bool isBusy;

    [ObservableProperty]
    private string mensajeError = string.Empty;

    private readonly Window _loginWindow;

    public LoginViewModel(Window loginWindow)
    {
        _loginWindow = loginWindow;
    }

    private bool PuedeIniciarSesion() => !IsBusy;

    [RelayCommand(CanExecute = nameof(PuedeIniciarSesion))]
    private async Task Login()
    {
        MensajeError = string.Empty;
        IsBusy = true;

        try
        {
            var (socket, login, error) = await AuthHelper
                .IntentarLoginAsync(Usuario, Password);

            if (error != null)
            {
                MensajeError = error;
                return;
            }

            if (login!.Rol != "Administrador")
            {
                MensajeError = "Este módulo es solo para administradores.";
                return;
            }

            SesionActual.IdUsuario = login.IdUsuario;
            SesionActual.IdSucursal = login.IdSucursal;
            SesionActual.Nombre = login.Nombre;
            SesionActual.Rol = login.Rol;

            var adminView = new AdminView(socket!);
            adminView.Show();
            _loginWindow.Close();
        }
        finally
        {
            IsBusy = false;
        }
    }
}
