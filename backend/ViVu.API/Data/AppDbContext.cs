using Microsoft.EntityFrameworkCore;
using ViVu.API.Models;

namespace ViVu.API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Vehicle> Vehicles => Set<Vehicle>();
    public DbSet<VehicleImage> VehicleImages => Set<VehicleImage>();
    public DbSet<VehicleBlock> VehicleBlocks => Set<VehicleBlock>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<Contract> Contracts => Set<Contract>();
    public DbSet<MaintenanceRecord> MaintenanceRecords => Set<MaintenanceRecord>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<Review> Reviews => Set<Review>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(e =>
        {
            e.HasIndex(u => u.Username).IsUnique();
            e.HasIndex(u => u.Email).IsUnique();
        });

        modelBuilder.Entity<Vehicle>(e =>
        {
            e.HasIndex(v => v.LicensePlate).IsUnique();
            e.HasIndex(v => new { v.ApprovalStatus, v.Status, v.BodyType, v.Seats, v.PricePerDay });

            e.Property(v => v.PricePerDay).HasPrecision(18, 2);
            e.Property(v => v.WeekendPrice).HasPrecision(18, 2);

            e.HasOne(v => v.Owner)
                .WithMany(u => u.OwnedVehicles)
                .HasForeignKey(v => v.OwnerId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<VehicleImage>(e =>
        {
            e.HasOne(i => i.Vehicle)
                .WithMany(v => v.Images)
                .HasForeignKey(i => i.VehicleId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<VehicleBlock>(e =>
        {
            e.HasIndex(b => new { b.VehicleId, b.StartTime, b.EndTime });
            e.HasOne(b => b.Vehicle)
                .WithMany(v => v.Blocks)
                .HasForeignKey(b => b.VehicleId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Booking>(e =>
        {
            e.HasIndex(b => b.BookingCode).IsUnique();
            e.HasIndex(b => new { b.VehicleId, b.Status, b.StartTime, b.EndTime });

            e.Property(b => b.BaseAmount).HasPrecision(18, 2);
            e.Property(b => b.PlatformFee).HasPrecision(18, 2);
            e.Property(b => b.DepositAmount).HasPrecision(18, 2);
            e.Property(b => b.TotalAmount).HasPrecision(18, 2);

            e.HasOne(b => b.Vehicle)
                .WithMany(v => v.Bookings)
                .HasForeignKey(b => b.VehicleId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(b => b.Renter)
                .WithMany(u => u.Bookings)
                .HasForeignKey(b => b.RenterId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Contract>(e =>
        {
            e.HasIndex(c => c.BookingId).IsUnique();
            e.HasIndex(c => c.ContractNumber).IsUnique();
            e.Property(c => c.ExtraFeeAmount).HasPrecision(18, 2);

            e.HasOne(c => c.Booking)
                .WithOne(b => b.Contract)
                .HasForeignKey<Contract>(c => c.BookingId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<MaintenanceRecord>(e =>
        {
            e.HasIndex(m => new { m.VehicleId, m.Status, m.StartTime, m.EndTime });
            e.Property(m => m.Cost).HasPrecision(18, 2);

            e.HasOne(m => m.Vehicle)
                .WithMany(v => v.MaintenanceRecords)
                .HasForeignKey(m => m.VehicleId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Payment>(e =>
        {
            e.Property(p => p.Amount).HasPrecision(18, 2);

            e.HasOne(p => p.Booking)
                .WithMany(b => b.Payments)
                .HasForeignKey(p => p.BookingId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Review>(e =>
        {
            e.HasIndex(r => r.BookingId).IsUnique();

            e.HasOne(r => r.Booking)
                .WithOne(b => b.Review)
                .HasForeignKey<Review>(r => r.BookingId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(r => r.Vehicle)
                .WithMany(v => v.Reviews)
                .HasForeignKey(r => r.VehicleId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(r => r.Renter)
                .WithMany(u => u.Reviews)
                .HasForeignKey(r => r.RenterId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
