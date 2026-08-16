using System.Windows;
using BibliotecaCompartida.DTOs;

namespace AdministradorWPF.Views.Dialogs;

public partial class CategoriaDialog : Window
{
    public CategoriaDTO Categoria { get; }

    public CategoriaDialog(
        CategoriaDTO? existente = null)
    {
        InitializeComponent();

        Categoria = existente ?? new CategoriaDTO
        {
            Estado = true
        };

        if (existente != null)
        {
            txtNombre.Text = existente.Nombre;
            chkActivo.IsChecked = existente.Estado;
        }
    }

    private void Guardar_Click(
        object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtNombre.Text))
        {
            MessageBox.Show("Ingrese el nombre.");
            return;
        }

        Categoria.Nombre = txtNombre.Text.Trim();
        Categoria.Estado = chkActivo.IsChecked == true;
        DialogResult = true;
    }
}
