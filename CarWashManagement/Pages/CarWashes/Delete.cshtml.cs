using CarWashManagement.Data;
using CarWashManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CarWashManagement.Pages.CarWashes;

public class DeleteModel : PageModel
{
    private readonly CarWashDbContext _context;

    public DeleteModel(CarWashDbContext context)
    {
        _context = context;
    }

    [BindProperty]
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

    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var order = await _context.CarWashOrders.FindAsync(id.Value);
        if (order is not null)
        {
            _context.CarWashOrders.Remove(order);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Car wash order #{order.Id} ({order.CustomerName} - {order.VehicleNumber}) was deleted.";
        }

        return RedirectToPage("./Index");
    }
}
