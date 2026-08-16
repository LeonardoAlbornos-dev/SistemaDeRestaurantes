using System.Windows;
using BibliotecaCompartida.DTOs;

namespace AdministradorWPF.Views.Dialogs;

public partial class ProductoDialog : Window
{
    public ProductoDTO Producto { get; }

    public ProductoDialog(
        List<CategoriaDTO> categorias,
        ProductoDTO? existente = null)
    {
        InitializeComponent();

        cboCategoria.ItemsSource = categorias;

        Producto = existente ?? new ProductoDTO
        {
            Estado = true
        };

        if (existente != null)
        {
            cboCategoria.SelectedValue =
                existente.IdCategoria;
            txtNombre.Text = existente.Nombre;
            txtDescripcion.Text = existente.Descripcion;
            txtPrecio.Text = existente.Precio.ToString();
            chkActivo.IsChecked = existente.Estado;
        }
        else if (categorias.Count > 0)
        {
            cboCategoria.SelectedIndex = 0;
        }
    }

    private void Guardar_Click(
        object sender, RoutedEventArgs e)
    {
        if (cboCategoria.SelectedValue == null ||
            string.IsNullOrWhiteSpace(txtNombre.Text) ||
            !decimal.TryParse(txtPrecio.Text, out var precio))
        {
            MessageBox.Show("Complete los campos correctamente.");
            return;
        }

        Producto.IdCategoria =
            (int)cboCategoria.SelectedValue;
        Producto.Nombre = txtNombre.Text.Trim();
        Producto.Descripcion = txtDescripcion.Text.Trim();
        Producto.Precio = precio;
        Producto.Estado = chkActivo.IsChecked == true;

        DialogResult = true;
    }
}
