using Microsoft.EntityFrameworkCore;
using AccesoDatos.Entidades;

namespace AccesoDatos.Context;

public class RestauranteDbContext : DbContext
{
    public RestauranteDbContext(
        DbContextOptions<RestauranteDbContext> options)
        : base(options)
    {
    }

    public DbSet<UsuarioEntity> Usuarios => Set<UsuarioEntity>();

    public DbSet<SucursalEntity> Sucursales => Set<SucursalEntity>();

    public DbSet<MesaEntity> Mesas =>
        Set<MesaEntity>();

    public DbSet<CuentaEntity> Cuentas =>
        Set<CuentaEntity>();

    public DbSet<ProductoEntity> Productos =>
        Set<ProductoEntity>();

    public DbSet<PedidoEntity> Pedidos =>
        Set<PedidoEntity>();

    public DbSet<DetallePedidoEntity> DetallePedidos =>
        Set<DetallePedidoEntity>();

    public DbSet<HistorialPedidoEntity> HistorialPedidos =>
        Set<HistorialPedidoEntity>();

    public DbSet<VentaEntity> Ventas =>
        Set<VentaEntity>();

    public DbSet<CategoriaEntity> Categorias =>
        Set<CategoriaEntity>();

    public DbSet<AuditoriaProductoEntity> AuditoriaProductos =>
        Set<AuditoriaProductoEntity>();

    public DbSet<InventarioEntity> Inventarios =>
        Set<InventarioEntity>();

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UsuarioEntity>()
            .ToTable("Usuario")
            .HasKey(x => x.IdUsuario);

        modelBuilder.Entity<SucursalEntity>()
            .ToTable("Sucursal")
            .HasKey(x => x.IdSucursal);

        modelBuilder.Entity<UsuarioEntity>()
            .HasOne(x => x.Sucursal)
            .WithMany(x => x.Usuarios)
            .HasForeignKey(x => x.IdSucursal);

        modelBuilder.Entity<MesaEntity>()
            .ToTable("Mesa")
            .HasKey(x => x.IdMesa);

        modelBuilder.Entity<CuentaEntity>()
            .ToTable("Cuenta")
            .HasKey(x => x.IdCuenta);

        modelBuilder.Entity<ProductoEntity>()
            .ToTable("Producto")
            .HasKey(x => x.IdProducto);

        modelBuilder.Entity<PedidoEntity>()
            .ToTable("Pedido")
            .HasKey(x => x.IdPedido);

        modelBuilder.Entity<DetallePedidoEntity>()
            .ToTable("DetallePedido")
            .HasKey(x => x.IdDetallePedido);

        modelBuilder.Entity<DetallePedidoEntity>()
            .Property(x => x.IdDetallePedido)
            .HasColumnName("IdDetalle");

        modelBuilder.Entity<PedidoEntity>()
            .HasOne(x => x.Cuenta)
            .WithMany()
            .HasForeignKey(x => x.IdCuenta);

        modelBuilder.Entity<CuentaEntity>()
            .HasOne(x => x.Mesa)
            .WithMany()
            .HasForeignKey(x => x.IdMesa);

        modelBuilder.Entity<DetallePedidoEntity>()
            .HasOne(x => x.Producto)
            .WithMany()
            .HasForeignKey(x => x.IdProducto);

        modelBuilder.Entity<DetallePedidoEntity>()
            .HasOne(x => x.Pedido)
            .WithMany(x => x.Detalles)
            .HasForeignKey(x => x.IdPedido);

        modelBuilder.Entity<HistorialPedidoEntity>()
            .ToTable("HistorialPedido")
            .HasKey(x => x.IdHistorialPedido);

        modelBuilder.Entity<HistorialPedidoEntity>()
            .Property(x => x.IdHistorialPedido)
            .HasColumnName("IdHistorial");

        modelBuilder.Entity<VentaEntity>()
            .ToTable("Venta")
            .HasKey(x => x.IdVenta);

        modelBuilder.Entity<VentaEntity>()
            .HasOne(x => x.Cuenta)
            .WithMany()
            .HasForeignKey(x => x.IdCuenta);

        modelBuilder.Entity<CategoriaEntity>()
            .ToTable("Categoria")
            .HasKey(x => x.IdCategoria);

        modelBuilder.Entity<AuditoriaProductoEntity>()
            .ToTable("AuditoriaProducto")
            .HasKey(x => x.IdAuditoria);

        modelBuilder.Entity<InventarioEntity>()
            .ToTable("InventarioSucursal")
            .HasKey(x => x.IdInventario);

        modelBuilder.Entity<InventarioEntity>()
            .HasOne(x => x.Producto)
            .WithMany()
            .HasForeignKey(x => x.IdProducto);

        modelBuilder.Entity<InventarioEntity>()
            .HasOne(x => x.Sucursal)
            .WithMany()
            .HasForeignKey(x => x.IdSucursal);
    }
}
