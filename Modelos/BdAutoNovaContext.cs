using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace AutoNova_System.Modelos;

public partial class BdAutoNovaContext : DbContext
{
    public BdAutoNovaContext()
    {
    }

    public BdAutoNovaContext(DbContextOptions<BdAutoNovaContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Cliente> Clientes { get; set; }

    public virtual DbSet<DetalleFactura> DetalleFacturas { get; set; }

    public virtual DbSet<Factura> Facturas { get; set; }

    public virtual DbSet<Financiamiento> Financiamientos { get; set; }

    public virtual DbSet<Marca> Marcas { get; set; }

    public virtual DbSet<MetodoPago> MetodoPagos { get; set; }

    public virtual DbSet<Modelo> Modelos { get; set; }

    public virtual DbSet<Proveedor> Proveedors { get; set; }

    public virtual DbSet<Reporte> Reportes { get; set; }

    public virtual DbSet<Rol> Rols { get; set; }

    public virtual DbSet<RolUsuario> RolUsuarios { get; set; }

    public virtual DbSet<Tipo> Tipos { get; set; }

    public virtual DbSet<Transmision> Transmisions { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    public virtual DbSet<Vehiculo> Vehiculos { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=localhost\\SQLEXPRESS;Database=BD_AUTO_NOVA;Trusted_Connection=True; Encrypt=False;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.HasKey(e => e.IdCliente).HasName("PK_Id_Cliente");

            entity.ToTable("CLIENTE");

            entity.HasIndex(e => e.DuiCliente, "UQ_Dui_Cliente").IsUnique();

            entity.Property(e => e.IdCliente).HasColumnName("Id_Cliente");
            entity.Property(e => e.ApellidoCliente)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Apellido_Cliente");
            entity.Property(e => e.CorreCliente)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Corre_Cliente");
            entity.Property(e => e.DireccionCliente)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("Direccion_Cliente");
            entity.Property(e => e.DuiCliente)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("Dui_Cliente");
            entity.Property(e => e.NombreCliente)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Nombre_Cliente");
            entity.Property(e => e.TelefonoCliente)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("Telefono_Cliente");
        });

        modelBuilder.Entity<DetalleFactura>(entity =>
        {
            entity.HasKey(e => e.IdDetalleFactura).HasName("PK_Id_Detalle_Factura");

            entity.ToTable("DETALLE_FACTURA");

            entity.Property(e => e.IdDetalleFactura).HasColumnName("Id_Detalle_Factura");
            entity.Property(e => e.CantidadFactura).HasColumnName("Cantidad_Factura");
            entity.Property(e => e.IdFactura).HasColumnName("Id_Factura");
            entity.Property(e => e.IdVehiculo).HasColumnName("Id_Vehiculo");

            entity.HasOne(d => d.IdFacturaNavigation).WithMany(p => p.DetalleFacturas)
                .HasForeignKey(d => d.IdFactura)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DetalleFactura_Factura");

            entity.HasOne(d => d.IdVehiculoNavigation).WithMany(p => p.DetalleFacturas)
                .HasForeignKey(d => d.IdVehiculo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DetalleFactura_Vehiculo");
        });

        modelBuilder.Entity<Factura>(entity =>
        {
            entity.HasKey(e => e.IdFactura).HasName("PK_Id_Factura");

            entity.ToTable("FACTURA");

            entity.Property(e => e.IdFactura).HasColumnName("Id_Factura");
            entity.Property(e => e.FechaFactura).HasColumnName("Fecha_Factura");
            entity.Property(e => e.IdCliente).HasColumnName("Id_Cliente");
            entity.Property(e => e.IdFinanciamiento).HasColumnName("Id_Financiamiento");
            entity.Property(e => e.IdMetodoPago).HasColumnName("Id_Metodo_Pago");
            entity.Property(e => e.IdUsuario).HasColumnName("Id_Usuario");
            entity.Property(e => e.MontoTotal)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("Monto_Total");

            entity.HasOne(d => d.IdClienteNavigation).WithMany(p => p.Facturas)
                .HasForeignKey(d => d.IdCliente)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Factura_Cliente");

            entity.HasOne(d => d.IdFinanciamientoNavigation).WithMany(p => p.Facturas)
                .HasForeignKey(d => d.IdFinanciamiento)
                .HasConstraintName("FK_Factura_Financiamiento");

            entity.HasOne(d => d.IdMetodoPagoNavigation).WithMany(p => p.Facturas)
                .HasForeignKey(d => d.IdMetodoPago)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Id_Metodo_Pago");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.Facturas)
                .HasForeignKey(d => d.IdUsuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Factura_Usuario");
        });

        modelBuilder.Entity<Financiamiento>(entity =>
        {
            entity.HasKey(e => e.IdFinanciamiento).HasName("PK_Id_Financiamiento");

            entity.ToTable("FINANCIAMIENTO");

            entity.Property(e => e.IdFinanciamiento).HasColumnName("Id_Financiamiento");
            entity.Property(e => e.CuotaMensual)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("Cuota_Mensual");
            entity.Property(e => e.MontoFinanciamiento)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("Monto_Financiamiento");
            entity.Property(e => e.PlazoMeses).HasColumnName("Plazo_Meses");
            entity.Property(e => e.Prima).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.SaldoFinanciado)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("Saldo_Financiado");
            entity.Property(e => e.TasaInteresAnual)
                .HasColumnType("decimal(5, 2)")
                .HasColumnName("Tasa_Interes_Anual");
        });

        modelBuilder.Entity<Marca>(entity =>
        {
            entity.HasKey(e => e.IdMarca).HasName("PK_Id_Marca");

            entity.ToTable("MARCA");

            entity.Property(e => e.IdMarca).HasColumnName("Id_Marca");
            entity.Property(e => e.EstadoMarca)
                .HasDefaultValue(true)
                .HasColumnName("Estado_Marca");
            entity.Property(e => e.NombreMarca)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Nombre_Marca");
        });

        modelBuilder.Entity<MetodoPago>(entity =>
        {
            entity.HasKey(e => e.IdMetodoPago).HasName("PK_Id_Metodo_Pago");

            entity.ToTable("METODO_PAGO");

            entity.Property(e => e.IdMetodoPago).HasColumnName("Id_Metodo_Pago");
            entity.Property(e => e.NombreMetodoPago)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("Nombre_Metodo_Pago");
        });

        modelBuilder.Entity<Modelo>(entity =>
        {
            entity.HasKey(e => e.IdModelo).HasName("PK_Id_Modelo");

            entity.ToTable("MODELO");

            entity.Property(e => e.IdModelo).HasColumnName("Id_Modelo");
            entity.Property(e => e.EstadoModelo)
                .HasDefaultValue(true)
                .HasColumnName("Estado_Modelo");
            entity.Property(e => e.NombreModelo)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Nombre_Modelo");
        });

        modelBuilder.Entity<Proveedor>(entity =>
        {
            entity.HasKey(e => e.IdProveedor).HasName("PK_Id_Proveedor");

            entity.ToTable("PROVEEDOR");

            entity.Property(e => e.IdProveedor).HasColumnName("Id_Proveedor");
            entity.Property(e => e.EstadoProveedor)
                .HasDefaultValue(true)
                .HasColumnName("Estado_Proveedor");
            entity.Property(e => e.NombreProveedor)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Nombre_Proveedor");
        });

        modelBuilder.Entity<Reporte>(entity =>
        {
            entity.HasKey(e => e.IdReporte).HasName("PK_Id_Reporte");

            entity.ToTable("REPORTE");

            entity.Property(e => e.IdReporte).HasColumnName("Id_Reporte");
            entity.Property(e => e.FechaReporte).HasColumnName("Fecha_Reporte");
            entity.Property(e => e.IdFactura).HasColumnName("Id_Factura");
            entity.Property(e => e.MetodoPagoReporte)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Metodo_Pago_Reporte");
            entity.Property(e => e.PrecioReporte)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("Precio_Reporte");
            entity.Property(e => e.TotalVenta)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("Total_Venta");
            entity.Property(e => e.UsuarioReporte)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Usuario_Reporte");
            entity.Property(e => e.VehiculoReporte)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("Vehiculo_Reporte");
            entity.Property(e => e.VinReporte)
                .HasMaxLength(17)
                .IsUnicode(false)
                .HasColumnName("Vin_Reporte");

            entity.HasOne(d => d.IdFacturaNavigation).WithMany(p => p.Reportes)
                .HasForeignKey(d => d.IdFactura)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Reporte_Factura");
        });

        modelBuilder.Entity<Rol>(entity =>
        {
            entity.HasKey(e => e.IdRol).HasName("PK_Id_Rol");

            entity.ToTable("ROL");

            entity.Property(e => e.IdRol).HasColumnName("Id_Rol");
            entity.Property(e => e.EstadoRol)
                .HasDefaultValue(true)
                .HasColumnName("Estado_Rol");
            entity.Property(e => e.NombreRol)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Nombre_Rol");
        });

        modelBuilder.Entity<RolUsuario>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Id_RolUsuario");

            entity.ToTable("ROL_USUARIO");

            entity.Property(e => e.IdRol).HasColumnName("Id_Rol");
            entity.Property(e => e.IdUsuario).HasColumnName("Id_Usuario");

            entity.HasOne(d => d.IdRolNavigation).WithMany(p => p.RolUsuarios)
                .HasForeignKey(d => d.IdRol)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RolUsuario_Rol");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.RolUsuarios)
                .HasForeignKey(d => d.IdUsuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RolUsuario_Usuario");
        });

        modelBuilder.Entity<Tipo>(entity =>
        {
            entity.HasKey(e => e.IdTipo).HasName("PK_Id_Tipo");

            entity.ToTable("TIPO");

            entity.Property(e => e.IdTipo).HasColumnName("Id_Tipo");
            entity.Property(e => e.NombreTipo)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Nombre_Tipo");
        });

        modelBuilder.Entity<Transmision>(entity =>
        {
            entity.HasKey(e => e.IdTransmision).HasName("PK_Id_Transmision");

            entity.ToTable("TRANSMISION");

            entity.Property(e => e.IdTransmision).HasColumnName("Id_Transmision");
            entity.Property(e => e.NombreTransmision)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Nombre_Transmision");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.IdUsuario).HasName("PK_Id_Usuario");

            entity.ToTable("USUARIO");

            entity.Property(e => e.IdUsuario).HasColumnName("Id_Usuario");
            entity.Property(e => e.EstadoUsuario)
                .HasDefaultValue(true)
                .HasColumnName("Estado_Usuario");
            entity.Property(e => e.NombreUsuario)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Nombre_Usuario");
            entity.Property(e => e.Passwords)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Vehiculo>(entity =>
        {
            entity.HasKey(e => e.IdVehiculo).HasName("PK_Id_Vehiculo");

            entity.ToTable("VEHICULO");

            entity.HasIndex(e => e.Vin, "UQ_VIN").IsUnique();

            entity.Property(e => e.IdVehiculo).HasColumnName("Id_Vehiculo");
            entity.Property(e => e.Color)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Estado)
                .HasMaxLength(20)
                .HasDefaultValue("En Stock");
            entity.Property(e => e.IdMarca).HasColumnName("Id_Marca");
            entity.Property(e => e.IdModelo).HasColumnName("Id_Modelo");
            entity.Property(e => e.IdProveedor).HasColumnName("Id_Proveedor");
            entity.Property(e => e.IdTipo).HasColumnName("Id_Tipo");
            entity.Property(e => e.IdTransmision).HasColumnName("Id_Transmision");
            entity.Property(e => e.Precio).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Vin)
                .HasMaxLength(17)
                .IsUnicode(false)
                .HasColumnName("VIN");

            entity.HasOne(d => d.IdMarcaNavigation).WithMany(p => p.Vehiculos)
                .HasForeignKey(d => d.IdMarca)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Vehiculo_Marca");

            entity.HasOne(d => d.IdModeloNavigation).WithMany(p => p.Vehiculos)
                .HasForeignKey(d => d.IdModelo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Vehiculo_Modelo");

            entity.HasOne(d => d.IdProveedorNavigation).WithMany(p => p.Vehiculos)
                .HasForeignKey(d => d.IdProveedor)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Vehiculo_Proveedor");

            entity.HasOne(d => d.IdTipoNavigation).WithMany(p => p.Vehiculos)
                .HasForeignKey(d => d.IdTipo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Vehiculo_Tipo");

            entity.HasOne(d => d.IdTransmisionNavigation).WithMany(p => p.Vehiculos)
                .HasForeignKey(d => d.IdTransmision)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Vehiculo_Transmision");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
