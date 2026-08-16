using System.Windows;
using ClienteWPF.Views;

namespace ClienteWPF;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        // Lanzar la selección de sucursal y cerrar esta ventana invisible
        var seleccion = new SucursalSelectionView();
        seleccion.Show();
        Close();
    }
}