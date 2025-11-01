using System;
using System.Collections.Generic;
using EL.Entidades;
using Microsoft.EntityFrameworkCore;

namespace EL;
//ORM_EntityFramwork
public partial class ModuloERPContext : DbContext
{
    public ModuloERPContext()
    {
    }

    public ModuloERPContext(DbContextOptions<ModuloERPContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Cliente> Clientes { get; set; }

    public virtual DbSet<DetallePresupuesto> DetallePresupuestos { get; set; }

    public virtual DbSet<Dispositivo> Dispositivos { get; set; }

    public virtual DbSet<Falla> Fallas { get; set; }

    public virtual DbSet<MarcaDispositivo> MarcaDispositivos { get; set; }

    public virtual DbSet<OrdenTrabajo> OrdenTrabajos { get; set; }

    public virtual DbSet<OrdenTrabajoFalla> OrdenTrabajoFallas { get; set; }

    public virtual DbSet<OrdenTrabajoSolucione> OrdenTrabajoSoluciones { get; set; }

    public virtual DbSet<Presupuesto> Presupuestos { get; set; }

    public virtual DbSet<Producto> Productos { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Servicio> Servicios { get; set; }

    public virtual DbSet<Solucione> Soluciones { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=.;Database=dbModuloERP;User Id=sa;Password=1234;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.HasKey(e => e.IdCliente).HasName("PK__Clientes__D5946642CA85C3B3");

            entity.HasIndex(e => e.Correo, "UQ__Clientes__60695A1934CF8D0B").IsUnique();

            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.Correo)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Direccion)
                .HasMaxLength(300)
                .IsUnicode(false);
            entity.Property(e => e.FechaActualizacion).HasColumnType("datetime");
            entity.Property(e => e.FechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.Nombre)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.Telefono)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<DetallePresupuesto>(entity =>
        {
            entity.HasKey(e => e.IdDetallePresupuesto).HasName("PK__DetalleP__7791DC292CFFD3E4");

            entity.ToTable("DetallePresupuesto");

            entity.Property(e => e.PrecioUnitario).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.IdPresupuestoNavigation).WithMany(p => p.DetallePresupuestos)
                .HasForeignKey(d => d.IdPresupuesto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__DetallePr__IdPre__68487DD7");

            entity.HasOne(d => d.IdProductoNavigation).WithMany(p => p.DetallePresupuestos)
                .HasForeignKey(d => d.IdProducto)
                .HasConstraintName("FK__DetallePr__IdPro__693CA210");

            entity.HasOne(d => d.IdServicioNavigation).WithMany(p => p.DetallePresupuestos)
                .HasForeignKey(d => d.IdServicio)
                .HasConstraintName("FK__DetallePr__IdSer__6A30C649");
        });

