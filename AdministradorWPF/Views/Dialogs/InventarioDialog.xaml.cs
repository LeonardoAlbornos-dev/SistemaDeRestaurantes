using System.Windows;
using BibliotecaCompartida.DTOs;

namespace AdministradorWPF.Views.Dialogs;

public partial class InventarioDialog : Window
{
    public InventarioDTO Inventario { get; }

    public InventarioDialog(
        List<ProductoDTO> productos,
        InventarioDTO? existente = null)
    {
        InitializeComponent();

        cboProducto.ItemsSource = productos;
        Inventario = existente ?? new InventarioDTO();

        if (existente != null)
        {
            cboProducto.SelectedValue =
                existente.IdProducto;
            cboProducto.IsEnabled = false;
            txtStock.Text =
                existente.StockActual.ToString();
            txtMinimo.Text =
                existente.StockMinimo.ToString();
        }
        else if (productos.Count > 0)
        {
            cboProducto.SelectedIndex = 0;
        }
    }

    private void Guardar_Click(
        object sender, RoutedEventArgs e)
    {
        if (cboProducto.SelectedValue == null ||
            !decimal.TryParse(txtStock.Text, out var stock) ||
            !decimal.TryParse(txtMinimo.Text, out var minimo))
        {
            MessageBox.Show("Complete los campos correctamente.");
            return;
        }

        Inventario.IdProducto =
            (int)cboProducto.SelectedValue;
        Inventario.StockActual = stock;
        Inventario.StockMinimo = minimo;

        DialogResult = true;
    }
}
