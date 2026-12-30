using System.ComponentModel.DataAnnotations;

namespace ViVu.API.Models;

public class MaintenanceRecord
{
    public int Id { get; set; }
    public int VehicleId { get; set; }

    // Routine | Repair | Inspection | TireBattery
    [Required, MaxLength(30)]
    public string Type { get; set; } = "Routine";

    [Required, MaxLength(150)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }

    public int? OdoAtMaintenance { get; set; }
    public decimal Cost { get; set; } = 0;

    [MaxLength(150)]
    public string? GarageName { get; set; }

    // Scheduled | InProgress | Completed | Cancelled
    [Required, MaxLength(20)]
    public string Status { get; set; } = "Scheduled";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Vehicle Vehicle { get; set; } = null!;
}
