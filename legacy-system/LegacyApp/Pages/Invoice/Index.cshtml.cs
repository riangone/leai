using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using LegacyApp.Data;
using LegacyApp.Models;

namespace LegacyApp.Pages.Invoice;

public class IndexModel(LegacyDbContext db) : PageModel
{
    public List<LegacyApp.Models.Invoice> Invoices { get; set; } = [];

    public async Task OnGetAsync()
    {
        Invoices = await db.Invoices.OrderByDescending(i => i.InvoiceDate).ToListAsync();
    }
}
