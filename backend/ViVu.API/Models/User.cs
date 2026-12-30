using System.ComponentModel.DataAnnotations;

namespace ViVu.API.Models;

public class User
{
    public int Id { get; set; }

    [Required, MaxLength(50)]
    public string Username { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Email { get; set; } = string.Empty;

    [Required, MaxLength(255)]
    public string PasswordHash { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string FullName { get; set; } = string.Empty;

    [MaxLength(20)]
    public string? Phone { get; set; }

    // Renter | Owner | Admin
    [Required, MaxLength(20)]
    public string Role { get; set; } = "Renter";

    [MaxLength(50)]
    public string? DriverLicenseNo { get; set; }

    [MaxLength(50)]
    public string? IdCardNo { get; set; }

    [MaxLength(255)]
    public string? KycFrontImageUrl { get; set; }

    [MaxLength(255)]
    public string? KycLicenseImageUrl { get; set; }

    // Unverified | Pending | Verified | Rejected
    [Required, MaxLength(20)]
    public string KycStatus { get; set; } = "Unverified";

    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Vehicle> OwnedVehicles { get; set; } = new List<Vehicle>();
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
}
