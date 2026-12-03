using CarWashManagement.Data;
using CarWashManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CarWashManagement.Pages.CarWashes;

public class DetailsModel : PageModel
{
    private readonly CarWashDbContext _context;

    public DetailsModel(CarWashDbContext context)
    {
        _context = context;
    }

    public CarWashOrder CarWashOrder { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var order = await _context.CarWashOrders
            .AsNoTracking()
            .FirstOrDefaultAsync(o => o.Id == id.Value);

        if (order is null)
        {
            return NotFound();
        }

        CarWashOrder = order;
        return Page();
    }
}
