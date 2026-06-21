using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using LegacyApp.Data;
using LegacyApp.Models;

namespace LegacyApp.Pages.Order;

public class CreateModel(LegacyDbContext db) : PageModel
{
    [BindProperty]
    public OrderInput Input { get; set; } = new();
    public string SuccessMessage { get; set; } = "";

    public void OnGet()
    {
        Input.OrderDate = DateTime.Today.ToString("yyyy-MM-dd");
        var count = db.Orders.Count() + 1;
        Input.OrderNo = $"ORD-{DateTime.Today:yyyy}-{count:D4}";
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var order = new Models.Order
        {
            OrderNo = Input.OrderNo,
            OrderDate = DateTime.Parse(Input.OrderDate),
            SupplierName = Input.SupplierName,
            ItemName = Input.ItemName,
            Quantity = Input.Quantity,
            UnitPrice = Input.UnitPrice,
            TotalAmount = Input.Quantity * Input.UnitPrice,
            Remarks = Input.Remarks,
            Status = "未処理"
        };
        db.Orders.Add(order);
        await db.SaveChangesAsync();
        SuccessMessage = $"発注番号 {order.OrderNo} を登録しました。";
        Input = new OrderInput
        {
            OrderDate = DateTime.Today.ToString("yyyy-MM-dd"),
            OrderNo = $"ORD-{DateTime.Today:yyyy}-{(db.Orders.Count() + 1):D4}"
        };
        return Page();
    }
}

public class OrderInput
{
    public string OrderNo { get; set; } = "";
    public string OrderDate { get; set; } = "";
    public string SupplierCode { get; set; } = "";
    public string SupplierName { get; set; } = "";
    public string ItemName { get; set; } = "";
    public int Quantity { get; set; } = 1;
    public decimal UnitPrice { get; set; }
    public decimal TotalAmount { get; set; }
    public string Remarks { get; set; } = "";
}
