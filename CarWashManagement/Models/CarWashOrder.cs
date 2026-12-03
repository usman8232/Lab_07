using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarWashManagement.Models;

public class CarWashOrder
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Customer name is required.")]
    [StringLength(100)]
    [Display(Name = "Customer Name")]
    public string CustomerName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Phone number is required.")]
    [StringLength(20)]
    [Display(Name = "Phone Number")]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vehicle plate number is required.")]
    [StringLength(20)]
    [Display(Name = "Vehicle Plate")]
    public string VehicleNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please select a vehicle type.")]
    [StringLength(30)]
    [Display(Name = "Vehicle Type")]
    public string VehicleType { get; set; } = "Sedan";

    [Required(ErrorMessage = "Please select a wash package.")]
    [StringLength(50)]
    [Display(Name = "Wash Package")]
    public string WashPackage { get; set; } = "Basic Exterior Wash";

    [Required(ErrorMessage = "Price is required.")]
    [Range(0.01, 10000.00, ErrorMessage = "Price must be between 0.01 and 10,000.00.")]
    [Column(TypeName = "decimal(10, 2)")]
    [DataType(DataType.Currency)]
    public decimal Price { get; set; }

    [Required(ErrorMessage = "Please select a status.")]
    [StringLength(20)]
    public string Status { get; set; } = "Pending";

    [Required(ErrorMessage = "Wash date is required.")]
    [DataType(DataType.Date)]
    [Display(Name = "Wash Date")]
    public DateTime WashDate { get; set; } = DateTime.Today;

    [StringLength(300)]
    public string? Notes { get; set; }

    [Display(Name = "Created At")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}

public static class CarWashOptions
{
    public static readonly string[] VehicleTypes =
    [
        "Sedan",
        "SUV",
        "Hatchback",
        "Pickup Truck",
        "Van",
        "Motorcycle"
    ];

    public static readonly IReadOnlyDictionary<string, decimal> WashPackages = new Dictionary<string, decimal>
    {
        ["Basic Exterior Wash"] = 15.00m,
        ["Full Interior & Exterior"] = 30.00m,
        ["Deluxe Wax & Polish"] = 45.00m,
        ["Engine Bay Wash"] = 25.00m,
        ["Premium Detailing"] = 75.00m
    };

    public static readonly string[] Statuses =
    [
        "Pending",
        "In Progress",
        "Completed",
        "Cancelled"
    ];
}
