using System.ComponentModel.DataAnnotations;

namespace ViVu.API.Models;

public class Vehicle
{
    public int Id { get; set; }
    public int OwnerId { get; set; }

    [Required, MaxLength(20)]
    public string LicensePlate { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string Brand { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Model { get; set; } = string.Empty;

    public int Year { get; set; }

    // Sedan | SUV | MPV | Hatchback | EV
    [Required, MaxLength(30)]
    public string BodyType { get; set; } = "Sedan";

    public int Seats { get; set; } = 5;

    // Auto | Manual
    [Required, MaxLength(20)]
    public string Transmission { get; set; } = "Auto";

    public decimal PricePerDay { get; set; }
    public decimal? WeekendPrice { get; set; }

    [Required, MaxLength(100)]
    public string LocationCity { get; set; } = "Hà Nội";

    [MaxLength(255)]
    public string? PickupAddress { get; set; }

    [MaxLength(1000)]
    public string? Description { get; set; }

    public int CurrentOdoKm { get; set; } = 0;
    public int LastMaintenanceOdoKm { get; set; } = 0;
    public int MaintenanceIntervalKm { get; set; } = 5000;
    public DateOnly? NextInspectionDate { get; set; }

    // Pending | Approved | Rejected
    [Required, MaxLength(20)]
    public string ApprovalStatus { get; set; } = "Pending";

    // Active | Hidden | Maintenance
    [Required, MaxLength(20)]
    public string Status { get; set; } = "Active";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public User Owner { get; set; } = null!;
    public ICollection<VehicleImage> Images { get; set; } = new List<VehicleImage>();
    public ICollection<VehicleBlock> Blocks { get; set; } = new List<VehicleBlock>();
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    public ICollection<MaintenanceRecord> MaintenanceRecords { get; set; } = new List<MaintenanceRecord>();
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
}
