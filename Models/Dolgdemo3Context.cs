using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace demo3.Models;

public partial class Dolgdemo3Context : DbContext
{
    public Dolgdemo3Context()
    {
    }

    public Dolgdemo3Context(DbContextOptions<Dolgdemo3Context> options)
        : base(options)
    {
    }

    public virtual DbSet<Заказ> Заказs { get; set; }

    public virtual DbSet<Пользователи> Пользователиs { get; set; }

    public virtual DbSet<Поставщик> Поставщикs { get; set; }

    public virtual DbSet<Производитель> Производительs { get; set; }

    public virtual DbSet<ПунктыВыдачи> ПунктыВыдачиs { get; set; }

    public virtual DbSet<РолиПользователей> РолиПользователейs { get; set; }

    public virtual DbSet<СоставЗаказа> СоставЗаказаs { get; set; }

    public virtual DbSet<ТипТовара> ТипТовараs { get; set; }

    public virtual DbSet<Товары> Товарыs { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=DBSrv\\gor2024;Database=dolgdemo3;Trusted_Connection=true; TrustServerCertificate=true;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Заказ>(entity =>
        {
            entity.Property(e => e.НомерЗаказа).ValueGeneratedNever();

            entity.HasOne(d => d.АдресПунктаВыдачиNavigation).WithMany(p => p.Заказs).HasConstraintName("FK_Заказ_ПунктыВыдачи");
        });
        modelBuilder.Entity<СоставЗаказа>()
        .HasKey(c => new { c.НомерЗаказа, c.АртикулЗаказа });
        modelBuilder.Entity<Пользователи>(entity =>
        {
            entity.Property(e => e.IdСотрудника).ValueGeneratedNever();

            entity.HasOne(d => d.РольСотрудникаNavigation).WithMany(p => p.Пользователиs).HasConstraintName("FK_Пользователи_РолиПользователей");
        });

        modelBuilder.Entity<Поставщик>(entity =>
        {
            entity.Property(e => e.IdПоставщика).ValueGeneratedNever();
        });

        modelBuilder.Entity<Производитель>(entity =>
        {
            entity.Property(e => e.IdПроизводителя).ValueGeneratedNever();
        });

        modelBuilder.Entity<ПунктыВыдачи>(entity =>
        {
            entity.Property(e => e.IdПунктаВыдачи).ValueGeneratedNever();
        });

        modelBuilder.Entity<РолиПользователей>(entity =>
        {
            entity.Property(e => e.IdРоли).ValueGeneratedNever();
        });

        modelBuilder.Entity<СоставЗаказа>(entity =>
        {
            entity.HasOne(d => d.АртикулЗаказаNavigation).WithMany().HasConstraintName("FK_СоставЗаказа_Товары");

            entity.HasOne(d => d.НомерЗаказаNavigation).WithMany()
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_СоставЗаказа_Заказ");
        });

        modelBuilder.Entity<ТипТовара>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();
        });

        modelBuilder.Entity<Товары>(entity =>
        {
            entity.HasOne(d => d.НаименованиеТовараNavigation).WithMany(p => p.Товарыs).HasConstraintName("FK_Товары_ТипТовара");

            entity.HasOne(d => d.ПоставщикNavigation).WithMany(p => p.Товарыs).HasConstraintName("FK_Товары_Поставщик");

            entity.HasOne(d => d.ПроизводительNavigation).WithMany(p => p.Товарыs).HasConstraintName("FK_Товары_Производитель");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
