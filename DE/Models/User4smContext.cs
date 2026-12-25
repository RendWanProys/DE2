using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace DE.Models;

public partial class User4smContext : DbContext
{
    public User4smContext()
    {
    }

    public User4smContext(DbContextOptions<User4smContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<PointTable> PointTables { get; set; }

    public virtual DbSet<Tovar> Tovars { get; set; }

    public virtual DbSet<UserTable> UserTables { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=teacherpc; Database=user4sm; User=user4; Password=user4; TrustServerCertificate=true");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Order>(entity =>
        {
            entity.ToTable("Order");

            entity.Property(e => e.Orderid).ValueGeneratedNever();
            entity.Property(e => e.Article).HasMaxLength(10);
            entity.Property(e => e.Code).HasMaxLength(10);
            entity.Property(e => e.Login).HasMaxLength(50);
            entity.Property(e => e.Status).HasMaxLength(20);

            entity.HasOne(d => d.ArticleNavigation).WithMany(p => p.Orders)
                .HasForeignKey(d => d.Article)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Order_Tovar");

            entity.HasOne(d => d.LoginNavigation).WithMany(p => p.Orders)
                .HasForeignKey(d => d.Login)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Order_UserTable");

            entity.HasOne(d => d.OrderpointNavigation).WithMany(p => p.Orders)
                .HasForeignKey(d => d.Orderpoint)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Order_PointTable");
        });

        modelBuilder.Entity<PointTable>(entity =>
        {
            entity.HasKey(e => e.Orderpoint);

            entity.ToTable("PointTable");

            entity.Property(e => e.Orderpoint).ValueGeneratedNever();
            entity.Property(e => e.Addres).HasMaxLength(50);
        });

        modelBuilder.Entity<Tovar>(entity =>
        {
            entity.HasKey(e => e.Article);

            entity.ToTable("Tovar");

            entity.Property(e => e.Article).HasMaxLength(10);
            entity.Property(e => e.Category).HasMaxLength(50);
            entity.Property(e => e.Descriptoin).HasMaxLength(200);
            entity.Property(e => e.Manufacturer).HasMaxLength(50);
            entity.Property(e => e.Photo).HasMaxLength(50);
            entity.Property(e => e.Supplier).HasMaxLength(50);
            entity.Property(e => e.TovarrName).HasMaxLength(50);
            entity.Property(e => e.Unit).HasMaxLength(10);
        });

        modelBuilder.Entity<UserTable>(entity =>
        {
            entity.HasKey(e => e.Login).HasName("PK_UserTable_1");

            entity.ToTable("UserTable");

            entity.Property(e => e.Login).HasMaxLength(50);
            entity.Property(e => e.Fullname).HasMaxLength(50);
            entity.Property(e => e.Role).HasMaxLength(50);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
