using System.ComponentModel.DataAnnotations.Schema;

namespace ApiServer.Models;

[Table("Orders")]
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
    public string Status { get; set; } = "";
}

[Table("Suppliers")]
public class Supplier
{
    public int Id { get; set; }
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public string Address { get; set; } = "";
    public string Phone { get; set; } = "";
    public string ContactPerson { get; set; } = "";
    public string Email { get; set; } = "";
}

[Table("Invoices")]
public class Invoice
{
    public int Id { get; set; }
    public string InvoiceNo { get; set; } = "";
    public DateTime InvoiceDate { get; set; }
    public int SupplierId { get; set; }
    public string SupplierName { get; set; } = "";
    public decimal Amount { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public DateTime DueDate { get; set; }
    public string Status { get; set; } = "";
}
