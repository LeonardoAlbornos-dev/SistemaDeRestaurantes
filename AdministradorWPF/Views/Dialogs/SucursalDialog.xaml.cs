using System.Windows;
using BibliotecaCompartida.DTOs;

namespace AdministradorWPF.Views.Dialogs;

public partial class SucursalDialog : Window
{
    public CrearSucursalRequest Sucursal { get; }

    public SucursalDialog(
        SucursalDTO? existente = null)
    {
        InitializeComponent();

        Sucursal = new CrearSucursalRequest
        {
            IdSucursal = existente?.IdSucursal ?? 0,
            Nombre = existente?.Nombre ?? string.Empty,
            Direccion = existente?.Direccion,
            Telefono = existente?.Telefono
        };

        if (existente != null)
        {
            txtNombre.Text = existente.Nombre;
            txtDireccion.Text = existente.Direccion;
            txtTelefono.Text = existente.Telefono;
        }
    }

    private void Guardar_Click(
        object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtNombre.Text))
        {
            MessageBox.Show("El nombre es obligatorio.");
            return;
        }

        Sucursal.Nombre = txtNombre.Text.Trim();
        Sucursal.Direccion =
            string.IsNullOrWhiteSpace(txtDireccion.Text)
                ? null
                : txtDireccion.Text.Trim();
        Sucursal.Telefono =
            string.IsNullOrWhiteSpace(txtTelefono.Text)
                ? null
                : txtTelefono.Text.Trim();

        DialogResult = true;
    }
}
