using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace GadgetHub.Api.Migrations
{
    /// <inheritdoc />
    public partial class SeedProductData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "Brand", "Category", "CreatedAt", "Description", "ImageUrl", "IsActive", "IsNew", "Name", "OriginalPrice", "Price", "Rating", "ReviewCount", "SKU", "Stock", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, "Apple", "smartphones", new DateTime(2024, 12, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Latest iPhone with titanium design, A17 Pro chip, and advanced camera system", "https://images.unsplash.com/photo-1592750475338-74b7b21085ab?w=400", true, true, "iPhone 15 Pro Max 256GB", 520000m, 485000m, 4.8m, 245, "IPHONE15-PRO-MAX-256", 12, null },
                    { 2, "Samsung", "smartphones", new DateTime(2024, 11, 30, 0, 0, 0, 0, DateTimeKind.Utc), "Premium Android flagship with S Pen, 200MP camera, and AI features", "https://images.unsplash.com/photo-1610945265064-0e34e5519bbf?w=400", true, true, "Samsung Galaxy S24 Ultra 512GB", 450000m, 425000m, 4.7m, 189, "GALAXY-S24-ULTRA-512", 8, null },
                    { 3, "Apple", "laptops", new DateTime(2024, 11, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Professional laptop with M3 Pro chip, Liquid Retina XDR display", "https://images.unsplash.com/photo-1541807084-5c52b6b3adef?w=400", true, false, "MacBook Pro 14-inch M3 Pro", 720000m, 675000m, 4.9m, 156, "MACBOOK-PRO-14-M3", 5, null },
                    { 4, "Dell", "laptops", new DateTime(2024, 10, 17, 0, 0, 0, 0, DateTimeKind.Utc), "Ultra-portable laptop with 13.4-inch InfinityEdge display and premium build", "https://images.unsplash.com/photo-1496181133206-80ce9b88a853?w=400", true, false, "Dell XPS 13 Plus Intel i7", 420000m, 385000m, 4.6m, 98, "DELL-XPS-13-PLUS-I7", 15, null },
                    { 5, "Sony", "accessories", new DateTime(2024, 10, 2, 0, 0, 0, 0, DateTimeKind.Utc), "Industry-leading noise canceling wireless headphones with 30-hour battery", "https://images.unsplash.com/photo-1505740420928-5e560c06d30e?w=400", true, false, "Sony WH-1000XM5 Headphones", 95000m, 85000m, 4.8m, 324, "SONY-WH1000XM5", 25, null },
                    { 6, "Apple", "accessories", new DateTime(2024, 11, 21, 0, 0, 0, 0, DateTimeKind.Utc), "Most advanced iPad with M2 chip, Liquid Retina XDR display, and Apple Pencil support", "https://images.unsplash.com/photo-1544244015-0df4b3ffc6b0?w=400", true, true, "iPad Pro 12.9-inch M2 WiFi", 350000m, 325000m, 4.7m, 167, "IPAD-PRO-129-M2", 18, null },
                    { 7, "HP", "laptops", new DateTime(2024, 9, 17, 0, 0, 0, 0, DateTimeKind.Utc), "2-in-1 convertible laptop with OLED display and premium aluminum design", "https://images.unsplash.com/photo-1588872657578-7efd1f1555ed?w=400", true, false, "HP Spectre x360 14-inch", 320000m, 295000m, 4.5m, 87, "HP-SPECTRE-X360-14", 10, null },
                    { 8, "Xiaomi", "smartphones", new DateTime(2024, 11, 26, 0, 0, 0, 0, DateTimeKind.Utc), "Flagship smartphone with Leica cameras, 120W fast charging, and premium design", "https://images.unsplash.com/photo-1511707171634-5f897ff02aa9?w=400", true, true, "Xiaomi 13T Pro 256GB", 210000m, 185000m, 4.6m, 203, "XIAOMI-13T-PRO-256", 22, null },
                    { 9, "Apple", "accessories", new DateTime(2024, 9, 2, 0, 0, 0, 0, DateTimeKind.Utc), "Active noise cancellation, spatial audio, and up to 6 hours of listening time", "https://images.unsplash.com/photo-1606220945770-b5b6c2c55bf1?w=400", true, false, "Apple AirPods Pro 2nd Gen", 72000m, 65000m, 4.8m, 445, "AIRPODS-PRO-2ND", 35, null },
                    { 10, "Samsung", "laptops", new DateTime(2024, 10, 12, 0, 0, 0, 0, DateTimeKind.Utc), "2-in-1 laptop with AMOLED touchscreen, S Pen support, and Intel 13th gen processor", "https://images.unsplash.com/photo-1525547719571-a2d4ac8945e2?w=400", true, false, "Samsung Galaxy Book3 Pro 360", 465000m, 425000m, 4.4m, 76, "GALAXY-BOOK3-PRO-360", 7, null },
                    { 11, "Dell", "accessories", new DateTime(2024, 8, 3, 0, 0, 0, 0, DateTimeKind.Utc), "Mechanical gaming keyboard with RGB backlighting and programmable keys", "https://images.unsplash.com/photo-1541140532154-b024d705b90a?w=400", true, false, "Gaming Mechanical Keyboard RGB", 28000m, 25000m, 4.3m, 156, "GAMING-KEYBOARD-RGB", 45, null },
                    { 12, "HP", "accessories", new DateTime(2024, 8, 23, 0, 0, 0, 0, DateTimeKind.Utc), "Ergonomic wireless mouse with precision tracking and long battery life", "https://images.unsplash.com/photo-1527864550417-7fd91fc51a46?w=400", true, false, "Wireless Mouse Pro", 15000m, 12000m, 4.2m, 89, "WIRELESS-MOUSE-PRO", 60, null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 12);
        }
    }
}
