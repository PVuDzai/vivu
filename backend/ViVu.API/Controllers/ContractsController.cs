using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ViVu.API.Data;
using ViVu.API.DTOs;
using ViVu.API.Services;

namespace ViVu.API.Controllers;

[ApiController]
[Route("api/contracts")]
[Authorize]
public class ContractsController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly ContractPdfService _pdf;
    private readonly IWebHostEnvironment _env;

    public ContractsController(AppDbContext db, ContractPdfService pdf, IWebHostEnvironment env)
    {
        _db = db;
        _pdf = pdf;
        _env = env;
    }

    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet("by-booking/{bookingId:int}")]
    public async Task<IActionResult> GetByBooking(int bookingId)
    {
        var contract = await _db.Contracts
            .Include(c => c.Booking).ThenInclude(b => b.Vehicle).ThenInclude(v => v.Owner)
            .Include(c => c.Booking).ThenInclude(b => b.Renter)
            .FirstOrDefaultAsync(c => c.BookingId == bookingId);

        if (contract is null) return NotFound(new { message = "Chưa có hợp đồng cho đơn đặt xe này." });

        var isOwner = contract.Booking.Vehicle.OwnerId == CurrentUserId;
        var isRenter = contract.Booking.RenterId == CurrentUserId;
        if (!isOwner && !isRenter && !User.IsInRole("Admin")) return Forbid();

        return Ok(new
        {
            contract.Id,
            contract.BookingId,
            contract.ContractNumber,
            contract.TermsSnapshot,
            contract.OwnerSignatureUrl,
            contract.RenterSignatureUrl,
            contract.CheckinOdoKm,
            contract.CheckoutOdoKm,
            contract.CheckinFuelPct,
            contract.CheckoutFuelPct,
            contract.CheckinPhotosJson,
            contract.CheckoutPhotosJson,
            contract.ExtraFeeAmount,
            contract.ExtraFeeNote,
            contract.Status,
            contract.SignedAt,
            Booking = new
            {
                contract.Booking.Id,
                contract.Booking.BookingCode,
                contract.Booking.StartTime,
                contract.Booking.EndTime,
                contract.Booking.BaseAmount,
                contract.Booking.PlatformFee,
                contract.Booking.DepositAmount,
                contract.Booking.TotalAmount,
                contract.Booking.Status,
                Vehicle = new
                {
                    contract.Booking.Vehicle.Id,
                    contract.Booking.Vehicle.Brand,
                    contract.Booking.Vehicle.Model,
                    contract.Booking.Vehicle.Year,
                    contract.Booking.Vehicle.LicensePlate,
                    contract.Booking.Vehicle.Seats,
                    contract.Booking.Vehicle.BodyType,
                    contract.Booking.Vehicle.CurrentOdoKm,
                    contract.Booking.Vehicle.PickupAddress,
                    contract.Booking.Vehicle.LocationCity
                },
                Owner = new
                {
                    contract.Booking.Vehicle.Owner.Id,
                    contract.Booking.Vehicle.Owner.FullName,
                    contract.Booking.Vehicle.Owner.Phone,
                    contract.Booking.Vehicle.Owner.IdCardNo
                },
                Renter = new
                {
                    contract.Booking.Renter.Id,
                    contract.Booking.Renter.FullName,
                    contract.Booking.Renter.Phone,
                    contract.Booking.Renter.IdCardNo,
                    contract.Booking.Renter.DriverLicenseNo
                }
            },
            CurrentUserRoleInContract = isOwner ? "Owner" : (isRenter ? "Renter" : "Admin")
        });
    }

    [HttpPost("{id:int}/sign")]
    public async Task<IActionResult> SignContract(int id, [FromBody] SignContractRequest req)
    {
        var contract = await _db.Contracts
            .Include(c => c.Booking).ThenInclude(b => b.Vehicle)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (contract is null) return NotFound();

        var isOwner = contract.Booking.Vehicle.OwnerId == CurrentUserId;
        var isRenter = contract.Booking.RenterId == CurrentUserId;
        if (!isOwner && !isRenter) return Forbid();

        var raw = req.SignatureDataUrl;
        var base64 = raw.Contains(',') ? raw.Split(',')[1] : raw;
        byte[] bytes;
        try
        {
            bytes = Convert.FromBase64String(base64);
        }
        catch
        {
            return BadRequest(new { message = "Dữ liệu chữ ký không hợp lệ." });
        }

        var root = _env.WebRootPath ?? Path.Combine(_env.ContentRootPath, "wwwroot");
        var sigDir = Path.Combine(root, "uploads", "signatures");
        Directory.CreateDirectory(sigDir);

        var roleTag = isOwner ? "owner" : "renter";
        var fileName = $"contract-{contract.Id}-{roleTag}-{Guid.NewGuid():N}.png";
        await System.IO.File.WriteAllBytesAsync(Path.Combine(sigDir, fileName), bytes);
        var url = $"/uploads/signatures/{fileName}";

        if (isOwner) contract.OwnerSignatureUrl = url;
        if (isRenter) contract.RenterSignatureUrl = url;

        if (!string.IsNullOrEmpty(contract.OwnerSignatureUrl) && !string.IsNullOrEmpty(contract.RenterSignatureUrl))
        {
            if (contract.Status == "Draft") contract.Status = "Signed";
            contract.SignedAt = DateTime.UtcNow;
        }

        await _db.SaveChangesAsync();
        return Ok(new
        {
            contract.Id,
            contract.Status,
            contract.OwnerSignatureUrl,
            contract.RenterSignatureUrl,
            contract.SignedAt
        });
    }

    [HttpPost("{id:int}/checkin")]
    public async Task<IActionResult> Checkin(int id, [FromBody] CheckinRequest req)
    {
        var contract = await _db.Contracts
            .Include(c => c.Booking).ThenInclude(b => b.Vehicle)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (contract is null) return NotFound();
        if (contract.Booking.Vehicle.OwnerId != CurrentUserId && !User.IsInRole("Admin")) return Forbid();

        if (string.IsNullOrEmpty(contract.OwnerSignatureUrl) || string.IsNullOrEmpty(contract.RenterSignatureUrl))
            return BadRequest(new { message = "Cần cả Chủ xe và Người thuê hoàn tất ký điện tử trước khi giao xe." });

        contract.CheckinOdoKm = req.CheckinOdoKm;
        contract.CheckinFuelPct = req.CheckinFuelPct;
        contract.CheckinPhotosJson = JsonSerializer.Serialize(req.PhotoUrls ?? new List<string>());
        contract.Status = "Active";
        contract.Booking.Status = "InProgress";

        if (req.CheckinOdoKm > contract.Booking.Vehicle.CurrentOdoKm)
            contract.Booking.Vehicle.CurrentOdoKm = req.CheckinOdoKm;

        await _db.SaveChangesAsync();
        return Ok(new { message = "Đã lập biên bản giao xe (Check-in).", contract.Status });
    }

    [HttpPost("{id:int}/checkout")]
    public async Task<IActionResult> Checkout(int id, [FromBody] CheckoutRequest req)
    {
        var contract = await _db.Contracts
            .Include(c => c.Booking).ThenInclude(b => b.Vehicle)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (contract is null) return NotFound();
        if (contract.Booking.Vehicle.OwnerId != CurrentUserId && !User.IsInRole("Admin")) return Forbid();

        if (contract.CheckinOdoKm.HasValue && req.CheckoutOdoKm < contract.CheckinOdoKm.Value)
            return BadRequest(new { message = "Số ODO trả xe không thể nhỏ hơn số ODO lúc giao xe." });

        contract.CheckoutOdoKm = req.CheckoutOdoKm;
        contract.CheckoutFuelPct = req.CheckoutFuelPct;
        contract.ExtraFeeAmount = Math.Max(0, req.ExtraFeeAmount);
        contract.ExtraFeeNote = req.ExtraFeeNote?.Trim();
        contract.CheckoutPhotosJson = JsonSerializer.Serialize(req.PhotoUrls ?? new List<string>());
        contract.Status = "Closed";
        contract.Booking.Status = "Completed";

        var vehicle = contract.Booking.Vehicle;
        vehicle.CurrentOdoKm = Math.Max(vehicle.CurrentOdoKm, req.CheckoutOdoKm);

        await _db.SaveChangesAsync();

        var needsMaintenance = (vehicle.CurrentOdoKm - vehicle.LastMaintenanceOdoKm) >= vehicle.MaintenanceIntervalKm;
        return Ok(new
        {
            message = "Đã hoàn tất trả xe (Check-out) và đóng hợp đồng.",
            contract.Status,
            UpdatedOdoKm = vehicle.CurrentOdoKm,
            MaintenanceAlertTriggered = needsMaintenance
        });
    }

    [HttpGet("{id:int}/pdf")]
    public async Task<IActionResult> DownloadPdf(int id)
    {
        var contract = await _db.Contracts
            .Include(c => c.Booking).ThenInclude(b => b.Vehicle).ThenInclude(v => v.Owner)
            .Include(c => c.Booking).ThenInclude(b => b.Renter)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (contract is null) return NotFound();

        var isOwner = contract.Booking.Vehicle.OwnerId == CurrentUserId;
        var isRenter = contract.Booking.RenterId == CurrentUserId;
        if (!isOwner && !isRenter && !User.IsInRole("Admin")) return Forbid();

        var pdfBytes = _pdf.GenerateContractPdf(contract);
        return File(pdfBytes, "application/pdf", $"{contract.ContractNumber}.pdf");
    }
}
