using CarWashManagement.Data;
using CarWashManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CarWashManagement.Pages.CarWashes;

public class EditModel : PageModel
{
    private readonly CarWashDbContext _context;

    public EditModel(CarWashDbContext context)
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

        var order = await _context.CarWashOrders.FirstOrDefaultAsync(o => o.Id == id.Value);
        if (order is null)
        {
            return NotFound();
        }

        CarWashOrder = order;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var existing = await _context.CarWashOrders.FirstOrDefaultAsync(o => o.Id == CarWashOrder.Id);
        if (existing is null)
        {
            return NotFound();
        }

        existing.CustomerName = CarWashOrder.CustomerName.Trim();
        existing.PhoneNumber = CarWashOrder.PhoneNumber.Trim();
        existing.VehicleNumber = CarWashOrder.VehicleNumber.Trim().ToUpperInvariant();
        existing.VehicleType = CarWashOrder.VehicleType;
        existing.WashPackage = CarWashOrder.WashPackage;
        existing.Price = CarWashOrder.Price;
        existing.Status = CarWashOrder.Status;
        existing.WashDate = CarWashOrder.WashDate;
        existing.Notes = CarWashOrder.Notes;

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = $"Car wash order #{existing.Id} ({existing.CustomerName}) was updated.";
        return RedirectToPage("./Index");
    }
}
