using CarWashManagement.Data;
using CarWashManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CarWashManagement.Pages.CarWashes;

public class CreateModel : PageModel
{
    private readonly CarWashDbContext _context;

    public CreateModel(CarWashDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public CarWashOrder CarWashOrder { get; set; } = new()
    {
        VehicleType = "Sedan",
        WashPackage = "Basic Exterior Wash",
        Price = 15.00m,
        Status = "Pending",
        WashDate = DateTime.Today
    };

    public IActionResult OnGet()
    {
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        CarWashOrder.VehicleNumber = CarWashOrder.VehicleNumber.Trim().ToUpperInvariant();
        CarWashOrder.CustomerName = CarWashOrder.CustomerName.Trim();
        CarWashOrder.PhoneNumber = CarWashOrder.PhoneNumber.Trim();
        CarWashOrder.CreatedAt = DateTime.Now;

        _context.CarWashOrders.Add(CarWashOrder);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = $"Car wash order for {CarWashOrder.CustomerName} ({CarWashOrder.VehicleNumber}) was created.";
        return RedirectToPage("./Index");
    }
}
