using System;
using Microsoft.EntityFrameworkCore;

namespace DbModel.demoDb;

public partial class _demoContext : DbContext
{
    public _demoContext() { }

    public _demoContext(DbContextOptions<_demoContext> options) : base(options) { }

    public virtual DbSet<Calzado> Calzado { get; set; }
    public virtual DbSet<CalzadoTipo> CalzadoTipo { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseMySql("name=demoDb", Microsoft.EntityFrameworkCore.ServerVersion.Parse("8.0.45-mysql"));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_0900_ai_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Calzado>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");
            entity.Property(e => e.DateCreated).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.DateUpdate).ValueGeneratedOnAddOrUpdate();
            entity.HasOne(d => d.IdTipoNavigation).WithMany(p => p.Calzado)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_calzado_tipo");
        });

        modelBuilder.Entity<CalzadoTipo>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");
            entity.Property(e => e.DateCreated).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.DateUpdate).ValueGeneratedOnAddOrUpdate();
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}