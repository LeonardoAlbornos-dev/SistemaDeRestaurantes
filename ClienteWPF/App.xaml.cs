using System.Windows;
using UICompartida;

namespace ClienteWPF;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        ManejadorExcepcionesApp.Configurar(this);
        base.OnStartup(e);
    }
}
