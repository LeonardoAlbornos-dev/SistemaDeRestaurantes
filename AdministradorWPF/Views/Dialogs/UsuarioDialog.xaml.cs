using System.Windows;
using System.Windows.Controls;
using BibliotecaCompartida.Services;
using BibliotecaCompartida.DTOs;

namespace AdministradorWPF.Views.Dialogs;

public partial class UsuarioDialog : Window
{
    public UsuarioDTO Usuario { get; }

    private readonly bool _esEdicion;

    public UsuarioDialog(
        List<SucursalDTO> sucursales,
        UsuarioDTO? existente = null)
    {
        InitializeComponent();

        _esEdicion = existente != null;

        cboSucursal.ItemsSource = sucursales;

        Usuario = existente ?? new UsuarioDTO
        {
            IdSucursal = SesionActual.IdSucursal,
            Estado = true,
            Rol = "Cajero"
        };

        if (existente != null)
        {
            txtNombre.Text = existente.Nombre;
            txtUsuario.Text = existente.Usuario;
            chkActivo.IsChecked = existente.Estado;
            SeleccionarRol(existente.Rol);
            cboSucursal.SelectedValue =
                existente.IdSucursal;
        }
        else
        {
            cboRol.SelectedIndex = 1;
            cboSucursal.SelectedValue =
                SesionActual.IdSucursal;
        }
    }

    private void SeleccionarRol(string rol)
    {
        foreach (ComboBoxItem item in cboRol.Items)
        {
            if (item.Content?.ToString() == rol)
            {
                cboRol.SelectedItem = item;
                break;
            }
        }
    }

    private void Guardar_Click(
        object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
            string.IsNullOrWhiteSpace(txtUsuario.Text) ||
            cboSucursal.SelectedItem is not SucursalDTO sucursal)
        {
            MessageBox.Show("Complete los campos correctamente.");
            return;
        }

        if (!_esEdicion &&
            string.IsNullOrEmpty(txtPassword.Password))
        {
            MessageBox.Show("Ingrese una contraseña.");
            return;
        }

        Usuario.Nombre = txtNombre.Text.Trim();
        Usuario.Usuario = txtUsuario.Text.Trim();
        Usuario.IdSucursal = sucursal.IdSucursal;
        Usuario.Estado = chkActivo.IsChecked == true;
        Usuario.Rol =
            ((ComboBoxItem)cboRol.SelectedItem!)
            .Content?.ToString() ?? "Cajero";

        if (!string.IsNullOrEmpty(txtPassword.Password))
            Usuario.Password = txtPassword.Password;

        DialogResult = true;
    }
}

