using Microsoft.EntityFrameworkCore;
using ApiServer.Data;

namespace ApiServer.Endpoints;

public static class DbExploreEndpoints
{
    public static void MapDbExploreEndpoints(this WebApplication app)
    {
        var grp = app.MapGroup("/api/db").WithTags("DB Explorer");

        grp.MapGet("/schema", async (LegacyReadDbContext db) =>
        {
            var tables = new[]
            {
                new { table = "Orders", columns = new[] { "Id", "OrderNo", "OrderDate", "SupplierId", "SupplierName", "ItemName", "Quantity", "UnitPrice", "TotalAmount", "Remarks", "Status" } },
                new { table = "Suppliers", columns = new[] { "Id", "Code", "Name", "Address", "Phone", "ContactPerson", "Email" } },
                new { table = "Invoices", columns = new[] { "Id", "InvoiceNo", "InvoiceDate", "SupplierId", "SupplierName", "Amount", "TaxAmount", "TotalAmount", "DueDate", "Status" } },
            };
            return Results.Ok(tables);
        });

        grp.MapGet("/orders", async (LegacyReadDbContext db, string? search, string? status, int page = 1, int pageSize = 20) =>
        {
            var q = db.Orders.AsQueryable();
            if (!string.IsNullOrEmpty(search))
                q = q.Where(o => o.OrderNo.Contains(search) || o.SupplierName.Contains(search) || o.ItemName.Contains(search));
            if (!string.IsNullOrEmpty(status))
                q = q.Where(o => o.Status == status);
            var total = await q.CountAsync();
            var items = await q.OrderByDescending(o => o.OrderDate).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
            return Results.Ok(new { total, page, pageSize, items });
        });

        grp.MapGet("/suppliers", async (LegacyReadDbContext db, string? search) =>
        {
            var q = db.Suppliers.AsQueryable();
            if (!string.IsNullOrEmpty(search))
                q = q.Where(s => s.Code.Contains(search) || s.Name.Contains(search));
            var items = await q.OrderBy(s => s.Code).ToListAsync();
            return Results.Ok(items);
        });

        grp.MapGet("/suppliers/{id}", async (LegacyReadDbContext db, int id) =>
        {
            var s = await db.Suppliers.FindAsync(id);
            return s is null ? Results.NotFound() : Results.Ok(s);
        });

        grp.MapGet("/invoices", async (LegacyReadDbContext db, string? status) =>
        {
            var q = db.Invoices.AsQueryable();
            if (!string.IsNullOrEmpty(status))
                q = q.Where(i => i.Status == status);
            var items = await q.OrderByDescending(i => i.InvoiceDate).ToListAsync();
            return Results.Ok(items);
        });

        grp.MapGet("/stats", async (LegacyReadDbContext db) =>
        {
            var stats = new
            {
                orders = new
                {
                    total = await db.Orders.CountAsync(),
                    pending = await db.Orders.CountAsync(o => o.Status == "未処理"),
                    processing = await db.Orders.CountAsync(o => o.Status == "処理中"),
                    completed = await db.Orders.CountAsync(o => o.Status == "完了"),
                    totalAmount = await db.Orders.SumAsync(o => o.TotalAmount)
                },
                invoices = new
                {
                    total = await db.Invoices.CountAsync(),
                    unpaid = await db.Invoices.CountAsync(i => i.Status == "未払い"),
                    paid = await db.Invoices.CountAsync(i => i.Status == "支払済"),
                    unpaidAmount = await db.Invoices.Where(i => i.Status == "未払い").SumAsync(i => i.TotalAmount)
                },
                suppliers = new { total = await db.Suppliers.CountAsync() }
            };
            return Results.Ok(stats);
        });
    }
}
