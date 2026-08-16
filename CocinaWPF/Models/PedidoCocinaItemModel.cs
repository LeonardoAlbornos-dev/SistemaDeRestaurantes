using BibliotecaCompartida.DTOs;
using CommunityToolkit.Mvvm.ComponentModel;

namespace CocinaWPF.Models;

public partial class PedidoCocinaItemModel
    : ObservableObject
{
    public int IdPedido { get; }

    public int NumeroComanda { get; }

    public int NumeroMesa { get; }

    [ObservableProperty]
    private string estado = string.Empty;

    [ObservableProperty]
    private string titulo = string.Empty;

    [ObservableProperty]
    private string productosTexto = string.Empty;

    public PedidoCocinaItemModel(PedidoCocinaDTO pedido)
    {
        IdPedido = pedido.IdPedido;
        NumeroComanda = pedido.NumeroComanda;
        NumeroMesa = pedido.NumeroMesa;
        Estado = pedido.Estado;
        EstablecerProductos(pedido);
        ActualizarTextos();
    }

    public void ActualizarEstado(string nuevoEstado)
    {
        Estado = nuevoEstado;
        ActualizarTextos();
    }

    private void ActualizarTextos()
    {
        Titulo =
            $"Comanda #{NumeroComanda}  ·  Mesa {NumeroMesa}";

        ProductosTexto = string.Empty;
    }

    public void EstablecerProductos(PedidoCocinaDTO pedido)
    {
        ProductosTexto =
            string.Join(
                Environment.NewLine,
                pedido.Productos.Select(p =>
                    $"• {p.Producto} x{p.Cantidad}" +
                    (string.IsNullOrWhiteSpace(p.Notas)
                        ? ""
                        : $" ({p.Notas})")));
    }
}
