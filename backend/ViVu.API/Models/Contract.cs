using System.ComponentModel.DataAnnotations;

namespace ViVu.API.Models;

public class Contract
{
    public int Id { get; set; }
    public int BookingId { get; set; }

    [Required, MaxLength(30)]
    public string ContractNumber { get; set; } = string.Empty;

    [Required]
    public string TermsSnapshot { get; set; } = string.Empty;

    [MaxLength(255)]
    public string? OwnerSignatureUrl { get; set; }

    [MaxLength(255)]
    public string? RenterSignatureUrl { get; set; }

    public int? CheckinOdoKm { get; set; }
    public int? CheckoutOdoKm { get; set; }
    public int? CheckinFuelPct { get; set; }
    public int? CheckoutFuelPct { get; set; }

    public string? CheckinPhotosJson { get; set; }
    public string? CheckoutPhotosJson { get; set; }

    public decimal ExtraFeeAmount { get; set; } = 0;

    [MaxLength(500)]
    public string? ExtraFeeNote { get; set; }

    [MaxLength(255)]
    public string? PdfUrl { get; set; }

    // Draft | Signed | Active | Closed | Disputed
    [Required, MaxLength(20)]
    public string Status { get; set; } = "Draft";

    public DateTime? SignedAt { get; set; }

    public Booking Booking { get; set; } = null!;
}
