using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using LegacyApp.Data;
using LegacyApp.Models;

namespace LegacyApp.Pages.Order;

public class IndexModel(LegacyDbContext db) : PageModel
{
    public List<Models.Order> Orders { get; set; } = [];

    public async Task OnGetAsync()
    {
        Orders = await db.Orders.OrderByDescending(o => o.OrderDate).ToListAsync();
    }
}
