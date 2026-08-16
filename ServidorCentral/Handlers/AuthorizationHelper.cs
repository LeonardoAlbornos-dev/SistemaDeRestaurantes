using BibliotecaCompartida.Enums;
using BibliotecaCompartida.Network;

namespace ServidorCentral.Handlers;

public static class AuthorizationHelper
{
    private static readonly HashSet<string> MensajesPublicos =
    [
        TiposMensaje.LOGIN,
        TiposMensaje.OBTENER_PRODUCTOS,
        TiposMensaje.OBTENER_CUENTA_POR_MESA,
        TiposMensaje.OBTENER_MESAS,
        TiposMensaje.OBTENER_CUENTA,
        TiposMensaje.SOLICITAR_PEDIDO_MESA,
        TiposMensaje.SOLICITAR_CUENTA_MESA,
        TiposMensaje.OBTENER_SUCURSALES
    ];

    private static readonly Dictionary<string, HashSet<string>>
        RolesPermitidos = new()
        {
            [TiposMensaje.OBTENER_MESAS] =
                [nameof(RolUsuario.Cajero), nameof(RolUsuario.Administrador)],

            [TiposMensaje.ABRIR_CUENTA] =
                [nameof(RolUsuario.Cajero), nameof(RolUsuario.Administrador)],

            [TiposMensaje.OBTENER_CUENTA] =
            [
                nameof(RolUsuario.Cajero),
                nameof(RolUsuario.Administrador)
            ],

            [TiposMensaje.OBTENER_CUENTA_POR_MESA] =
            [
                nameof(RolUsuario.Cajero),
                nameof(RolUsuario.Administrador)
            ],

            [TiposMensaje.CERRAR_CUENTA] =
                [nameof(RolUsuario.Cajero), nameof(RolUsuario.Administrador)],

            [TiposMensaje.OBTENER_PRODUCTOS] =
            [
                nameof(RolUsuario.Cajero),
                nameof(RolUsuario.Administrador)
            ],

            [TiposMensaje.CREAR_PEDIDO] =
            [
                nameof(RolUsuario.Cajero),
                nameof(RolUsuario.Administrador)
            ],

            [TiposMensaje.SOLICITAR_PEDIDO_MESA] =
                [nameof(RolUsuario.Cajero), nameof(RolUsuario.Administrador)],

            [TiposMensaje.OBTENER_PEDIDOS_MESA_PENDIENTES] =
                [nameof(RolUsuario.Cajero), nameof(RolUsuario.Administrador)],

            [TiposMensaje.APROBAR_PEDIDO] =
                [nameof(RolUsuario.Cajero), nameof(RolUsuario.Administrador)],

            [TiposMensaje.RECHAZAR_PEDIDO] =
                [nameof(RolUsuario.Cajero), nameof(RolUsuario.Administrador)],

            [TiposMensaje.CAMBIAR_ESTADO_PEDIDO] =
            [
                nameof(RolUsuario.Cocinero),
                nameof(RolUsuario.Cajero),
                nameof(RolUsuario.Administrador)
            ],

            [TiposMensaje.OBTENER_PEDIDOS_PENDIENTES] =
                [nameof(RolUsuario.Cocinero)],

            [TiposMensaje.OBTENER_PRODUCTOS_ADMIN] =
                [nameof(RolUsuario.Administrador)],

            [TiposMensaje.CREAR_PRODUCTO] =
                [nameof(RolUsuario.Administrador)],

            [TiposMensaje.EDITAR_PRODUCTO] =
                [nameof(RolUsuario.Administrador)],

            [TiposMensaje.ELIMINAR_PRODUCTO] =
                [nameof(RolUsuario.Administrador)],

            [TiposMensaje.OBTENER_CATEGORIAS] =
                [nameof(RolUsuario.Administrador)],

            [TiposMensaje.CREAR_CATEGORIA] =
                [nameof(RolUsuario.Administrador)],

            [TiposMensaje.EDITAR_CATEGORIA] =
                [nameof(RolUsuario.Administrador)],

            [TiposMensaje.ELIMINAR_CATEGORIA] =
                [nameof(RolUsuario.Administrador)],

            [TiposMensaje.OBTENER_USUARIOS] =
                [nameof(RolUsuario.Administrador)],

            [TiposMensaje.CREAR_USUARIO] =
                [nameof(RolUsuario.Administrador)],

            [TiposMensaje.EDITAR_USUARIO] =
                [nameof(RolUsuario.Administrador)],

            [TiposMensaje.ELIMINAR_USUARIO] =
                [nameof(RolUsuario.Administrador)],

            [TiposMensaje.OBTENER_INVENTARIO] =
                [nameof(RolUsuario.Administrador)],

            [TiposMensaje.CREAR_INVENTARIO] =
                [nameof(RolUsuario.Administrador)],

            [TiposMensaje.EDITAR_INVENTARIO] =
                [nameof(RolUsuario.Administrador)],

            [TiposMensaje.OBTENER_SUCURSALES] =
                [nameof(RolUsuario.Administrador), nameof(RolUsuario.Cajero)],

            [TiposMensaje.CREAR_SUCURSAL] =
                [nameof(RolUsuario.Administrador)],

            [TiposMensaje.EDITAR_SUCURSAL] =
                [nameof(RolUsuario.Administrador)],

            [TiposMensaje.OBTENER_DETALLE_SUCURSAL] =
                [nameof(RolUsuario.Administrador)],

            [TiposMensaje.OBTENER_MESAS_ADMIN] =
                [nameof(RolUsuario.Administrador)],

            [TiposMensaje.CREAR_MESA] =
                [nameof(RolUsuario.Administrador)],

            [TiposMensaje.ELIMINAR_MESA] =
                [nameof(RolUsuario.Administrador)],

            [TiposMensaje.OBTENER_VENTAS_REPORTE] =
                [nameof(RolUsuario.Administrador)],

            [TiposMensaje.OBTENER_VENTAS_RESUMEN] =
                [nameof(RolUsuario.Administrador)]
        };

    public static bool RequiereAutenticacion(string tipo) =>
        !MensajesPublicos.Contains(tipo);

    public static bool TienePermiso(string tipo, string rol)
    {
        if (!RolesPermitidos.TryGetValue(tipo, out var roles))
            return true;

        return roles.Contains(rol);
    }
}
