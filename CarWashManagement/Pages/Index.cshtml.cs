using CarWashManagement.Data;
using CarWashManagement.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CarWashManagement.Pages;

public class IndexModel : PageModel
{
    private readonly CarWashDbContext _context;

    public IndexModel(CarWashDbContext context)
    {
        _context = context;
    }

    public int TotalOrders { get; set; }
    public int ActiveOrders { get; set; }
    public int CompletedOrders { get; set; }
    public decimal TotalRevenue { get; set; }
    public IList<CarWashOrder> RecentOrders { get; set; } = [];

    public async Task OnGetAsync()
    {
        var orders = await _context.CarWashOrders
            .AsNoTracking()
            .OrderByDescending(o => o.WashDate)
            .ThenByDescending(o => o.Id)
            .ToListAsync();

        TotalOrders = orders.Count;
        ActiveOrders = orders.Count(o => o.Status is "Pending" or "In Progress");
        CompletedOrders = orders.Count(o => o.Status == "Completed");
        TotalRevenue = orders.Where(o => o.Status != "Cancelled").Sum(o => o.Price);
        RecentOrders = orders.Take(5).ToList();
    }
}
