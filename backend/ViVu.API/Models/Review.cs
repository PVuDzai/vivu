using System.ComponentModel.DataAnnotations;

namespace ViVu.API.Models;

public class Review
{
    public int Id { get; set; }
    public int BookingId { get; set; }
    public int VehicleId { get; set; }
    public int RenterId { get; set; }

    [Range(1, 5)]
    public int Rating { get; set; }

    [MaxLength(1000)]
    public string? Comment { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Booking Booking { get; set; } = null!;
    public Vehicle Vehicle { get; set; } = null!;
    public User Renter { get; set; } = null!;
}
