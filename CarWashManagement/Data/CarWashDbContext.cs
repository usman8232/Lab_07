using CarWashManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace CarWashManagement.Data;

public class CarWashDbContext : DbContext
{
    public CarWashDbContext(DbContextOptions<CarWashDbContext> options)
        : base(options)
    {
    }

    public DbSet<CarWashOrder> CarWashOrders => Set<CarWashOrder>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<CarWashOrder>(entity =>
        {
            entity.ToTable("CarWashOrders");

            entity.HasKey(e => e.Id);

            entity.Property(e => e.CustomerName)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(e => e.PhoneNumber)
                .IsRequired()
                .HasMaxLength(20);

            entity.Property(e => e.VehicleNumber)
                .IsRequired()
                .HasMaxLength(20);

            entity.Property(e => e.VehicleType)
                .IsRequired()
                .HasMaxLength(30);

            entity.Property(e => e.WashPackage)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(e => e.Price)
                .HasColumnType("decimal(10, 2)");

            entity.Property(e => e.Status)
                .IsRequired()
                .HasMaxLength(20)
                .HasDefaultValue("Pending");

            entity.Property(e => e.WashDate)
                .IsRequired();

            entity.Property(e => e.Notes)
                .HasMaxLength(300);

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("GETDATE()");
        });
    }
}
