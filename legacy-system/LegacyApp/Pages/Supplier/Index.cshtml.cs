using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using LegacyApp.Data;
using LegacyApp.Models;

namespace LegacyApp.Pages.Supplier;

public class IndexModel(LegacyDbContext db) : PageModel
{
    public List<LegacyApp.Models.Supplier> Suppliers { get; set; } = [];

    public async Task OnGetAsync()
    {
        Suppliers = await db.Suppliers.OrderBy(s => s.Code).ToListAsync();
    }
}
