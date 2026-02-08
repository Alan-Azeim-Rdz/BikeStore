using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace BikeStore.Models;

public partial class TestHtmlContext : DbContext
{
    public TestHtmlContext()
    {
    }

    public TestHtmlContext(DbContextOptions<TestHtmlContext> options)
        : base(options)
    {
    }

    public virtual DbSet<ProductionBrand> ProductionBrands { get; set; }

    public virtual DbSet<ProductionCategory> ProductionCategories { get; set; }

    public virtual DbSet<ProductionProduct> ProductionProducts { get; set; }

    public virtual DbSet<ProductionStock> ProductionStocks { get; set; }

    public virtual DbSet<SalesCustomer> SalesCustomers { get; set; }

    public virtual DbSet<SalesOrder> SalesOrders { get; set; }

    public virtual DbSet<SalesOrderItem> SalesOrderItems { get; set; }

    public virtual DbSet<SalesStaff> SalesStaffs { get; set; }

    public virtual DbSet<SalesStore> SalesStores { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=localhost\\SQLEXPRESS;Database=TEST_HTML;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ProductionBrand>(entity =>
        {
            entity.HasKey(e => e.BrandId).HasName("PK__producti__5E5A8E276B12FAE5");

            entity.ToTable("production.brands");

            entity.Property(e => e.BrandId).HasColumnName("brand_id");
            entity.Property(e => e.BrandName)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("brand_name");
        });

        modelBuilder.Entity<ProductionCategory>(entity =>
        {
            entity.HasKey(e => e.CategoryId).HasName("PK__producti__D54EE9B44D803B67");

            entity.ToTable("production.categories");

            entity.Property(e => e.CategoryId).HasColumnName("category_id");
            entity.Property(e => e.CategoryName)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("category_name");
        });

        modelBuilder.Entity<ProductionProduct>(entity =>
        {
            entity.HasKey(e => e.ProductId).HasName("PK__producti__47027DF5E7BAAF15");

            entity.ToTable("production.products");

            entity.Property(e => e.ProductId).HasColumnName("product_id");
            entity.Property(e => e.BrandId).HasColumnName("brand_id");
            entity.Property(e => e.CategoryId).HasColumnName("category_id");
            entity.Property(e => e.ListPrice)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("list_price");
            entity.Property(e => e.ModelYear).HasColumnName("model_year");
            entity.Property(e => e.ProductName)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("product_name");

            entity.HasOne(d => d.Brand).WithMany(p => p.ProductionProducts)
                .HasForeignKey(d => d.BrandId)
                .HasConstraintName("FK__productio__brand__59FA5E80");

            entity.HasOne(d => d.Category).WithMany(p => p.ProductionProducts)
                .HasForeignKey(d => d.CategoryId)
                .HasConstraintName("FK__productio__categ__59063A47");
        });

        modelBuilder.Entity<ProductionStock>(entity =>
        {
            entity.HasKey(e => new { e.StoreId, e.ProductId }).HasName("PK__producti__E68284D31E48E27B");

            entity.ToTable("production.stocks");

            entity.Property(e => e.StoreId).HasColumnName("store_id");
            entity.Property(e => e.ProductId).HasColumnName("product_id");
            entity.Property(e => e.Quantity).HasColumnName("quantity");

            entity.HasOne(d => d.Product).WithMany(p => p.ProductionStocks)
                .HasForeignKey(d => d.ProductId)
                .HasConstraintName("FK__productio__produ__693CA210");

            entity.HasOne(d => d.Store).WithMany(p => p.ProductionStocks)
                .HasForeignKey(d => d.StoreId)
                .HasConstraintName("FK__productio__store__68487DD7");
        });

        modelBuilder.Entity<SalesCustomer>(entity =>
        {
            entity.HasKey(e => e.CustomerId).HasName("PK__sales.cu__CD65CB85B10C5BBC");

            entity.ToTable("sales.customers");

            entity.Property(e => e.CustomerId).HasColumnName("customer_id");
            entity.Property(e => e.City)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("city");
            entity.Property(e => e.Email)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("email");
            entity.Property(e => e.FirstName)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("first_name");
            entity.Property(e => e.LastName)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("last_name");
            entity.Property(e => e.Phone)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("phone");
            entity.Property(e => e.State)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("state");
            entity.Property(e => e.Street)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("street");
            entity.Property(e => e.ZipCode)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("zip_code");
        });

        modelBuilder.Entity<SalesOrder>(entity =>
        {
            entity.HasKey(e => e.OrderId).HasName("PK__sales.or__46596229BDCBDE4B");

            entity.ToTable("sales.orders");

            entity.Property(e => e.OrderId).HasColumnName("order_id");
            entity.Property(e => e.CustomerId).HasColumnName("customer_id");
            entity.Property(e => e.OrderDate).HasColumnName("order_date");
            entity.Property(e => e.OrderStatus).HasColumnName("order_status");
            entity.Property(e => e.RequiredDate).HasColumnName("required_date");
            entity.Property(e => e.ShippedDate).HasColumnName("shipped_date");
            entity.Property(e => e.StaffId).HasColumnName("staff_id");
            entity.Property(e => e.StoreId).HasColumnName("store_id");

            entity.HasOne(d => d.Customer).WithMany(p => p.SalesOrders)
                .HasForeignKey(d => d.CustomerId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK__sales.ord__custo__5EBF139D");

            entity.HasOne(d => d.Staff).WithMany(p => p.SalesOrders)
                .HasForeignKey(d => d.StaffId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__sales.ord__staff__60A75C0F");

            entity.HasOne(d => d.Store).WithMany(p => p.SalesOrders)
                .HasForeignKey(d => d.StoreId)
                .HasConstraintName("FK__sales.ord__store__5FB337D6");
        });

        modelBuilder.Entity<SalesOrderItem>(entity =>
        {
            entity.HasKey(e => new { e.OrderId, e.ItemId }).HasName("PK__sales.or__837942D4090C0746");

            entity.ToTable("sales.order_items");

            entity.Property(e => e.OrderId).HasColumnName("order_id");
            entity.Property(e => e.ItemId).HasColumnName("item_id");
            entity.Property(e => e.Discount)
                .HasColumnType("decimal(4, 2)")
                .HasColumnName("discount");
            entity.Property(e => e.ListPrice)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("list_price");
            entity.Property(e => e.ProductId).HasColumnName("product_id");
            entity.Property(e => e.Quantity).HasColumnName("quantity");

            entity.HasOne(d => d.Order).WithMany(p => p.SalesOrderItems)
                .HasForeignKey(d => d.OrderId)
                .HasConstraintName("FK__sales.ord__order__6477ECF3");

            entity.HasOne(d => d.Product).WithMany(p => p.SalesOrderItems)
                .HasForeignKey(d => d.ProductId)
                .HasConstraintName("FK__sales.ord__produ__656C112C");
        });

        modelBuilder.Entity<SalesStaff>(entity =>
        {
            entity.HasKey(e => e.StaffId).HasName("PK__sales.st__1963DD9C1C562409");

            entity.ToTable("sales.staffs");

            entity.HasIndex(e => e.Email, "UQ__sales.st__AB6E6164360D5D91").IsUnique();

            entity.Property(e => e.StaffId).HasColumnName("staff_id");
            entity.Property(e => e.Active).HasColumnName("active");
            entity.Property(e => e.Email)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("email");
            entity.Property(e => e.FirstName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("first_name");
            entity.Property(e => e.LastName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("last_name");
            entity.Property(e => e.ManagerId).HasColumnName("manager_id");
            entity.Property(e => e.Phone)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("phone");
            entity.Property(e => e.StoreId).HasColumnName("store_id");

            entity.HasOne(d => d.Manager).WithMany(p => p.InverseManager)
                .HasForeignKey(d => d.ManagerId)
                .HasConstraintName("FK__sales.sta__manag__52593CB8");

            entity.HasOne(d => d.Store).WithMany(p => p.SalesStaffs)
                .HasForeignKey(d => d.StoreId)
                .HasConstraintName("FK__sales.sta__store__5165187F");
        });

        modelBuilder.Entity<SalesStore>(entity =>
        {
            entity.HasKey(e => e.StoreId).HasName("PK__sales.st__A2F2A30C792422C6");

            entity.ToTable("sales.stores");

            entity.Property(e => e.StoreId).HasColumnName("store_id");
            entity.Property(e => e.City)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("city");
            entity.Property(e => e.Email)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("email");
            entity.Property(e => e.Phone)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("phone");
            entity.Property(e => e.State)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("state");
            entity.Property(e => e.StoreName)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("store_name");
            entity.Property(e => e.Street)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("street");
            entity.Property(e => e.ZipCode)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("zip_code");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
