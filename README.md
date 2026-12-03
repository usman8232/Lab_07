# Car Washing Management System (`lab-07`)

A straightforward **ASP.NET Core (.NET 10) Razor Pages** CRUD web application connected to **SQL Server**, built for **Visual Studio Community 2026** (`.slnx` solution format).

## Features
- **Home Dashboard (`/`)**: Live order counts, active revenue summary, standard wash package pricing, and recent bookings.
- **List & Filter Orders (`/CarWashes`)**: Search by customer name, license plate, phone, or package, and filter by wash status.
- **View Order Details (`/CarWashes/Details/{id}`)**: Full summary of a wash order.
- **Create Wash Order (`/CarWashes/Create`)**: Add a new booking with validation and auto-suggested package pricing.
- **Edit Wash Order (`/CarWashes/Edit/{id}`)**: Update customer, vehicle, package, price, date, status, or notes.
- **Delete Wash Order (`/CarWashes/Delete/{id}`)**: Confirmation screen before permanently deleting a record.

## Project Structure
- `CarWashManagement.slnx` — Visual Studio 2026 XML solution file
- `CarWashManagement/Models/CarWashOrder.cs` — Entity model and lookup options
- `CarWashManagement/Data/CarWashDbContext.cs` — Entity Framework Core SQL Server context
- `CarWashManagement/Database/CreateCarWashDb.sql` — SQL Server script to create `CarWashDb`, `dbo.CarWashOrders`, and sample records
- `CarWashManagement/Pages/` — Home page and `CarWashes` CRUD Razor Pages

## Running in Visual Studio Community 2026
1. Open **`lab-07/CarWashManagement.slnx`** in **Visual Studio Community 2026**.
2. *(Optional — or run manually for lab submission)* Execute **`CarWashManagement/Database/CreateCarWashDb.sql`** against `(localdb)\MSSQLLocalDB` using **View → SQL Server Object Explorer** (or SQL Server Management Studio).
   - Note: The app also calls `Database.EnsureCreated()` on first launch, so pressing **F5** immediately works out of the box even before running the SQL script.
3. Press **F5** (or click the **https** run profile) to start the application.

## Using SQL Server Express or Full SQL Server
By default, `CarWashManagement/appsettings.json` connects to Visual Studio's built-in LocalDB:
```json
"DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=CarWashDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
```
To use SQL Server Express instead, replace `Server=(localdb)\\MSSQLLocalDB` with `Server=.\\SQLEXPRESS` (or your SQL Server instance name).
