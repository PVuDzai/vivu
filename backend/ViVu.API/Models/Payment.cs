using System.ComponentModel.DataAnnotations;

namespace ViVu.API.Models;

public class Payment
{
    public int Id { get; set; }
    public int BookingId { get; set; }

    public decimal Amount { get; set; }

    // Deposit | FinalSettlement | Refund
    [Required, MaxLength(30)]
    public string PaymentType { get; set; } = "Deposit";

    // Mock | VietQR | VNPay
    [Required, MaxLength(30)]
    public string Method { get; set; } = "Mock";

    // Pending | Success | Failed
    [Required, MaxLength(20)]
    public string Status { get; set; } = "Pending";

    public DateTime? PaidAt { get; set; }

    public Booking Booking { get; set; } = null!;
}
