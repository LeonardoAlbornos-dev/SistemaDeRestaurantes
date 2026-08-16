using System.Windows;
using BibliotecaCompartida.DTOs;

namespace AdministradorWPF.Views.Dialogs;

public partial class MesaAdminDialog : Window
{
    public CrearMesaRequest Mesa { get; }

    public MesaAdminDialog(
        List<SucursalDTO> sucursales,
        int? idSucursalPreseleccionada = null)
    {
        InitializeComponent();

        Mesa = new CrearMesaRequest();

        cboSucursal.ItemsSource = sucursales;

        if (idSucursalPreseleccionada.HasValue)
        {
            cboSucursal.SelectedValue =
                idSucursalPreseleccionada.Value;
            cboSucursal.IsEnabled = false;
        }
        else if (sucursales.Count > 0)
        {
            cboSucursal.SelectedIndex = 0;
        }
    }

    private void Guardar_Click(
        object sender, RoutedEventArgs e)
    {
        if (cboSucursal.SelectedItem is not SucursalDTO suc)
        {
            MessageBox.Show("Seleccione una sucursal.");
            return;
        }

        if (!int.TryParse(
                txtNumeroMesa.Text, out var numero) ||
            numero < 1)
        {
            MessageBox.Show(
                "Ingrese un número de mesa válido (mayor a 0).");
            return;
        }

        Mesa.IdSucursal = suc.IdSucursal;
        Mesa.NumeroMesa = numero;

        DialogResult = true;
    }
}