        modelBuilder.Entity<Dispositivo>(entity =>
        {
            entity.HasKey(e => e.IdDispositivo).HasName("PK__Disposit__B1EDB8E4446E3C8C");

            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.Especificaciones)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FechaActualizacion).HasColumnType("datetime");
            entity.Property(e => e.FechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.Modelo)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.NumeroSerie)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Observacion)
                .HasMaxLength(1000)
                .IsUnicode(false);

            entity.HasOne(d => d.IdClienteNavigation).WithMany(p => p.Dispositivos)
                .HasForeignKey(d => d.IdCliente)
                .HasConstraintName("FK__Dispositi__IdCli__45F365D3");

            entity.HasOne(d => d.IdMarcaDispositivoNavigation).WithMany(p => p.Dispositivos)
                .HasForeignKey(d => d.IdMarcaDispositivo)
                .HasConstraintName("FK__Dispositi__IdMar__46E78A0C");
        });

        modelBuilder.Entity<Falla>(entity =>
        {
            entity.HasKey(e => e.IdFalla).HasName("PK__Fallas__43E2C93BB0A32278");

            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.NombreProblema)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<MarcaDispositivo>(entity =>
        {
            entity.HasKey(e => e.IdMarcaDispositivo).HasName("PK__MarcaDis__7274A396C349BBCD");

            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<OrdenTrabajo>(entity =>
        {
            entity.HasKey(e => e.IdOrdenTrabajo).HasName("PK__OrdenTra__48B02B96B7FB5040");

            entity.HasIndex(e => e.NumeroConsecutivo, "UQ__OrdenTra__FD70226C640A29F6").IsUnique();

            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.FechaActualizacion).HasColumnType("datetime");
            entity.Property(e => e.FechaOrdenTrabajo).HasColumnType("datetime");
            entity.Property(e => e.FechaRecibido).HasColumnType("datetime");
            entity.Property(e => e.FechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.Observaciones)
                .HasMaxLength(1000)
                .IsUnicode(false);

            entity.HasOne(d => d.IdDispositivoNavigation).WithMany(p => p.OrdenTrabajos)
                .HasForeignKey(d => d.IdDispositivo)
                .HasConstraintName("FK__OrdenTrab__IdDis__5165187F");
        });

        modelBuilder.Entity<OrdenTrabajoFalla>(entity =>
        {
            entity.HasKey(e => e.IdOrdenTrabajoFalla).HasName("PK__OrdenTra__EDFE800552E6764F");

            entity.HasOne(d => d.IdFallaNavigation).WithMany(p => p.OrdenTrabajoFallas)
                .HasForeignKey(d => d.IdFalla)
                .HasConstraintName("FK__OrdenTrab__IdFal__5629CD9C");

            entity.HasOne(d => d.IdOrdenTrabajoNavigation).WithMany(p => p.OrdenTrabajoFallas)
                .HasForeignKey(d => d.IdOrdenTrabajo)
                .HasConstraintName("FK__OrdenTrab__IdOrd__5535A963");
        });

        modelBuilder.Entity<OrdenTrabajoSolucione>(entity =>
        {
            entity.HasKey(e => e.IdOrdenTrabajoSolucion).HasName("PK__OrdenTra__E7FA0DD0A521ECFA");

            entity.HasOne(d => d.IdOrdenTrabajoNavigation).WithMany(p => p.OrdenTrabajoSoluciones)
                .HasForeignKey(d => d.IdOrdenTrabajo)
                .HasConstraintName("FK__OrdenTrab__IdOrd__59063A47");

            entity.HasOne(d => d.IdSolucionNavigation).WithMany(p => p.OrdenTrabajoSoluciones)
                .HasForeignKey(d => d.IdSolucion)
                .HasConstraintName("FK__OrdenTrab__IdSol__59FA5E80");
        });

        modelBuilder.Entity<Presupuesto>(entity =>
        {
            entity.HasKey(e => e.IdPresupuesto).HasName("PK__Presupue__D70FD19094808FF8");

            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.FechaActualizacion).HasColumnType("datetime");
            entity.Property(e => e.FechaPresupuesto).HasColumnType("datetime");
            entity.Property(e => e.FechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.Observacion)
                .HasMaxLength(1000)
                .IsUnicode(false);

            entity.HasOne(d => d.IdOrdenTrabajoNavigation).WithMany(p => p.Presupuestos)
                .HasForeignKey(d => d.IdOrdenTrabajo)
                .HasConstraintName("FK__Presupues__IdOrd__5CD6CB2B");
        });

        modelBuilder.Entity<Producto>(entity =>
        {
            entity.HasKey(e => e.IdProducto).HasName("PK__Producto__09889210981634CD");

            entity.HasIndex(e => e.CodigoProducto, "UQ__Producto__785B009F6BB5F8C7").IsUnique();

            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.CodigoProducto)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.FechaActualizacion).HasColumnType("datetime");
            entity.Property(e => e.FechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.PrecioCompra).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PrecioVenta).HasColumnType("decimal(18, 2)");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.IdRol).HasName("PK__Roles__2A49584C5C2BB247");

            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.Rol)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Servicio>(entity =>
        {
            entity.HasKey(e => e.IdServicio).HasName("PK__Servicio__2DCCF9A267626D65");

            entity.HasIndex(e => e.CodigoServicio, "UQ__Servicio__32DEAC541499AA08").IsUnique();

            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.CodigoServicio)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Duracion).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.FechaActualización).HasColumnType("datetime");
            entity.Property(e => e.FechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Precio).HasColumnType("decimal(18, 2)");
        });

        modelBuilder.Entity<Solucione>(entity =>
        {
            entity.HasKey(e => e.IdSolucion).HasName("PK__Solucion__FB0E0FE454BF5320");

            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.NombreSolucion)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.IdUsuario).HasName("PK__Usuarios__5B65BF97806405C3");

            entity.HasIndex(e => e.Username, "UQ__Usuarios__536C85E4BB727244").IsUnique();

            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.FechaActualizacion).HasColumnType("datetime");
            entity.Property(e => e.FechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.NombreCorriente)
                .HasMaxLength(75)
                .IsUnicode(false);
            entity.Property(e => e.Username)
                .HasMaxLength(25)
                .IsUnicode(false);

            entity.HasOne(d => d.IdRolNavigation).WithMany(p => p.Usuarios)
                .HasForeignKey(d => d.IdRol)
                .HasConstraintName("FK__Usuarios__IdRol__3B75D760");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
