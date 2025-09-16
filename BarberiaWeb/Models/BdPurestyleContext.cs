using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using BarberiaWeb.Models;

namespace BarberiaWeb.Models;

public partial class BdPurestyleContext : DbContext
{
    public BdPurestyleContext()
    {
    }

    public BdPurestyleContext(DbContextOptions<BdPurestyleContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Sede> Sedes { get; set; }

    public virtual DbSet<Servicio> Servicios { get; set; }

    public virtual DbSet<TbBarbero> TbBarberos { get; set; }

    public virtual DbSet<TbDetalleReservarCita> TbDetalleReservarCitas { get; set; }

    public virtual DbSet<TbReservarCita> TbReservarCitas { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) { }
//#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
  //      => optionsBuilder.UseSqlServer("server=localhost;database=BD_PURESTYLE;User ID=sa;Password=sql;TrustServerCertificate=false;Encrypt=false;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Sede>(entity =>
        {
            entity.HasKey(e => e.IdSede).HasName("PK__SEDES__F5FFAE51A8F53F51");

            entity.ToTable("SEDES");

            entity.Property(e => e.IdSede).HasColumnName("ID_SEDE");
            entity.Property(e => e.NomSede)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("NOM_SEDE");
        });

        modelBuilder.Entity<Servicio>(entity =>
        {
            entity.HasKey(e => e.IdServicio).HasName("PK__SERVICIO__C8BDE0EBAC90CAF9");

            entity.ToTable("SERVICIOS");

            entity.Property(e => e.IdServicio).HasColumnName("ID_SERVICIO");
            entity.Property(e => e.NomServicio)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("NOM_SERVICIO");
            entity.Property(e => e.Precio)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("PRECIO");
        });

        modelBuilder.Entity<TbBarbero>(entity =>
        {
            entity.HasKey(e => e.IdBarb).HasName("PK__TB_BARBE__76105A4E129DF255");

            entity.ToTable("TB_BARBEROS");

            entity.Property(e => e.IdBarb).HasColumnName("ID_BARB");
            entity.Property(e => e.ApeBarb)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("APE_BARB");
            entity.Property(e => e.Contrasena)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("CONTRASENA");
            entity.Property(e => e.CorreoBarb)
                .HasMaxLength(80)
                .IsUnicode(false)
                .HasColumnName("CORREO_BARB");
            entity.Property(e => e.DniBarb)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("DNI_BARB");
            entity.Property(e => e.FechaContratacion)
                .HasDefaultValueSql("(CONVERT([date],getdate()))")
                .HasColumnType("date")
                .HasColumnName("FECHA_CONTRATACION");
            entity.Property(e => e.IdSede).HasColumnName("ID_SEDE");
            entity.Property(e => e.NombBarb)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("NOMB_BARB");
            entity.Property(e => e.SalarioBarb)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("SALARIO_BARB");
            entity.Property(e => e.TelefoBarb)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TELEFO_BARB");

            entity.HasOne(d => d.IdSedeNavigation).WithMany(p => p.TbBarberos)
                .HasForeignKey(d => d.IdSede)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__TB_BARBER__ID_SE__3A81B327");
        });

        modelBuilder.Entity<TbDetalleReservarCita>(entity =>
        {
            entity.HasKey(e => e.IdDetalle).HasName("PK__TB_DETAL__B4F46A57DA9EDBC7");

            entity.ToTable("TB_DETALLE_RESERVAR_CITAS");

            entity.Property(e => e.IdDetalle).HasColumnName("ID_DETALLE");
            entity.Property(e => e.Cantidad)
                .HasDefaultValueSql("((1))")
                .HasColumnName("CANTIDAD");
            entity.Property(e => e.IdCita).HasColumnName("ID_CITA");
            entity.Property(e => e.IdServicio).HasColumnName("ID_SERVICIO");
            entity.Property(e => e.Precio)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("PRECIO");

            entity.HasOne(d => d.IdCitaNavigation).WithMany(p => p.TbDetalleReservarCita)
                .HasForeignKey(d => d.IdCita)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__TB_DETALL__ID_CI__44FF419A");

            entity.HasOne(d => d.IdServicioNavigation).WithMany(p => p.TbDetalleReservarCita)
                .HasForeignKey(d => d.IdServicio)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__TB_DETALL__ID_SE__45F365D3");
        });

        modelBuilder.Entity<TbReservarCita>(entity =>
        {
            entity.HasKey(e => e.IdCita).HasName("PK__TB_RESER__6416F2F0A9F9ABAD");

            entity.ToTable("TB_RESERVAR_CITAS");

            entity.Property(e => e.IdCita).HasColumnName("ID_CITA");
            entity.Property(e => e.ApeCliente)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("APE_CLIENTE");
            entity.Property(e => e.DniCliente)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("DNI_CLIENTE");
            entity.Property(e => e.EstadoCita)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValueSql("('Abierto')")
                .HasColumnName("ESTADO_CITA");
            entity.Property(e => e.FechaHora)
                .HasColumnType("datetime")
                .HasColumnName("FECHA_HORA");
            entity.Property(e => e.IdBarbero).HasColumnName("ID_BARBERO");
            entity.Property(e => e.IdSede).HasColumnName("ID_SEDE");
            entity.Property(e => e.NombCliente)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("NOMB_CLIENTE");
            entity.Property(e => e.TelCliente)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TEL_CLIENTE");

            entity.HasOne(d => d.IdBarberoNavigation).WithMany(p => p.TbReservarCita)
                .HasForeignKey(d => d.IdBarbero)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__TB_RESERV__ID_BA__403A8C7D");

            entity.HasOne(d => d.IdSedeNavigation).WithMany(p => p.TbReservarCita)
                .HasForeignKey(d => d.IdSede)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__TB_RESERV__ID_SE__412EB0B6");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);

    public DbSet<BarberiaWeb.Models.DetalleServicio> DetalleServicio { get; set; } = default!;

    public DbSet<BarberiaWeb.Models.Login> Login { get; set; } = default!;
}
