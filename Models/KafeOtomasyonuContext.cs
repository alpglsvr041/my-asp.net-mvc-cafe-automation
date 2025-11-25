using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace _241103050_alparslan_gülsever.Models;

public partial class KafeOtomasyonuContext : DbContext
{
    public KafeOtomasyonuContext()
    {
    }

    public KafeOtomasyonuContext(DbContextOptions<KafeOtomasyonuContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Hesaplar> Hesaplars { get; set; }

    public virtual DbSet<Masalar> Masalars { get; set; }

    public virtual DbSet<Menuler> Menulers { get; set; }

    public virtual DbSet<Kullanicilar> Kullanicilars { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=DESKTOP-9SFQA3Q\\MSSQLSERVER01;Initial Catalog=KafeOtomasyonu;Integrated Security=True;Trust Server Certificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Hesaplar>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Hesaplar__3214EC0714AB771B");

            entity.ToTable("Hesaplar");

            entity.Property(e => e.ToplamTutar).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.Masa).WithMany(p => p.Hesaplars)
                .HasForeignKey(d => d.MasaId)
                .HasConstraintName("FK__Hesaplar__MasaId__3B75D760");
        });

        modelBuilder.Entity<Masalar>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Masalar__3214EC071276F2F0");

            entity.ToTable("Masalar");

            entity.Property(e => e.MasaAdi).HasMaxLength(50);
        });

        modelBuilder.Entity<Menuler>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Menuler__3214EC07E35F86A2");

            entity.ToTable("Menuler");

            entity.Property(e => e.Fiyat).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.UrunAdi).HasMaxLength(100);
        });

        modelBuilder.Entity<Kullanicilar>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.ToTable("Kullanicilar");
            entity.Property(e => e.KullaniciAdi).HasMaxLength(50);
            entity.Property(e => e.Sifre).HasMaxLength(100);
            entity.Property(e => e.Rol).HasMaxLength(20);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
