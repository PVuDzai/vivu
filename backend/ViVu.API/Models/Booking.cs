using System.ComponentModel.DataAnnotations;

namespace ViVu.API.Models;

public class Booking
{
    public int Id { get; set; }

    [Required, MaxLength(30)]
    public string BookingCode { get; set; } = string.Empty;

    public int VehicleId { get; set; }
    public int RenterId { get; set; }

    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }

    public decimal BaseAmount { get; set; }
    public decimal PlatformFee { get; set; }
    public decimal DepositAmount { get; set; }
    public decimal TotalAmount { get; set; }

    // Pending | Approved | Confirmed | InProgress | Completed | Cancelled
    [Required, MaxLength(20)]
    public string Status { get; set; } = "Pending";

    public DateTime? HoldExpiresAt { get; set; }

    [MaxLength(255)]
    public string? CancelReason { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Vehicle Vehicle { get; set; } = null!;
    public User Renter { get; set; } = null!;
    public Contract? Contract { get; set; }
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    public Review? Review { get; set; }
}
