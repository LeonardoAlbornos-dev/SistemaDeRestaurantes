using System.Windows;
using BibliotecaCompartida.Services;
using CocinaWPF.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace CocinaWPF.ViewModels;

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

            if (login!.Rol != "Cocinero")
            {
                MensajeError = "Este módulo es solo para cocineros.";
                return;
            }

            SesionActual.IdUsuario = login.IdUsuario;
            SesionActual.IdSucursal = login.IdSucursal;
            SesionActual.Nombre = login.Nombre;
            SesionActual.Rol = login.Rol;

            var cocinaView = new CocinaView(socket!);
            cocinaView.Show();
            _loginWindow.Close();
        }
        finally
        {
            IsBusy = false;
        }
    }
}
