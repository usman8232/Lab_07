using CarWashManagement.Data;
using CarWashManagement.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

builder.Services.AddDbContext<CarWashDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Ensure the database and table exist on first run (no-op if CreateCarWashDb.sql was already executed).
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<CarWashDbContext>();
    if (db.Database.EnsureCreated())
    {
        db.CarWashOrders.AddRange(
            new CarWashOrder
            {
                CustomerName = "Ali Hassan",
                PhoneNumber = "555-0101",
                VehicleNumber = "ABC-4521",
                VehicleType = "Sedan",
                WashPackage = "Full Interior & Exterior",
                Price = 30.00m,
                Status = "Completed",
                WashDate = DateTime.Today,
                Notes = "Customer requested lemon air freshener."
            },
            new CarWashOrder
            {
                CustomerName = "Sara Khan",
                PhoneNumber = "555-0142",
                VehicleNumber = "XYZ-8890",
                VehicleType = "SUV",
                WashPackage = "Deluxe Wax & Polish",
                Price = 45.00m,
                Status = "In Progress",
                WashDate = DateTime.Today,
                Notes = "Extra mud around rear wheel wells."
            },
            new CarWashOrder
            {
                CustomerName = "Usman Tariq",
                PhoneNumber = "555-0188",
                VehicleNumber = "KHI-2045",
                VehicleType = "Hatchback",
                WashPackage = "Basic Exterior Wash",
                Price = 15.00m,
                Status = "Pending",
                WashDate = DateTime.Today,
                Notes = "Quick rinse before evening trip."
            },
            new CarWashOrder
            {
                CustomerName = "Ayesha Malik",
                PhoneNumber = "555-0195",
                VehicleNumber = "LHR-7731",
                VehicleType = "Pickup Truck",
                WashPackage = "Premium Detailing",
                Price = 75.00m,
                Status = "Pending",
                WashDate = DateTime.Today.AddDays(1),
                Notes = "Deep clean seats and dashboard."
            },
            new CarWashOrder
            {
                CustomerName = "Bilal Ahmed",
                PhoneNumber = "555-0129",
                VehicleNumber = "ISB-3190",
                VehicleType = "Sedan",
                WashPackage = "Engine Bay Wash",
                Price = 25.00m,
                Status = "Completed",
                WashDate = DateTime.Today.AddDays(-1)
            }
        );
        db.SaveChanges();
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();
