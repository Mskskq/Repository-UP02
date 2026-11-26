using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace BookShop.Models;

public partial class BookShopContext : DbContext
{
    public BookShopContext()
    {
    }

    public BookShopContext(DbContextOptions<BookShopContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Adre> Adres { get; set; }

    public virtual DbSet<Category> Categorys { get; set; }

    public virtual DbSet<City> Citys { get; set; }

    public virtual DbSet<Manufacturer> Manufacturers { get; set; }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<OrderSupplier> OrderSuppliers { get; set; }

    public virtual DbSet<OrderTovar> OrderTovars { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Status> Statuses { get; set; }

    public virtual DbSet<Street> Streets { get; set; }

    public virtual DbSet<Supplier> Suppliers { get; set; }

    public virtual DbSet<Tovar> Tovars { get; set; }

    public virtual DbSet<Unit> Units { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=BookShop;Username=postgres;Password=admin");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Adre>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Adres_pkey");

            entity.Property(e => e.MailHouse).HasMaxLength(100);
            entity.Property(e => e.NumberHouse).HasMaxLength(100);
            entity.Property(e => e.StreatId).HasColumnName("Streat_Id");

            entity.HasOne(d => d.Streat).WithMany(p => p.Adres)
                .HasForeignKey(d => d.StreatId)
                .HasConstraintName("Adres_Streat_Id_fkey");
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Categorys_pkey");

            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<City>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Citys_pkey");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<Manufacturer>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Manufacturers_pkey");

            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Orders_pkey");

            entity.Property(e => e.AdresId).HasColumnName("Adres_Id");
            entity.Property(e => e.CodeTovar).HasColumnName("Code_Tovar");
            entity.Property(e => e.DataDeleviry).HasColumnName("Data_Deleviry");
            entity.Property(e => e.DataOrder).HasColumnName("Data_Order");
            entity.Property(e => e.StatusId).HasColumnName("Status_Id");
            entity.Property(e => e.UserId).HasColumnName("User_Id");

            entity.HasOne(d => d.Adres).WithMany(p => p.Orders)
                .HasForeignKey(d => d.AdresId)
                .HasConstraintName("Orders_Adres_Id_fkey");

            entity.HasOne(d => d.Status).WithMany(p => p.Orders)
                .HasForeignKey(d => d.StatusId)
                .HasConstraintName("Orders_Status_Id_fkey");

            entity.HasOne(d => d.User).WithMany(p => p.Orders)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("Orders_User_Id_fkey");
        });

        modelBuilder.Entity<OrderSupplier>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Order_Supplier_pkey");

            entity.ToTable("Order_Supplier");

            entity.Property(e => e.IdSupplier).HasColumnName("Id_Supplier");
            entity.Property(e => e.OrderId).HasColumnName("Order_Id");

            entity.HasOne(d => d.IdSupplierNavigation).WithMany(p => p.OrderSuppliers)
                .HasForeignKey(d => d.IdSupplier)
                .HasConstraintName("Order_Supplier_Id_Supplier_fkey");

            entity.HasOne(d => d.Order).WithMany(p => p.OrderSuppliers)
                .HasForeignKey(d => d.OrderId)
                .HasConstraintName("Order_Supplier_Order_Id_fkey");
        });

        modelBuilder.Entity<OrderTovar>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Order_Tovars_pkey");

            entity.ToTable("Order_Tovars");

            entity.Property(e => e.OrderId).HasColumnName("Order_Id");
            entity.Property(e => e.TovarId).HasColumnName("Tovar_Id");

            entity.HasOne(d => d.Order).WithMany(p => p.OrderTovars)
                .HasForeignKey(d => d.OrderId)
                .HasConstraintName("Order_Tovars_Order_Id_fkey");

            entity.HasOne(d => d.Tovar).WithMany(p => p.OrderTovars)
                .HasForeignKey(d => d.TovarId)
                .HasConstraintName("Order_Tovars_Tovar_Id_fkey");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Roles_pkey");

            entity.Property(e => e.Names).HasMaxLength(100);
        });

        modelBuilder.Entity<Status>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Status_pkey");

            entity.ToTable("Status");

            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<Street>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Streets_pkey");

            entity.Property(e => e.CityId).HasColumnName("City_Id");
            entity.Property(e => e.Name).HasMaxLength(100);

            entity.HasOne(d => d.City).WithMany(p => p.Streets)
                .HasForeignKey(d => d.CityId)
                .HasConstraintName("Streets_City_Id_fkey");
        });

        modelBuilder.Entity<Supplier>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Suppliers_pkey");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<Tovar>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Tovars_pkey");

            entity.Property(e => e.Article).HasMaxLength(100);
            entity.Property(e => e.CountInCtock).HasColumnName("Count_In_Ctock");
            entity.Property(e => e.IdCategory).HasColumnName("ID_Category");
            entity.Property(e => e.IdManufacturer).HasColumnName("ID_Manufacturer");
            entity.Property(e => e.IdUnit).HasColumnName("ID_Unit");
            entity.Property(e => e.Image).HasMaxLength(100);
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.Price).HasPrecision(10, 2);

            entity.HasOne(d => d.IdCategoryNavigation).WithMany(p => p.Tovars)
                .HasForeignKey(d => d.IdCategory)
                .HasConstraintName("Tovars_ID_Category_fkey");

            entity.HasOne(d => d.IdManufacturerNavigation).WithMany(p => p.Tovars)
                .HasForeignKey(d => d.IdManufacturer)
                .HasConstraintName("Tovars_ID_Manufacturer_fkey");

            entity.HasOne(d => d.IdUnitNavigation).WithMany(p => p.Tovars)
                .HasForeignKey(d => d.IdUnit)
                .HasConstraintName("Tovars_ID_Unit_fkey");
        });

        modelBuilder.Entity<Unit>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Units_pkey");

            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Users_pkey");

            entity.Property(e => e.Lastname).HasMaxLength(100);
            entity.Property(e => e.Login).HasMaxLength(100);
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Password).HasMaxLength(100);
            entity.Property(e => e.RolesId).HasColumnName("Roles_Id");
            entity.Property(e => e.Surname).HasMaxLength(100);

            entity.HasOne(d => d.Roles).WithMany(p => p.Users)
                .HasForeignKey(d => d.RolesId)
                .HasConstraintName("Users_Roles_Id_fkey");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
