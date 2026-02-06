using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace FlyWay.API.Models;

public partial class LicentaDbContext : DbContext
{
    public LicentaDbContext()
    {
    }

    public LicentaDbContext(DbContextOptions<LicentaDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<ArhivaMiscari> ArhivaMiscaris { get; set; }

    public virtual DbSet<Colet> Colets { get; set; }

    public virtual DbSet<Miscari> Miscaris { get; set; }

    public virtual DbSet<TipMiscare> TipMiscares { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseMySQL("server=127.0.0.1;user=root;database=licenta;port=3310;password=RestarT11;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ArhivaMiscari>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("arhiva_miscari");

            entity.HasIndex(e => e.Awb, "AWB_index");

            entity.HasIndex(e => e.Id, "id_UNIQUE").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Awb).HasColumnName("AWB");
            entity.Property(e => e.DataOra)
                .HasColumnType("datetime")
                .HasColumnName("data_ora");
            entity.Property(e => e.IdEfectuator)
                .HasMaxLength(45)
                .HasColumnName("id_efectuator");
            entity.Property(e => e.IdMiscare).HasColumnName("id_miscare");
        });

        modelBuilder.Entity<Colet>(entity =>
        {
            entity.HasKey(e => e.Awb).HasName("PRIMARY");

            entity.ToTable("colet");

            entity.HasIndex(e => e.Awb, "username_UNIQUE").IsUnique();

            entity.HasIndex(e => e.IdCurier, "username_idx");

            entity.Property(e => e.Awb).HasColumnName("AWB");
            entity.Property(e => e.Descriere)
                .HasMaxLength(45)
                .HasColumnName("descriere");
            entity.Property(e => e.DestinatarAdresa)
                .HasMaxLength(45)
                .HasColumnName("destinatar_adresa");
            entity.Property(e => e.DestinatarCnp)
                .HasMaxLength(45)
                .HasColumnName("destinatar_cnp");
            entity.Property(e => e.DestinatarNume)
                .HasMaxLength(45)
                .HasColumnName("destinatar_nume");
            entity.Property(e => e.DestinatarTelefon)
                .HasMaxLength(45)
                .HasColumnName("destinatar_telefon");
            entity.Property(e => e.ExpeditorAdresa)
                .HasMaxLength(45)
                .HasColumnName("expeditor_adresa");
            entity.Property(e => e.ExpeditorCnp)
                .HasMaxLength(45)
                .HasColumnName("expeditor_cnp");
            entity.Property(e => e.ExpeditorNume)
                .HasMaxLength(45)
                .HasColumnName("expeditor_nume");
            entity.Property(e => e.ExpeditorTelefon)
                .HasMaxLength(45)
                .HasColumnName("expeditor_telefon");
            entity.Property(e => e.Fragil).HasColumnName("fragil");
            entity.Property(e => e.Greutate)
                .HasPrecision(10)
                .HasColumnName("greutate");
            entity.Property(e => e.IdCurier)
                .HasMaxLength(45)
                .HasColumnName("id_curier");
            entity.Property(e => e.Pret)
                .HasPrecision(10)
                .HasColumnName("pret");
            entity.Property(e => e.Status).HasColumnName("status");

            entity.HasOne(d => d.IdCurierNavigation).WithMany(p => p.Colets)
                .HasForeignKey(d => d.IdCurier)
                .HasConstraintName("username");
        });

        modelBuilder.Entity<Miscari>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("miscari");

            entity.HasIndex(e => e.Awb, "AWB_idx");

            entity.HasIndex(e => e.Id, "id_UNIQUE").IsUnique();

            entity.HasIndex(e => e.IdCurier, "id_curier_idx");

            entity.HasIndex(e => e.IdTipMiscare, "id_tip_miscare_idx");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Awb).HasColumnName("AWB");
            entity.Property(e => e.DataOra)
                .HasColumnType("datetime")
                .HasColumnName("data_ora");
            entity.Property(e => e.IdCurier)
                .HasMaxLength(45)
                .HasColumnName("id_curier");
            entity.Property(e => e.IdTipMiscare).HasColumnName("id_tip_miscare");

            entity.HasOne(d => d.AwbNavigation).WithMany(p => p.Miscaris)
                .HasForeignKey(d => d.Awb)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("AWB");

            entity.HasOne(d => d.IdCurierNavigation).WithMany(p => p.Miscaris)
                .HasForeignKey(d => d.IdCurier)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("id_curier");

            entity.HasOne(d => d.IdTipMiscareNavigation).WithMany(p => p.Miscaris)
                .HasForeignKey(d => d.IdTipMiscare)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("id_tip_miscare");
        });

        modelBuilder.Entity<TipMiscare>(entity =>
        {
            entity.HasKey(e => e.IdTipMiscare).HasName("PRIMARY");

            entity.ToTable("tip_miscare");

            entity.HasIndex(e => e.IdTipMiscare, "id_tip_miscare_UNIQUE").IsUnique();

            entity.Property(e => e.IdTipMiscare).HasColumnName("id_tip_miscare");
            entity.Property(e => e.Denumire)
                .HasMaxLength(45)
                .HasColumnName("denumire");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Username).HasName("PRIMARY");

            entity.ToTable("user");

            entity.HasIndex(e => e.Username, "username_UNIQUE").IsUnique();

            entity.Property(e => e.Username)
                .HasMaxLength(45)
                .HasColumnName("username");
            entity.Property(e => e.IsActive)
                .HasDefaultValueSql("'1'")
                .HasColumnName("is_active");
            entity.Property(e => e.IsAdmin).HasColumnName("is_admin");
            entity.Property(e => e.Name)
                .HasMaxLength(45)
                .HasColumnName("name");
            entity.Property(e => e.Password)
                .HasMaxLength(45)
                .HasColumnName("password");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
