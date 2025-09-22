using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace ReparacionVehiculos.Models;

public partial class PruebaTecnicaContext : DbContext
{
    public PruebaTecnicaContext()
    {
    }

    public PruebaTecnicaContext(DbContextOptions<PruebaTecnicaContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Cliente> Clientes { get; set; }

    public virtual DbSet<Factura> Facturas { get; set; }

    public virtual DbSet<FotosServicio> FotosServicios { get; set; }

    public virtual DbSet<Repuesto> Repuestos { get; set; }

    public virtual DbSet<RepuestosServicio> RepuestosServicios { get; set; }

    public virtual DbSet<Servicio> Servicios { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    public virtual DbSet<Vehiculo> Vehiculos { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=Steven;Database=PruebaTecnica;Trusted_Connection=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Clientes__3214EC0740320E26");

            entity.Property(e => e.Direccion).HasMaxLength(300);
            entity.Property(e => e.Email).HasMaxLength(150);
            entity.Property(e => e.Nit)
                .HasMaxLength(50)
                .HasColumnName("NIT");
            entity.Property(e => e.Nombre).HasMaxLength(200);
            entity.Property(e => e.Telefono).HasMaxLength(50);
        });

        modelBuilder.Entity<Factura>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.ClienteNit)
                .HasMaxLength(50)
                .HasColumnName("ClienteNIT");
            entity.Property(e => e.ClienteNombre).HasMaxLength(200);
            entity.Property(e => e.Descripcion).HasMaxLength(500);
            entity.Property(e => e.Iva)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("IVA");
            entity.Property(e => e.ManoObra).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.MecanicoNombre).HasMaxLength(200);
            entity.Property(e => e.PrecioUnitario).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Subtotal).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Total).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TotalItem).HasColumnType("decimal(18, 2)");
        });

        modelBuilder.Entity<FotosServicio>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__FotosSer__3214EC07F49FF99A");

            entity.ToTable("FotosServicio");

            entity.Property(e => e.FechaSubida).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Url).HasMaxLength(500);

            entity.HasOne(d => d.Servicio).WithMany(p => p.FotosServicios)
                .HasForeignKey(d => d.ServicioId)
                .HasConstraintName("FK__FotosServ__Servi__45F365D3");
        });

        modelBuilder.Entity<Repuesto>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Repuesto__3214EC076CAE49DB");

            entity.Property(e => e.Codigo).HasMaxLength(100);
            entity.Property(e => e.Nombre).HasMaxLength(300);
            entity.Property(e => e.PrecioUnitario).HasColumnType("decimal(18, 2)");
        });

        modelBuilder.Entity<RepuestosServicio>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Repuesto__3214EC0714D0EDB4");

            entity.ToTable("RepuestosServicio");

            entity.Property(e => e.Observacion).HasMaxLength(500);
            entity.Property(e => e.PrecioUnitario).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.Repuesto).WithMany(p => p.RepuestosServicios)
                .HasForeignKey(d => d.RepuestoId)
                .HasConstraintName("FK__Repuestos__Repue__4CA06362");

            entity.HasOne(d => d.Servicio).WithMany(p => p.RepuestosServicios)
                .HasForeignKey(d => d.ServicioId)
                .HasConstraintName("FK__Repuestos__Servi__4BAC3F29");
        });

        modelBuilder.Entity<Servicio>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Servicio__3214EC07FF9E0633");

            entity.Property(e => e.AlertPresupuesto).HasDefaultValue(false);
            entity.Property(e => e.Estado).HasMaxLength(50);
            entity.Property(e => e.Observaciones).HasMaxLength(1000);
            entity.Property(e => e.PresupuestoTope).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.Cliente).WithMany(p => p.Servicios)
                .HasForeignKey(d => d.ClienteId)
                .HasConstraintName("FK__Servicios__Clien__403A8C7D");

            entity.HasOne(d => d.Mecanico).WithMany(p => p.Servicios)
                .HasForeignKey(d => d.MecanicoId)
                .HasConstraintName("FK__Servicios__Mecan__4222D4EF");

            entity.HasOne(d => d.Vehiculo).WithMany(p => p.Servicios)
                .HasForeignKey(d => d.VehiculoId)
                .HasConstraintName("FK__Servicios__Vehic__412EB0B6");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Usuarios__3214EC07996EE57D");

            entity.HasIndex(e => e.Username, "UQ__Usuarios__536C85E46EDB18F8").IsUnique();

            entity.Property(e => e.Disponible).HasDefaultValue(true);
            entity.Property(e => e.Nombre).HasMaxLength(200);
            entity.Property(e => e.Rol).HasMaxLength(50);
            entity.Property(e => e.Username).HasMaxLength(100);
        });

        modelBuilder.Entity<Vehiculo>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Vehiculo__3214EC07CDCCEB76");

            entity.Property(e => e.Marca).HasMaxLength(100);
            entity.Property(e => e.Modelo).HasMaxLength(100);
            entity.Property(e => e.Placa).HasMaxLength(20);

            entity.HasOne(d => d.Cliente).WithMany(p => p.Vehiculos)
                .HasForeignKey(d => d.ClienteId)
                .HasConstraintName("FK__Vehiculos__Clien__398D8EEE");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
