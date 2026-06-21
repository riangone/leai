using Microsoft.EntityFrameworkCore;
using LegacyApp.Models;

namespace LegacyApp.Data;

public class LegacyDbContext(DbContextOptions<LegacyDbContext> options) : DbContext(options)
{
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<Invoice> Invoices => Set<Invoice>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Supplier>().HasData(
            new Supplier { Id = 1, Code = "S001", Name = "山田商事株式会社", Address = "東京都千代田区丸の内1-1-1", Phone = "03-1234-5678", ContactPerson = "山田太郎", Email = "yamada@yamada-shoji.co.jp" },
            new Supplier { Id = 2, Code = "S002", Name = "鈴木工業株式会社", Address = "大阪府大阪市北区梅田2-2-2", Phone = "06-2345-6789", ContactPerson = "鈴木花子", Email = "suzuki@suzuki-kogyo.co.jp" },
            new Supplier { Id = 3, Code = "S003", Name = "田中物産株式会社", Address = "愛知県名古屋市中区栄3-3-3", Phone = "052-3456-7890", ContactPerson = "田中一郎", Email = "tanaka@tanaka-bussan.co.jp" }
        );

        modelBuilder.Entity<Order>().HasData(
            new Order { Id = 1, OrderNo = "ORD-2024-0001", OrderDate = new DateTime(2024, 1, 10), SupplierId = 1, SupplierName = "山田商事株式会社", ItemName = "A4用紙 500枚×5束", Quantity = 10, UnitPrice = 2500, TotalAmount = 25000, Status = "完了" },
            new Order { Id = 2, OrderNo = "ORD-2024-0002", OrderDate = new DateTime(2024, 1, 15), SupplierId = 2, SupplierName = "鈴木工業株式会社", ItemName = "ボールペン（黒）100本入り", Quantity = 5, UnitPrice = 1500, TotalAmount = 7500, Status = "処理中" },
            new Order { Id = 3, OrderNo = "ORD-2024-0003", OrderDate = new DateTime(2024, 1, 20), SupplierId = 3, SupplierName = "田中物産株式会社", ItemName = "クリアファイル A4 50枚", Quantity = 20, UnitPrice = 800, TotalAmount = 16000, Status = "未処理" }
        );

        modelBuilder.Entity<Invoice>().HasData(
            new Invoice { Id = 1, InvoiceNo = "INV-2024-0001", InvoiceDate = new DateTime(2024, 1, 31), SupplierId = 1, SupplierName = "山田商事株式会社", Amount = 25000, TaxAmount = 2500, TotalAmount = 27500, DueDate = new DateTime(2024, 2, 29), Status = "支払済" },
            new Invoice { Id = 2, InvoiceNo = "INV-2024-0002", InvoiceDate = new DateTime(2024, 1, 31), SupplierId = 2, SupplierName = "鈴木工業株式会社", Amount = 7500, TaxAmount = 750, TotalAmount = 8250, DueDate = new DateTime(2024, 2, 29), Status = "未払い" }
        );
    }
}
