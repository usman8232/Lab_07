using CarWashManagement.Data;
using CarWashManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CarWashManagement.Pages.CarWashes;

public class IndexModel : PageModel
{
    private readonly CarWashDbContext _context;

    public IndexModel(CarWashDbContext context)
    {
        _context = context;
    }

    public IList<CarWashOrder> Orders { get; set; } = [];

    [BindProperty(SupportsGet = true)]
    public string? SearchTerm { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? StatusFilter { get; set; }

    public async Task OnGetAsync()
    {
        var query = _context.CarWashOrders.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(SearchTerm))
        {
            var term = SearchTerm.Trim();
            query = query.Where(o =>
                o.CustomerName.Contains(term) ||
                o.VehicleNumber.Contains(term) ||
                o.PhoneNumber.Contains(term) ||
                o.WashPackage.Contains(term) ||
                o.VehicleType.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(StatusFilter))
        {
            query = query.Where(o => o.Status == StatusFilter);
        }

        Orders = await query
            .OrderByDescending(o => o.WashDate)
            .ThenByDescending(o => o.Id)
            .ToListAsync();
    }
}
