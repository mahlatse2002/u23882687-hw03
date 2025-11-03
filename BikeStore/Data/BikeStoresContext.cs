using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;
using BikeStore.Web.Data.Models.Production;
using BikeStore.Web.Data.Models.Sales;

namespace BikeStore.Web.Data
{
    /// <summary>
    /// EF6 DbContext equivalent of your EF Core context.
    /// Requires the EntityFramework (6.x) NuGet package.
    /// </summary>
    public class BikeStoresContext : DbContext
    {
        // Uses the <connectionStrings> name in Web.config
        public BikeStoresContext() : base("name=BikeStoresConnection")
        {
            // Disable initializer if DB is pre-existing
            Database.SetInitializer<BikeStoresContext>(null);
        }

        // --- DbSets ---
        public virtual DbSet<Brand> Brands { get; set; }
        public virtual DbSet<Category> Categories { get; set; }
        public virtual DbSet<Product> Products { get; set; }
        public virtual DbSet<Customer> Customers { get; set; }
        public virtual DbSet<Store> Stores { get; set; }
        public virtual DbSet<Staff> Staffs { get; set; }
        public virtual DbSet<Order> Orders { get; set; }
        public virtual DbSet<OrderItem> OrderItems { get; set; }
        public virtual DbSet<Stock> Stocks { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Conventions.Remove<PluralizingTableNameConvention>();

            // --- production.brands ---
            modelBuilder.Entity<Brand>()
                .ToTable("brands", schemaName: "production")
                .HasKey(b => b.BrandId);
            modelBuilder.Entity<Brand>().Property(p => p.BrandId).HasColumnName("brand_id");
            modelBuilder.Entity<Brand>().Property(p => p.BrandName).HasColumnName("brand_name");

            // --- production.categories ---
            modelBuilder.Entity<Category>()
                .ToTable("categories", schemaName: "production")
                .HasKey(c => c.CategoryId);
            modelBuilder.Entity<Category>().Property(p => p.CategoryId).HasColumnName("category_id");
            modelBuilder.Entity<Category>().Property(p => p.CategoryName).HasColumnName("category_name");

            // --- production.products ---
            modelBuilder.Entity<Product>()
                .ToTable("products", schemaName: "production")
                .HasKey(p => p.ProductId);
            modelBuilder.Entity<Product>().Property(p => p.ProductId).HasColumnName("product_id");
            modelBuilder.Entity<Product>().Property(p => p.ProductName).HasColumnName("product_name");
            modelBuilder.Entity<Product>().Property(p => p.BrandId).HasColumnName("brand_id");
            modelBuilder.Entity<Product>().Property(p => p.CategoryId).HasColumnName("category_id");
            modelBuilder.Entity<Product>().Property(p => p.ModelYear).HasColumnName("model_year");
            modelBuilder.Entity<Product>().Property(p => p.ListPrice).HasColumnName("list_price");

            modelBuilder.Entity<Product>()
                .HasRequired(p => p.Brand)
                .WithMany(b => b.Products)
                .HasForeignKey(p => p.BrandId);

            modelBuilder.Entity<Product>()
                .HasRequired(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId);

            // --- sales.customers ---
            modelBuilder.Entity<Customer>()
                .ToTable("customers", schemaName: "sales")
                .HasKey(c => c.CustomerId);
            modelBuilder.Entity<Customer>().Property(p => p.CustomerId).HasColumnName("customer_id");
            modelBuilder.Entity<Customer>().Property(p => p.FirstName).HasColumnName("first_name");
            modelBuilder.Entity<Customer>().Property(p => p.LastName).HasColumnName("last_name");
            modelBuilder.Entity<Customer>().Property(p => p.Phone).HasColumnName("phone");
            modelBuilder.Entity<Customer>().Property(p => p.Email).HasColumnName("email");
            modelBuilder.Entity<Customer>().Property(p => p.Street).HasColumnName("street");
            modelBuilder.Entity<Customer>().Property(p => p.City).HasColumnName("city");
            modelBuilder.Entity<Customer>().Property(p => p.State).HasColumnName("state");
            modelBuilder.Entity<Customer>().Property(p => p.ZipCode).HasColumnName("zip_code");

            // --- sales.stores ---
            modelBuilder.Entity<Store>()
                .ToTable("stores", schemaName: "sales")
                .HasKey(s => s.StoreId);
            modelBuilder.Entity<Store>().Property(p => p.StoreId).HasColumnName("store_id");
            modelBuilder.Entity<Store>().Property(p => p.StoreName).HasColumnName("store_name");
            modelBuilder.Entity<Store>().Property(p => p.Phone).HasColumnName("phone");
            modelBuilder.Entity<Store>().Property(p => p.Email).HasColumnName("email");
            modelBuilder.Entity<Store>().Property(p => p.Street).HasColumnName("street");
            modelBuilder.Entity<Store>().Property(p => p.City).HasColumnName("city");
            modelBuilder.Entity<Store>().Property(p => p.State).HasColumnName("state");
            modelBuilder.Entity<Store>().Property(p => p.ZipCode).HasColumnName("zip_code");

            // --- sales.staffs ---
            modelBuilder.Entity<Staff>()
                .ToTable("staffs", schemaName: "sales")
                .HasKey(s => s.StaffId);
            modelBuilder.Entity<Staff>().Property(p => p.StaffId).HasColumnName("staff_id");
            modelBuilder.Entity<Staff>().Property(p => p.FirstName).HasColumnName("first_name");
            modelBuilder.Entity<Staff>().Property(p => p.LastName).HasColumnName("last_name");
            modelBuilder.Entity<Staff>().Property(p => p.Email).HasColumnName("email");
            modelBuilder.Entity<Staff>().Property(p => p.Phone).HasColumnName("phone");
            modelBuilder.Entity<Staff>().Property(p => p.Active).HasColumnName("active");
            modelBuilder.Entity<Staff>().Property(p => p.StoreId).HasColumnName("store_id");
            modelBuilder.Entity<Staff>().Property(p => p.ManagerId).HasColumnName("manager_id");

            modelBuilder.Entity<Staff>()
                .HasRequired(s => s.Store)
                .WithMany(st => st.Staffs)
                .HasForeignKey(s => s.StoreId);

            modelBuilder.Entity<Staff>()
                .HasOptional(s => s.Manager)              // assuming ManagerId is nullable
                .WithMany(m => m.Subordinates)
                .HasForeignKey(s => s.ManagerId)
                .WillCascadeOnDelete(false);              // EF6 equivalent of NoAction

            // --- sales.orders ---
            modelBuilder.Entity<Order>()
                .ToTable("orders", schemaName: "sales")
                .HasKey(o => o.OrderId);
            modelBuilder.Entity<Order>().Property(p => p.OrderId).HasColumnName("order_id");
            modelBuilder.Entity<Order>().Property(p => p.CustomerId).HasColumnName("customer_id");
            modelBuilder.Entity<Order>().Property(p => p.OrderStatus).HasColumnName("order_status");
            modelBuilder.Entity<Order>().Property(p => p.OrderDate).HasColumnName("order_date");
            modelBuilder.Entity<Order>().Property(p => p.RequiredDate).HasColumnName("required_date");
            modelBuilder.Entity<Order>().Property(p => p.ShippedDate).HasColumnName("shipped_date");
            modelBuilder.Entity<Order>().Property(p => p.StoreId).HasColumnName("store_id");
            modelBuilder.Entity<Order>().Property(p => p.StaffId).HasColumnName("staff_id");

            modelBuilder.Entity<Order>()
                .HasRequired(o => o.Customer)
                .WithMany(c => c.Orders)
                .HasForeignKey(o => o.CustomerId);

            modelBuilder.Entity<Order>()
                .HasRequired(o => o.Store)
                .WithMany(s => s.Orders)
                .HasForeignKey(o => o.StoreId);

            modelBuilder.Entity<Order>()
                .HasRequired(o => o.Staff)
                .WithMany(s => s.Orders)
                .HasForeignKey(o => o.StaffId);

            // --- sales.order_items ---
            modelBuilder.Entity<OrderItem>()
                .ToTable("order_items", schemaName: "sales")
                .HasKey(oi => new { oi.OrderId, oi.ItemId });
            modelBuilder.Entity<OrderItem>().Property(p => p.OrderId).HasColumnName("order_id");
            modelBuilder.Entity<OrderItem>().Property(p => p.ItemId).HasColumnName("item_id");
            modelBuilder.Entity<OrderItem>().Property(p => p.ProductId).HasColumnName("product_id");
            modelBuilder.Entity<OrderItem>().Property(p => p.Quantity).HasColumnName("quantity");
            modelBuilder.Entity<OrderItem>().Property(p => p.ListPrice).HasColumnName("list_price");
            modelBuilder.Entity<OrderItem>().Property(p => p.Discount).HasColumnName("discount");

            modelBuilder.Entity<OrderItem>()
                .HasRequired(oi => oi.Order)
                .WithMany(o => o.Items)
                .HasForeignKey(oi => oi.OrderId);

            modelBuilder.Entity<OrderItem>()
                .HasRequired(oi => oi.Product)
                .WithMany(p => p.OrderItems)
                .HasForeignKey(oi => oi.ProductId);

            // --- production.stocks ---
            modelBuilder.Entity<Stock>()
                .ToTable("stocks", schemaName: "production")
                .HasKey(s => new { s.StoreId, s.ProductId });
            modelBuilder.Entity<Stock>().Property(p => p.StoreId).HasColumnName("store_id");
            modelBuilder.Entity<Stock>().Property(p => p.ProductId).HasColumnName("product_id");
            modelBuilder.Entity<Stock>().Property(p => p.Quantity).HasColumnName("quantity");

            modelBuilder.Entity<Stock>()
                .HasRequired(s => s.Store)
                .WithMany(st => st.Stocks)
                .HasForeignKey(s => s.StoreId);

            modelBuilder.Entity<Stock>()
                .HasRequired(s => s.Product)
                .WithMany(p => p.Stocks)
                .HasForeignKey(s => s.ProductId);
        }
    }
}
