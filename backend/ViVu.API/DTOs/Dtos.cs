using System.ComponentModel.DataAnnotations;

namespace ViVu.API.DTOs;

// Auth & User
public record RegisterRequest(
    [Required, MaxLength(50)] string Username,
    [Required, EmailAddress, MaxLength(100)] string Email,
    [Required, MinLength(6)] string Password,
    [Required, MaxLength(100)] string FullName,
    string? Phone
);

public record LoginRequest(
    [Required] string Username,
    [Required] string Password
);

public record UserProfileDto(
    int Id,
    string Username,
    string Email,
    string FullName,
    string? Phone,
    string Role,
    string? DriverLicenseNo,
    string? IdCardNo,
    string? KycFrontImageUrl,
    string? KycLicenseImageUrl,
    string KycStatus,
    bool IsActive,
    DateTime CreatedAt
);

public record AuthResponse(string Token, UserProfileDto User);

public record UpdateProfileRequest(
    [Required, MaxLength(100)] string FullName,
    string? Phone
);

public record KycSubmitRequest(
    [Required, MaxLength(50)] string IdCardNo,
    [Required, MaxLength(50)] string DriverLicenseNo,
    string? KycFrontImageUrl,
    string? KycLicenseImageUrl
);

// Vehicle
public record VehicleUpsertRequest(
    [Required, MaxLength(20)] string LicensePlate,
    [Required, MaxLength(50)] string Brand,
    [Required, MaxLength(100)] string Model,
    [Range(2005, 2030)] int Year,
    [Required] string BodyType,
    [Range(2, 16)] int Seats,
    [Required] string Transmission,
    [Range(100000, 50000000)] decimal PricePerDay,
    decimal? WeekendPrice,
    [Required] string LocationCity,
    string? PickupAddress,
    string? Description,
    int CurrentOdoKm,
    int LastMaintenanceOdoKm,
    int MaintenanceIntervalKm,
    DateOnly? NextInspectionDate,
    string? PrimaryImageUrl,
    string? Status
);

public record VehicleBlockRequest(
    DateTime StartTime,
    DateTime EndTime,
    string? Reason
);

// Booking & Pricing
public record PricePreviewRequest(
    int VehicleId,
    DateTime StartTime,
    DateTime EndTime
);

public record PricePreviewResponse(
    int TotalDays,
    int WeekdayDays,
    int WeekendDays,
    decimal BaseAmount,
    decimal PlatformFee,
    decimal DepositAmount,
    decimal TotalAmount,
    bool IsAvailable,
    string? ConflictReason
);

public record CreateBookingRequest(
    int VehicleId,
    DateTime StartTime,
    DateTime EndTime
);

public record RejectOrCancelRequest(string? Reason);

public record PayDepositRequest(string Method = "Mock");

// Contract
public record SignContractRequest([Required] string SignatureDataUrl);

public record CheckinRequest(
    int CheckinOdoKm,
    [Range(0, 100)] int CheckinFuelPct,
    List<string>? PhotoUrls
);

public record CheckoutRequest(
    int CheckoutOdoKm,
    [Range(0, 100)] int CheckoutFuelPct,
    decimal ExtraFeeAmount,
    string? ExtraFeeNote,
    List<string>? PhotoUrls
);

// Maintenance
public record MaintenanceUpsertRequest(
    [Required] string Type,
    [Required, MaxLength(150)] string Title,
    string? Description,
    DateTime StartTime,
    DateTime EndTime,
    int? OdoAtMaintenance,
    decimal Cost,
    string? GarageName,
    string? Status,
    DateOnly? NewNextInspectionDate
);

// Review
public record CreateReviewRequest(
    int BookingId,
    [Range(1, 5)] int Rating,
    string? Comment
);

// Admin
public record ApprovalDecisionRequest([Required] string Decision, string? Note);
