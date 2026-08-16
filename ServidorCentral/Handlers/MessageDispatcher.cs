using System.Text.Json;
using BibliotecaCompartida.Network;
using ServidorCentral.Network;

namespace ServidorCentral.Handlers;

public static class MessageDispatcher
{
    public static async Task ProcesarMensaje(
        ClienteConectado cliente,
        string json)
    {
        var mensaje =
            JsonSerializer.Deserialize<MensajeSocket>(json);

        if (mensaje == null)
            return;

        if (AuthorizationHelper.RequiereAutenticacion(mensaje.Tipo)
            && !cliente.Autenticado)
        {
            await SocketSender.EnviarError(
                cliente,
                "Debe iniciar sesión.");

            return;
        }

        if (cliente.Autenticado
            && !AuthorizationHelper.TienePermiso(
                mensaje.Tipo,
                cliente.Rol))
        {
            await SocketSender.EnviarError(
                cliente,
                "No tiene permisos para esta operación.");

            return;
        }

        try
        {
        switch (mensaje.Tipo)
        {
            case TiposMensaje.LOGIN:

                await LoginHandler.Procesar(
                    cliente,
                    mensaje);

                break;

            case TiposMensaje.OBTENER_MESAS:

                await MesaHandler
                    .ObtenerMesas(
                        cliente,
                        mensaje);

                break;

            case TiposMensaje.ABRIR_CUENTA:

                await CuentaHandler
                    .AbrirCuenta(
                        cliente,
                        mensaje);

                break;

            case TiposMensaje.OBTENER_CUENTA:

                await CuentaHandler
                    .ObtenerCuenta(
                        cliente,
                        mensaje);

                break;

            case TiposMensaje.OBTENER_CUENTA_POR_MESA:

                await CuentaHandler
                    .ObtenerCuentaPorMesa(
                        cliente,
                        mensaje);

                break;

            case TiposMensaje.CERRAR_CUENTA:

                await CuentaHandler
                    .CerrarCuenta(
                        cliente,
                        mensaje);

                break;

            case TiposMensaje.OBTENER_PRODUCTOS:

                await ProductoHandler
                    .ObtenerProductos(
                        cliente,
                        mensaje);

                break;

            case TiposMensaje.CREAR_PEDIDO:

                await PedidoHandler
                    .CrearPedido(
                        cliente,
                        mensaje);

                break;

            case TiposMensaje.SOLICITAR_PEDIDO_MESA:

                await PedidoMesaHandler
                    .SolicitarPedido(
                        cliente,
                        mensaje);

                break;

            case TiposMensaje.OBTENER_PEDIDOS_MESA_PENDIENTES:

                await PedidoMesaHandler
                    .ObtenerPendientes(
                        cliente,
                        mensaje);

                break;

            case TiposMensaje.APROBAR_PEDIDO:

                await PedidoMesaHandler
                    .AprobarPedido(
                        cliente,
                        mensaje);

                break;

            case TiposMensaje.RECHAZAR_PEDIDO:

                await PedidoMesaHandler
                    .RechazarPedido(
                        cliente,
                        mensaje);

                break;

            case TiposMensaje.SOLICITAR_CUENTA_MESA:

                await PedidoMesaHandler
                    .SolicitarCuenta(
                        cliente,
                        mensaje);

                break;

            case TiposMensaje.CAMBIAR_ESTADO_PEDIDO:

                await PedidoHandler
                    .CambiarEstado(
                        cliente,
                        mensaje);

                break;

            case TiposMensaje.OBTENER_PEDIDOS_PENDIENTES:

                await PedidoHandler
                    .ObtenerPedidosPendientes(
                        cliente,
                        mensaje);

                break;

            case TiposMensaje.OBTENER_PRODUCTOS_ADMIN:

                await ProductoHandler
                    .ObtenerProductosAdmin(
                        cliente,
                        mensaje);

                break;

            case TiposMensaje.CREAR_PRODUCTO:

                await ProductoHandler
                    .CrearProducto(
                        cliente,
                        mensaje);

                break;

            case TiposMensaje.EDITAR_PRODUCTO:

                await ProductoHandler
                    .EditarProducto(
                        cliente,
                        mensaje);

                break;

            case TiposMensaje.ELIMINAR_PRODUCTO:

                await ProductoHandler
                    .EliminarProducto(
                        cliente,
                        mensaje);

                break;

            case TiposMensaje.OBTENER_CATEGORIAS:

                await CategoriaHandler
                    .ObtenerCategorias(
                        cliente,
                        mensaje);

                break;

            case TiposMensaje.CREAR_CATEGORIA:

                await CategoriaHandler
                    .CrearCategoria(
                        cliente,
                        mensaje);

                break;

            case TiposMensaje.EDITAR_CATEGORIA:

                await CategoriaHandler
                    .EditarCategoria(
                        cliente,
                        mensaje);

                break;

            case TiposMensaje.ELIMINAR_CATEGORIA:

                await CategoriaHandler
                    .EliminarCategoria(
                        cliente,
                        mensaje);

                break;

            case TiposMensaje.OBTENER_USUARIOS:

                await UsuarioAdminHandler
                    .ObtenerUsuarios(
                        cliente,
                        mensaje);

                break;

            case TiposMensaje.CREAR_USUARIO:

                await UsuarioAdminHandler
                    .CrearUsuario(
                        cliente,
                        mensaje);

                break;

            case TiposMensaje.EDITAR_USUARIO:

                await UsuarioAdminHandler
                    .EditarUsuario(
                        cliente,
                        mensaje);

                break;

            case TiposMensaje.ELIMINAR_USUARIO:

                await UsuarioAdminHandler
                    .EliminarUsuario(
                        cliente,
                        mensaje);

                break;

            case TiposMensaje.OBTENER_INVENTARIO:

                await InventarioHandler
                    .ObtenerInventario(
                        cliente,
                        mensaje);

                break;

            case TiposMensaje.CREAR_INVENTARIO:

                await InventarioHandler
                    .CrearInventario(
                        cliente,
                        mensaje);

                break;

            case TiposMensaje.EDITAR_INVENTARIO:

                await InventarioHandler
                    .EditarInventario(
                        cliente,
                        mensaje);

                break;

            case TiposMensaje.OBTENER_SUCURSALES:

                await SucursalHandler
                    .ObtenerSucursales(
                        cliente,
                        mensaje);

                break;

            case TiposMensaje.CREAR_SUCURSAL:

                await SucursalHandler
                    .CrearSucursal(
                        cliente,
                        mensaje);

                break;

            case TiposMensaje.EDITAR_SUCURSAL:

                await SucursalHandler
                    .EditarSucursal(
                        cliente,
                        mensaje);

                break;

            case TiposMensaje.OBTENER_DETALLE_SUCURSAL:

                await SucursalHandler
                    .ObtenerDetalle(
                        cliente,
                        mensaje);

                break;

            case TiposMensaje.OBTENER_MESAS_ADMIN:

                await MesaHandler
                    .ObtenerMesasAdmin(
                        cliente,
                        mensaje);

                break;

            case TiposMensaje.CREAR_MESA:

                await MesaHandler
                    .CrearMesa(
                        cliente,
                        mensaje);

                break;

            case TiposMensaje.ELIMINAR_MESA:

                await MesaHandler
                    .EliminarMesa(
                        cliente,
                        mensaje);

                break;

            case TiposMensaje.OBTENER_VENTAS_REPORTE:

                await VentaReporteHandler
                    .ObtenerVentas(
                        cliente,
                        mensaje);

                break;

            case TiposMensaje.OBTENER_VENTAS_RESUMEN:

                await VentaReporteHandler
                    .ObtenerResumen(
                        cliente,
                        mensaje);

                break;

            default:

                await SocketSender.EnviarError(
                    cliente,
                    $"Tipo de mensaje desconocido: {mensaje.Tipo}");

                break;
        }
        }
        catch (Exception ex)
        {
            Console.WriteLine(
                $"Error procesando {mensaje.Tipo}: {ex.Message}");

            await SocketSender.EnviarError(
                cliente,
                "Ocurrió un error al procesar la solicitud.");
        }
    }
}
