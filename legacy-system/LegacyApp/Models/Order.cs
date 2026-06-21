namespace LegacyApp.Models;

public class Order
{
    public int Id { get; set; }
    public string OrderNo { get; set; } = "";
    public DateTime OrderDate { get; set; }
    public int SupplierId { get; set; }
    public string SupplierName { get; set; } = "";
    public string ItemName { get; set; } = "";
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalAmount { get; set; }
    public string Remarks { get; set; } = "";
    public string Status { get; set; } = "未処理";
    public Supplier? Supplier { get; set; }
}
