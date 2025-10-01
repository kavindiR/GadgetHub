using Microsoft.EntityFrameworkCore;
using GadgetHub.Api.Models;

namespace GadgetHub.Api.Data
{
    public class GadgetHubDbContext : DbContext
    {
        public GadgetHubDbContext(DbContextOptions<GadgetHubDbContext> options) : base(options)
        {
        }
        
        public DbSet<User> Users { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Quotation> Quotations { get; set; }
        public DbSet<QuotationItem> QuotationItems { get; set; }
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            // User Configuration
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.UserId);
                entity.HasIndex(e => e.Email).IsUnique();
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
            });
            
            // Product Configuration
            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasKey(e => e.ProductId);
                entity.HasIndex(e => e.SKU).IsUnique();
                entity.Property(e => e.Price).HasColumnType("decimal(18,2)");
                entity.Property(e => e.OriginalPrice).HasColumnType("decimal(18,2)");
                entity.Property(e => e.Rating).HasColumnType("decimal(3,2)");
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
            });
            
            // Order Configuration
            modelBuilder.Entity<Order>(entity =>
            {
                entity.HasKey(e => e.OrderId);
                entity.Property(e => e.TotalAmount).HasColumnType("decimal(18,2)");
                entity.Property(e => e.OrderDate).HasDefaultValueSql("GETUTCDATE()");
                
                entity.HasOne(e => e.User)
                    .WithMany(u => u.Orders)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.SetNull);
            });
            
            // OrderItem Configuration
            modelBuilder.Entity<OrderItem>(entity =>
            {
                entity.HasKey(e => e.OrderItemId);
                entity.Property(e => e.UnitPrice).HasColumnType("decimal(18,2)");
                entity.Property(e => e.TotalPrice).HasColumnType("decimal(18,2)");
                
                entity.HasOne(e => e.Order)
                    .WithMany(o => o.OrderItems)
                    .HasForeignKey(e => e.OrderId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
            
            // Quotation Configuration
            modelBuilder.Entity<Quotation>(entity =>
            {
                entity.HasKey(e => e.QuotationId);
                entity.Property(e => e.TotalPrice).HasColumnType("decimal(18,2)");
                entity.Property(e => e.QuotationDate).HasDefaultValueSql("GETUTCDATE()");
                
                entity.HasOne(e => e.Order)
                    .WithMany(o => o.Quotations)
                    .HasForeignKey(e => e.OrderId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
            
            // QuotationItem Configuration
            modelBuilder.Entity<QuotationItem>(entity =>
            {
                entity.HasKey(e => e.QuotationItemId);
                entity.Property(e => e.UnitPrice).HasColumnType("decimal(18,2)");
                entity.Property(e => e.TotalPrice).HasColumnType("decimal(18,2)");
                
                entity.HasOne(e => e.Quotation)
                    .WithMany(q => q.QuotationItems)
                    .HasForeignKey(e => e.QuotationId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
            
            // Seed Data (Optional)
            SeedData(modelBuilder);
        }
        
        private void SeedData(ModelBuilder modelBuilder)
        {
            // Base date for consistent seeding
            var baseDate = new DateTime(2024, 12, 1, 0, 0, 0, DateTimeKind.Utc);
            
            // Seed Products
            modelBuilder.Entity<Product>().HasData(
                new Product
                {
                    ProductId = 1,
                    Name = "iPhone 15 Pro Max 256GB",
                    Brand = "Apple",
                    Description = "Latest iPhone with titanium design, A17 Pro chip, and advanced camera system",
                    SKU = "IPHONE15-PRO-MAX-256",
                    Price = 485000,
                    OriginalPrice = 520000,
                    ImageUrl = "https://images.unsplash.com/photo-1592750475338-74b7b21085ab?w=400",
                    Category = "smartphones",
                    Rating = 4.8m,
                    ReviewCount = 245,
                    Stock = 12,
                    IsNew = true,
                    IsActive = true,
                    CreatedAt = baseDate
                },
                new Product
                {
                    ProductId = 2,
                    Name = "Samsung Galaxy S24 Ultra 512GB",
                    Brand = "Samsung",
                    Description = "Premium Android flagship with S Pen, 200MP camera, and AI features",
                    SKU = "GALAXY-S24-ULTRA-512",
                    Price = 425000,
                    OriginalPrice = 450000,
                    ImageUrl = "https://images.unsplash.com/photo-1610945265064-0e34e5519bbf?w=400",
                    Category = "smartphones",
                    Rating = 4.7m,
                    ReviewCount = 189,
                    Stock = 8,
                    IsNew = true,
                    IsActive = true,
                    CreatedAt = baseDate.AddDays(-1)
                },
                new Product
                {
                    ProductId = 3,
                    Name = "MacBook Pro 14-inch M3 Pro",
                    Brand = "Apple",
                    Description = "Professional laptop with M3 Pro chip, Liquid Retina XDR display",
                    SKU = "MACBOOK-PRO-14-M3",
                    Price = 675000,
                    OriginalPrice = 720000,
                    ImageUrl = "https://images.unsplash.com/photo-1541807084-5c52b6b3adef?w=400",
                    Category = "laptops",
                    Rating = 4.9m,
                    ReviewCount = 156,
                    Stock = 5,
                    IsNew = false,
                    IsActive = true,
                    CreatedAt = baseDate.AddDays(-30)
                },
                new Product
                {
                    ProductId = 4,
                    Name = "Dell XPS 13 Plus Intel i7",
                    Brand = "Dell",
                    Description = "Ultra-portable laptop with 13.4-inch InfinityEdge display and premium build",
                    SKU = "DELL-XPS-13-PLUS-I7",
                    Price = 385000,
                    OriginalPrice = 420000,
                    ImageUrl = "https://images.unsplash.com/photo-1496181133206-80ce9b88a853?w=400",
                    Category = "laptops",
                    Rating = 4.6m,
                    ReviewCount = 98,
                    Stock = 15,
                    IsNew = false,
                    IsActive = true,
                    CreatedAt = baseDate.AddDays(-45)
                },
                new Product
                {
                    ProductId = 5,
                    Name = "Sony WH-1000XM5 Headphones",
                    Brand = "Sony",
                    Description = "Industry-leading noise canceling wireless headphones with 30-hour battery",
                    SKU = "SONY-WH1000XM5",
                    Price = 85000,
                    OriginalPrice = 95000,
                    ImageUrl = "https://images.unsplash.com/photo-1505740420928-5e560c06d30e?w=400",
                    Category = "accessories",
                    Rating = 4.8m,
                    ReviewCount = 324,
                    Stock = 25,
                    IsNew = false,
                    IsActive = true,
                    CreatedAt = baseDate.AddDays(-60)
                },
                new Product
                {
                    ProductId = 6,
                    Name = "iPad Pro 12.9-inch M2 WiFi",
                    Brand = "Apple",
                    Description = "Most advanced iPad with M2 chip, Liquid Retina XDR display, and Apple Pencil support",
                    SKU = "IPAD-PRO-129-M2",
                    Price = 325000,
                    OriginalPrice = 350000,
                    ImageUrl = "https://images.unsplash.com/photo-1544244015-0df4b3ffc6b0?w=400",
                    Category = "accessories",
                    Rating = 4.7m,
                    ReviewCount = 167,
                    Stock = 18,
                    IsNew = true,
                    IsActive = true,
                    CreatedAt = baseDate.AddDays(-10)
                },
                new Product
                {
                    ProductId = 7,
                    Name = "HP Spectre x360 14-inch",
                    Brand = "HP",
                    Description = "2-in-1 convertible laptop with OLED display and premium aluminum design",
                    SKU = "HP-SPECTRE-X360-14",
                    Price = 295000,
                    OriginalPrice = 320000,
                    ImageUrl = "https://images.unsplash.com/photo-1588872657578-7efd1f1555ed?w=400",
                    Category = "laptops",
                    Rating = 4.5m,
                    ReviewCount = 87,
                    Stock = 10,
                    IsNew = false,
                    IsActive = true,
                    CreatedAt = baseDate.AddDays(-75)
                },
                new Product
                {
                    ProductId = 8,
                    Name = "Xiaomi 13T Pro 256GB",
                    Brand = "Xiaomi",
                    Description = "Flagship smartphone with Leica cameras, 120W fast charging, and premium design",
                    SKU = "XIAOMI-13T-PRO-256",
                    Price = 185000,
                    OriginalPrice = 210000,
                    ImageUrl = "https://images.unsplash.com/photo-1511707171634-5f897ff02aa9?w=400",
                    Category = "smartphones",
                    Rating = 4.6m,
                    ReviewCount = 203,
                    Stock = 22,
                    IsNew = true,
                    IsActive = true,
                    CreatedAt = baseDate.AddDays(-5)
                },
                new Product
                {
                    ProductId = 9,
                    Name = "Apple AirPods Pro 2nd Gen",
                    Brand = "Apple",
                    Description = "Active noise cancellation, spatial audio, and up to 6 hours of listening time",
                    SKU = "AIRPODS-PRO-2ND",
                    Price = 65000,
                    OriginalPrice = 72000,
                    ImageUrl = "https://images.unsplash.com/photo-1606220945770-b5b6c2c55bf1?w=400",
                    Category = "accessories",
                    Rating = 4.8m,
                    ReviewCount = 445,
                    Stock = 35,
                    IsNew = false,
                    IsActive = true,
                    CreatedAt = baseDate.AddDays(-90)
                },
                new Product
                {
                    ProductId = 10,
                    Name = "Samsung Galaxy Book3 Pro 360",
                    Brand = "Samsung",
                    Description = "2-in-1 laptop with AMOLED touchscreen, S Pen support, and Intel 13th gen processor",
                    SKU = "GALAXY-BOOK3-PRO-360",
                    Price = 425000,
                    OriginalPrice = 465000,
                    ImageUrl = "https://images.unsplash.com/photo-1525547719571-a2d4ac8945e2?w=400",
                    Category = "laptops",
                    Rating = 4.4m,
                    ReviewCount = 76,
                    Stock = 7,
                    IsNew = false,
                    IsActive = true,
                    CreatedAt = baseDate.AddDays(-50)
                },
                new Product
                {
                    ProductId = 11,
                    Name = "Gaming Mechanical Keyboard RGB",
                    Brand = "Dell",
                    Description = "Mechanical gaming keyboard with RGB backlighting and programmable keys",
                    SKU = "GAMING-KEYBOARD-RGB",
                    Price = 25000,
                    OriginalPrice = 28000,
                    ImageUrl = "https://images.unsplash.com/photo-1541140532154-b024d705b90a?w=400",
                    Category = "accessories",
                    Rating = 4.3m,
                    ReviewCount = 156,
                    Stock = 45,
                    IsNew = false,
                    IsActive = true,
                    CreatedAt = baseDate.AddDays(-120)
                },
                new Product
                {
                    ProductId = 12,
                    Name = "Wireless Mouse Pro",
                    Brand = "HP",
                    Description = "Ergonomic wireless mouse with precision tracking and long battery life",
                    SKU = "WIRELESS-MOUSE-PRO",
                    Price = 12000,
                    OriginalPrice = 15000,
                    ImageUrl = "https://images.unsplash.com/photo-1527864550417-7fd91fc51a46?w=400",
                    Category = "accessories",
                    Rating = 4.2m,
                    ReviewCount = 89,
                    Stock = 60,
                    IsNew = false,
                    IsActive = true,
                    CreatedAt = baseDate.AddDays(-100)
                }
            );
        }
    }
}
