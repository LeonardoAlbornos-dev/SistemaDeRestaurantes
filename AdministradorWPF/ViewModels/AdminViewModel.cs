using System.Collections.ObjectModel;
using System.Text.Json;
using System.Windows;
using BibliotecaCompartida.DTOs;
using BibliotecaCompartida.Network;
using BibliotecaCompartida.Services;
using AdministradorWPF.Views.Dialogs;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using UICompartida.ViewModels;

namespace AdministradorWPF.ViewModels;

public partial class AdminViewModel
    : StatusViewModel
{
    private readonly SocketClient _socket;

    [ObservableProperty]
    private string nombreUsuario = string.Empty;

    // ── Sucursales ──────────────────────────────────
    public ObservableCollection<SucursalDTO>
        Sucursales { get; } = new();

    [ObservableProperty]
    private SucursalDTO? sucursalSeleccionada;

    [ObservableProperty]
    private DetalleSucursalDTO? detalleSucursal;

    // Mesas de la sucursal en detalle
    public ObservableCollection<MesaDTO>
        MesasSucursal { get; } = new();

    // ── Productos ───────────────────────────────────
    public ObservableCollection<ProductoDTO>
        Productos { get; } = new();

    public ObservableCollection<CategoriaDTO>
        Categorias { get; } = new();

    [ObservableProperty]
    private ProductoDTO? productoSeleccionado;

    [ObservableProperty]
    private CategoriaDTO? categoriaSeleccionada;

    // ── Usuarios ────────────────────────────────────
    public ObservableCollection<UsuarioDTO>
        Usuarios { get; } = new();

    [ObservableProperty]
    private UsuarioDTO? usuarioSeleccionado;

    // ── Inventario ──────────────────────────────────
    public ObservableCollection<InventarioDTO>
        Inventario { get; } = new();

    [ObservableProperty]
    private InventarioDTO? inventarioSeleccionado;

    [ObservableProperty]
    private string tituloInventario = "Inventario";

    [ObservableProperty]
    private SucursalDTO? sucursalFiltroInventario;

    partial void OnSucursalFiltroInventarioChanged(SucursalDTO? value)
    {
        if (value != null)
        {
            TituloInventario = $"Inventario — {value.Nombre}";
            _ = CargarInventario();
        }
    }

    // ── Panel de Ventas ─────────────────────────────
    public ObservableCollection<VentaResumenSemanalDTO>
        ResumenSemanal { get; } = new();

    public ObservableCollection<VentaReporteDTO>
        VentasDetalle { get; } = new();

    [ObservableProperty]
    private DateTime fechaDesde =
        DateTime.Today.AddDays(-30);

    [ObservableProperty]
    private DateTime fechaHasta = DateTime.Today;

    [ObservableProperty]
    private SucursalDTO? sucursalFiltroVentas;

    [ObservableProperty]
    private decimal totalVentasPeriodo;

    [ObservableProperty]
    private int cantidadVentasPeriodo;

    public AdminViewModel(SocketClient socket)
    {
        _socket = socket;
        NombreUsuario = SesionActual.Nombre;
        TituloInventario =
            $"Inventario — Sucursal {SesionActual.IdSucursal}";
    }

    public async Task CargarTodo()
    {
        await CargarSucursales();
        await CargarCategorias();
        await CargarProductos();
        await CargarUsuarios();
        await CargarInventario();
    }

    // ═══════════════════════════════════════
    //  SUCURSALES
    // ═══════════════════════════════════════

    [RelayCommand]
    private async Task CargarSucursales()
    {
        var lista =
            await SocketHelper
                .EnviarYObtener<List<SucursalDTO>>(
                    _socket,
                    TiposMensaje.OBTENER_SUCURSALES,
                    null,
                    TiposMensaje.OBTENER_SUCURSALES);

        Sucursales.Clear();

        foreach (var s in lista ?? [])
            Sucursales.Add(s);
    }

    partial void OnSucursalSeleccionadaChanged(
        SucursalDTO? value)
    {
        if (value != null)
            _ = CargarDetalleSucursalAsync(
                value.IdSucursal);
        else
        {
            DetalleSucursal = null;
            MesasSucursal.Clear();
        }
    }

    private async Task CargarDetalleSucursalAsync(
        int idSucursal)
    {
        var detalle =
            await SocketHelper
                .EnviarYObtener<DetalleSucursalDTO>(
                    _socket,
                    TiposMensaje.OBTENER_DETALLE_SUCURSAL,
                    new IdSucursalRequest
                    {
                        IdSucursal = idSucursal
                    },
                    TiposMensaje.OBTENER_DETALLE_SUCURSAL);

        DetalleSucursal = detalle;

        MesasSucursal.Clear();
        foreach (var m in detalle?.Mesas ?? [])
            MesasSucursal.Add(m);
    }

    [RelayCommand]
    private async Task NuevaSucursal()
    {
        var dialog = new SucursalDialog();

        if (dialog.ShowDialog() != true)
            return;

        var resp = await SocketHelper.EnviarYObtener<
            dynamic>(
            _socket,
            TiposMensaje.CREAR_SUCURSAL,
            dialog.Sucursal,
            TiposMensaje.CREAR_SUCURSAL);

        MostrarExito("Sucursal creada correctamente.");
        await CargarSucursales();
    }

    [RelayCommand]
    private async Task EditarSucursal()
    {
        if (SucursalSeleccionada == null)
            return;

        var dialog = new SucursalDialog(
            SucursalSeleccionada);

        if (dialog.ShowDialog() != true)
            return;

        await SocketHelper.EnviarComando(
            _socket,
            TiposMensaje.EDITAR_SUCURSAL,
            dialog.Sucursal);

        MostrarExito("Sucursal actualizada.");
        await CargarSucursales();
    }

    // ── Mesas de sucursal ────────────────────────────

    [RelayCommand]
    private async Task AgregarMesa()
    {
        var idSucursal =
            SucursalSeleccionada?.IdSucursal;

        var dialog = new MesaAdminDialog(
            Sucursales.ToList(),
            idSucursal);

        if (dialog.ShowDialog() != true)
            return;

        var resp = await SocketHelper
            .EnviarYObtener<JsonElement>(
                _socket,
                TiposMensaje.CREAR_MESA,
                dialog.Mesa,
                TiposMensaje.CREAR_MESA);

        if (resp.ValueKind == JsonValueKind.Object &&
            resp.TryGetProperty("Exito", out var exito) &&
            !exito.GetBoolean())
        {
            var msg = resp.TryGetProperty(
                "Mensaje", out var m)
                ? m.GetString()
                : "Error al crear la mesa.";
            MostrarError(msg ?? "Error.");
            return;
        }

        MostrarExito(
            $"Mesa {dialog.Mesa.NumeroMesa} creada.");

        if (SucursalSeleccionada != null)
            await CargarDetalleSucursalAsync(
                SucursalSeleccionada.IdSucursal);

        await CargarSucursales();
    }

    [RelayCommand]
    private async Task EliminarMesa(MesaDTO? mesa)
    {
        mesa ??= MesasSucursal
            .FirstOrDefault();

        if (mesa == null)
        {
            MostrarAdvertencia("Seleccione una mesa.");
            return;
        }

        if (MessageBox.Show(
                $"¿Eliminar mesa {mesa.NumeroMesa}?",
                "Confirmar",
                MessageBoxButton.YesNo) !=
            MessageBoxResult.Yes)
            return;

        var resp = await SocketHelper
            .EnviarYObtener<JsonElement>(
                _socket,
                TiposMensaje.ELIMINAR_MESA,
                new EliminarMesaRequest
                {
                    IdMesa = mesa.IdMesa
                },
                TiposMensaje.ELIMINAR_MESA);

        if (resp.ValueKind == JsonValueKind.Object &&
            resp.TryGetProperty("Exito", out var exito) &&
            !exito.GetBoolean())
        {
            var msg = resp.TryGetProperty(
                "Mensaje", out var m)
                ? m.GetString()
                : "Error.";
            MostrarError(msg ?? "Error.");
            return;
        }

        MostrarExito("Mesa eliminada.");

        if (SucursalSeleccionada != null)
            await CargarDetalleSucursalAsync(
                SucursalSeleccionada.IdSucursal);

        await CargarSucursales();
    }

    // ═══════════════════════════════════════
    //  PRODUCTOS
    // ═══════════════════════════════════════

    [RelayCommand]
    private async Task CargarProductos()
    {
        var lista =
            await SocketHelper
                .EnviarYObtener<List<ProductoDTO>>(
                    _socket,
                    TiposMensaje.OBTENER_PRODUCTOS_ADMIN,
                    null,
                    TiposMensaje.OBTENER_PRODUCTOS_ADMIN);

        Productos.Clear();

        foreach (var p in lista ?? [])
            Productos.Add(p);
    }

    [RelayCommand]
    private async Task NuevoProducto()
    {
        var dialog =
            new ProductoDialog(Categorias.ToList());

        if (dialog.ShowDialog() != true)
            return;

        await SocketHelper.EnviarComando(
            _socket,
            TiposMensaje.CREAR_PRODUCTO,
            dialog.Producto);

        await CargarProductos();
    }

    [RelayCommand]
    private async Task EditarProducto()
    {
        if (ProductoSeleccionado == null)
            return;

        var dialog = new ProductoDialog(
            Categorias.ToList(),
            ProductoSeleccionado);

        if (dialog.ShowDialog() != true)
            return;

        await SocketHelper.EnviarComando(
            _socket,
            TiposMensaje.EDITAR_PRODUCTO,
            dialog.Producto);

        await CargarProductos();
    }

    [RelayCommand]
    private async Task EliminarProducto()
    {
        if (ProductoSeleccionado == null)
            return;

        if (MessageBox.Show(
                "¿Eliminar producto?",
                "Confirmar",
                MessageBoxButton.YesNo) !=
            MessageBoxResult.Yes)
            return;

        await SocketHelper.EnviarComando(
            _socket,
            TiposMensaje.ELIMINAR_PRODUCTO,
            new IdProductoRequest
            {
                IdProducto =
                    ProductoSeleccionado.IdProducto
            });

        await CargarProductos();
    }

    // ═══════════════════════════════════════
    //  CATEGORÍAS
    // ═══════════════════════════════════════

    [RelayCommand]
    private async Task CargarCategorias()
    {
        var lista =
            await SocketHelper
                .EnviarYObtener<List<CategoriaDTO>>(
                    _socket,
                    TiposMensaje.OBTENER_CATEGORIAS,
                    null,
                    TiposMensaje.OBTENER_CATEGORIAS);

        Categorias.Clear();

        foreach (var c in lista ?? [])
            Categorias.Add(c);
    }

    [RelayCommand]
    private async Task NuevaCategoria()
    {
        var dialog = new CategoriaDialog();

        if (dialog.ShowDialog() != true)
            return;

        await SocketHelper.EnviarComando(
            _socket,
            TiposMensaje.CREAR_CATEGORIA,
            dialog.Categoria);

        await CargarCategorias();
        await CargarProductos();
    }

    [RelayCommand]
    private async Task EditarCategoria()
    {
        if (CategoriaSeleccionada == null)
            return;

        var dialog = new CategoriaDialog(
            CategoriaSeleccionada);

        if (dialog.ShowDialog() != true)
            return;

        await SocketHelper.EnviarComando(
            _socket,
            TiposMensaje.EDITAR_CATEGORIA,
            dialog.Categoria);

        await CargarCategorias();
        await CargarProductos();
    }

    [RelayCommand]
    private async Task EliminarCategoria()
    {
        if (CategoriaSeleccionada == null)
            return;

        await SocketHelper.EnviarComando(
            _socket,
            TiposMensaje.ELIMINAR_CATEGORIA,
            new IdCategoriaRequest
            {
                IdCategoria =
                    CategoriaSeleccionada.IdCategoria
            });

        await CargarCategorias();
    }

    // ═══════════════════════════════════════
    //  USUARIOS
    // ═══════════════════════════════════════

    [RelayCommand]
    private async Task CargarUsuarios()
    {
        var lista =
            await SocketHelper
                .EnviarYObtener<List<UsuarioDTO>>(
                    _socket,
                    TiposMensaje.OBTENER_USUARIOS,
                    null,
                    TiposMensaje.OBTENER_USUARIOS);

        Usuarios.Clear();

        foreach (var u in lista ?? [])
            Usuarios.Add(u);
    }

    [RelayCommand]
    private async Task NuevoUsuario()
    {
        var dialog = new UsuarioDialog(
            Sucursales.ToList());

        if (dialog.ShowDialog() != true)
            return;

        await SocketHelper.EnviarComando(
            _socket,
            TiposMensaje.CREAR_USUARIO,
            dialog.Usuario);

        await CargarUsuarios();
    }

    [RelayCommand]
    private async Task EditarUsuario()
    {
        if (UsuarioSeleccionado == null)
            return;

        var dialog = new UsuarioDialog(
            Sucursales.ToList(),
            UsuarioSeleccionado);

        if (dialog.ShowDialog() != true)
            return;

        await SocketHelper.EnviarComando(
            _socket,
            TiposMensaje.EDITAR_USUARIO,
            dialog.Usuario);

        await CargarUsuarios();
    }

    [RelayCommand]
    private async Task EliminarUsuario()
    {
        if (UsuarioSeleccionado == null)
            return;

        await SocketHelper.EnviarComando(
            _socket,
            TiposMensaje.ELIMINAR_USUARIO,
            new IdUsuarioRequest
            {
                IdUsuario =
                    UsuarioSeleccionado.IdUsuario
            });

        await CargarUsuarios();
    }

    // ═══════════════════════════════════════
    //  INVENTARIO
    // ═══════════════════════════════════════

    [RelayCommand]
    private async Task CargarInventario()
    {
        var lista =
            await SocketHelper
                .EnviarYObtener<List<InventarioDTO>>(
                    _socket,
                    TiposMensaje.OBTENER_INVENTARIO,
                    new ObtenerInventarioRequest
                    {
                        IdSucursal =
                            SucursalFiltroInventario?.IdSucursal ?? SesionActual.IdSucursal
                    },
                    TiposMensaje.OBTENER_INVENTARIO);

        Inventario.Clear();

        if (lista == null)
        {
            MostrarError("No se pudo cargar el inventario.");
            return;
        }

        var stockBajo = new List<string>();

        foreach (var item in lista)
        {
            Inventario.Add(item);

            if (item.StockBajo)
                stockBajo.Add(
                    $"{item.NombreProducto} ({item.StockActual})");
        }

        if (stockBajo.Count > 0)
            MostrarAdvertencia(
                "Stock bajo: " +
                string.Join(", ", stockBajo));
    }

    [RelayCommand]
    private async Task AgregarInventario()
    {
        var dialog = new InventarioDialog(
            Productos.ToList());

        if (dialog.ShowDialog() != true)
            return;

        dialog.Inventario.IdSucursal =
            SucursalFiltroInventario?.IdSucursal ?? SesionActual.IdSucursal;

        await SocketHelper.EnviarComando(
            _socket,
            TiposMensaje.CREAR_INVENTARIO,
            dialog.Inventario);

        await CargarInventario();
    }

    [RelayCommand]
    private async Task EditarInventario()
    {
        if (InventarioSeleccionado == null)
            return;

        var dialog = new InventarioDialog(
            Productos.ToList(),
            InventarioSeleccionado);

        if (dialog.ShowDialog() != true)
            return;

        await SocketHelper.EnviarComando(
            _socket,
            TiposMensaje.EDITAR_INVENTARIO,
            dialog.Inventario);

        await CargarInventario();
    }

    // ═══════════════════════════════════════
    //  PANEL DE VENTAS
    // ═══════════════════════════════════════

    [RelayCommand]
    private async Task CargarReporteVentas()
    {
        await EjecutarSeguroAsync(async () =>
        {
            var request = new ObtenerVentasReporteRequest
            {
                IdSucursal =
                    SucursalFiltroVentas?.IdSucursal,
                FechaDesde = FechaDesde,
                FechaHasta =
                    FechaHasta.Date.AddDays(1)
                    .AddSeconds(-1)
            };

            // Resumen semanal
            var resumen =
                await SocketHelper
                    .EnviarYObtener<
                        List<VentaResumenSemanalDTO>>(
                        _socket,
                        TiposMensaje.OBTENER_VENTAS_RESUMEN,
                        request,
                        TiposMensaje.OBTENER_VENTAS_RESUMEN);

            ResumenSemanal.Clear();

            foreach (var r in resumen ?? [])
                ResumenSemanal.Add(r);

            // Detalle de ventas
            var detalle =
                await SocketHelper
                    .EnviarYObtener<
                        List<VentaReporteDTO>>(
                        _socket,
                        TiposMensaje.OBTENER_VENTAS_REPORTE,
                        request,
                        TiposMensaje.OBTENER_VENTAS_REPORTE);

            VentasDetalle.Clear();

            foreach (var v in detalle ?? [])
                VentasDetalle.Add(v);

            // Calcular totales del periodo
            TotalVentasPeriodo =
                detalle?.Sum(v => v.Total) ?? 0;
            CantidadVentasPeriodo =
                detalle?.Count ?? 0;

            if (CantidadVentasPeriodo == 0)
                MostrarInfo("No hay ventas en el período seleccionado.");
            else
                MostrarExito(
                    $"{CantidadVentasPeriodo} ventas — Total: {TotalVentasPeriodo:C2}");
        });
    }
}
