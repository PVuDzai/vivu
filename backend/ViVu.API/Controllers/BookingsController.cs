using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ViVu.API.Data;
using ViVu.API.DTOs;
using ViVu.API.Models;
using ViVu.API.Services;

namespace ViVu.API.Controllers;

[ApiController]
public class BookingsController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly AvailabilityService _availability;

    public BookingsController(AppDbContext db, AvailabilityService availability)
    {
        _db = db;
        _availability = availability;
    }

    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpPost("api/bookings/price-preview")]
    public async Task<ActionResult<PricePreviewResponse>> PricePreview([FromBody] PricePreviewRequest req)
    {
        if (req.EndTime <= req.StartTime)
            return BadRequest(new { message = "Thời gian trả xe phải sau thời gian nhận xe." });

        var vehicle = await _db.Vehicles.FindAsync(req.VehicleId);
        if (vehicle is null || vehicle.ApprovalStatus != "Approved" || vehicle.Status != "Active")
            return NotFound(new { message = "Xe hiện không khả dụng." });

        var (isAvailable, reason) = await _availability.CheckAvailabilityAsync(req.VehicleId, req.StartTime, req.EndTime);
        return Ok(_availability.CalculatePrice(vehicle, req.StartTime, req.EndTime, isAvailable, reason));
    }

    [Authorize]
    [HttpPost("api/bookings")]
    public async Task<IActionResult> CreateBooking([FromBody] CreateBookingRequest req)
    {
        if (req.EndTime <= req.StartTime || req.StartTime < DateTime.UtcNow.AddMinutes(-30))
            return BadRequest(new { message = "Khung giờ thuê xe không hợp lệ." });

        var renter = await _db.Users.FindAsync(CurrentUserId);
        if (renter is null) return Unauthorized();

        if (renter.KycStatus != "Verified")
            return StatusCode(403, new { message = "Tài khoản cần được xác minh CCCD và GPLX (KYC Verified) trước khi đặt xe." });

        await using var tx = await _db.Database.BeginTransactionAsync();
        try
        {
            // Khóa dòng xe trong SQL Server để chống đặt trùng đồng thời (Race Condition)
            if (_db.Database.IsSqlServer())
            {
                await _db.Database.ExecuteSqlRawAsync(
                    "SELECT Id FROM Vehicles WITH (UPDLOCK, ROWLOCK) WHERE Id = {0}", req.VehicleId);
            }

            var vehicle = await _db.Vehicles.FirstOrDefaultAsync(v => v.Id == req.VehicleId);
            if (vehicle is null || vehicle.ApprovalStatus != "Approved" || vehicle.Status != "Active")
                return NotFound(new { message = "Xe không khả dụng." });

            if (vehicle.OwnerId == CurrentUserId)
                return BadRequest(new { message = "Bạn không thể tự đặt xe của chính mình." });

            var (isAvailable, reason) = await _availability.CheckAvailabilityAsync(req.VehicleId, req.StartTime, req.EndTime);
            if (!isAvailable)
                return Conflict(new { message = reason });

            var quote = _availability.CalculatePrice(vehicle, req.StartTime, req.EndTime, true, null);
            var code = $"VV-{DateTime.UtcNow:yyyyMMdd}-{Random.Shared.Next(1000, 9999)}";

            var booking = new Booking
            {
                BookingCode = code,
                VehicleId = req.VehicleId,
                RenterId = CurrentUserId,
                StartTime = req.StartTime,
                EndTime = req.EndTime,
                BaseAmount = quote.BaseAmount,
                PlatformFee = quote.PlatformFee,
                DepositAmount = quote.DepositAmount,
                TotalAmount = quote.TotalAmount,
                Status = "Pending"
            };

            _db.Bookings.Add(booking);
            await _db.SaveChangesAsync();
            await tx.CommitAsync();

            return Created("", new
            {
                booking.Id,
                booking.BookingCode,
                booking.Status,
                booking.TotalAmount,
                booking.DepositAmount
            });
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    [Authorize]
    [HttpGet("api/bookings/my")]
    public async Task<IActionResult> GetMyBookings()
    {
        var userId = CurrentUserId;
        var list = await _db.Bookings
            .Include(b => b.Vehicle).ThenInclude(v => v.Images)
            .Include(b => b.Vehicle).ThenInclude(v => v.Owner)
            .Include(b => b.Contract)
            .Include(b => b.Review)
            .Where(b => b.RenterId == userId)
            .OrderByDescending(b => b.CreatedAt)
            .Select(b => new
            {
                b.Id,
                b.BookingCode,
                b.VehicleId,
                VehicleName = $"{b.Vehicle.Brand} {b.Vehicle.Model} ({b.Vehicle.Year})",
                b.Vehicle.LicensePlate,
                b.Vehicle.LocationCity,
                PrimaryImage = b.Vehicle.Images.OrderByDescending(i => i.IsPrimary).Select(i => i.ImageUrl).FirstOrDefault(),
                OwnerName = b.Vehicle.Owner.FullName,
                OwnerPhone = b.Vehicle.Owner.Phone,
                b.StartTime,
                b.EndTime,
                b.BaseAmount,
                b.PlatformFee,
                b.DepositAmount,
                b.TotalAmount,
                b.Status,
                b.HoldExpiresAt,
                b.CancelReason,
                b.CreatedAt,
                ContractId = b.Contract != null ? b.Contract.Id : (int?)null,
                ContractStatus = b.Contract != null ? b.Contract.Status : null,
                HasReview = b.Review != null
            })
            .ToListAsync();

        return Ok(list);
    }

    [Authorize(Roles = "Owner,Admin")]
    [HttpGet("api/owner/bookings")]
    public async Task<IActionResult> GetOwnerBookings()
    {
        var ownerId = CurrentUserId;
        var list = await _db.Bookings
            .Include(b => b.Vehicle)
            .Include(b => b.Renter)
            .Include(b => b.Contract)
            .Where(b => b.Vehicle.OwnerId == ownerId)
            .OrderByDescending(b => b.CreatedAt)
            .Select(b => new
            {
                b.Id,
                b.BookingCode,
                b.VehicleId,
                VehicleName = $"{b.Vehicle.Brand} {b.Vehicle.Model}",
                b.Vehicle.LicensePlate,
                RenterName = b.Renter.FullName,
                RenterPhone = b.Renter.Phone,
                RenterLicenseNo = b.Renter.DriverLicenseNo,
                b.StartTime,
                b.EndTime,
                b.TotalAmount,
                b.DepositAmount,
                b.Status,
                b.HoldExpiresAt,
                b.CancelReason,
                b.CreatedAt,
                ContractId = b.Contract != null ? b.Contract.Id : (int?)null,
                ContractStatus = b.Contract != null ? b.Contract.Status : null
            })
            .ToListAsync();

        return Ok(list);
    }

    [Authorize(Roles = "Owner,Admin")]
    [HttpGet("api/owner/schedule")]
    public async Task<IActionResult> GetOwnerUnifiedSchedule([FromQuery] int? vehicleId)
    {
        var ownerId = CurrentUserId;
        var myVehicleIds = await _db.Vehicles
            .Where(v => v.OwnerId == ownerId && (!vehicleId.HasValue || v.Id == vehicleId.Value))
            .Select(v => v.Id)
            .ToListAsync();

        var bookingEvents = await _db.Bookings
            .Include(b => b.Vehicle)
            .Include(b => b.Renter)
            .Include(b => b.Contract)
            .Where(b => myVehicleIds.Contains(b.VehicleId) && b.Status != "Cancelled")
            .Select(b => new
            {
                Id = $"booking-{b.Id}",
                EntityId = b.Id,
                Category = "Booking",
                Title = $"Thuê: {b.Vehicle.Brand} {b.Vehicle.Model} ({b.Renter.FullName})",
                ShortTitle = $"{b.Vehicle.Model} - {b.Renter.FullName}",
                VehicleName = $"{b.Vehicle.Brand} {b.Vehicle.Model}",
                b.Vehicle.LicensePlate,
                Subtitle = $"Khách thuê: {b.Renter.FullName} ({b.BookingCode})",
                Start = b.StartTime,
                End = b.EndTime,
                b.Status,
                b.VehicleId,
                ContractId = b.Contract != null ? b.Contract.Id : (int?)null,
                Amount = (decimal?)b.TotalAmount
            })
            .ToListAsync();

        var blockEvents = await _db.VehicleBlocks
            .Include(bl => bl.Vehicle)
            .Where(bl => myVehicleIds.Contains(bl.VehicleId))
            .Select(bl => new
            {
                Id = $"block-{bl.Id}",
                EntityId = bl.Id,
                Category = "Block",
                Title = $"Khóa bận: {bl.Vehicle.Brand} {bl.Vehicle.Model} ({bl.Reason})",
                ShortTitle = $"{bl.Vehicle.Model} - Khóa bận",
                VehicleName = $"{bl.Vehicle.Brand} {bl.Vehicle.Model}",
                bl.Vehicle.LicensePlate,
                Subtitle = bl.Reason ?? "Lịch bận cá nhân",
                Start = bl.StartTime,
                End = bl.EndTime,
                Status = "Blocked",
                bl.VehicleId,
                ContractId = (int?)null,
                Amount = (decimal?)null
            })
            .ToListAsync();

        var maintenanceEvents = await _db.MaintenanceRecords
            .Include(m => m.Vehicle)
            .Where(m => myVehicleIds.Contains(m.VehicleId) && m.Status != "Cancelled")
            .Select(m => new
            {
                Id = $"maint-{m.Id}",
                EntityId = m.Id,
                Category = "Maintenance",
                Title = $"Bảo dưỡng: {m.Vehicle.Brand} {m.Vehicle.Model} ({m.Title})",
                ShortTitle = $"{m.Vehicle.Model} - Bảo dưỡng",
                VehicleName = $"{m.Vehicle.Brand} {m.Vehicle.Model}",
                m.Vehicle.LicensePlate,
                Subtitle = string.IsNullOrWhiteSpace(m.GarageName) ? m.Title : $"{m.Title} ({m.GarageName})",
                Start = m.StartTime,
                End = m.EndTime,
                m.Status,
                m.VehicleId,
                ContractId = (int?)null,
                Amount = (decimal?)m.Cost
            })
            .ToListAsync();

        return Ok(bookingEvents.Concat(blockEvents).Concat(maintenanceEvents).OrderBy(e => e.Start));
    }

    [Authorize(Roles = "Owner,Admin")]
    [HttpPatch("api/owner/bookings/{id:int}/approve")]
    public async Task<IActionResult> ApproveBooking(int id)
    {
        var booking = await _db.Bookings.Include(b => b.Vehicle).FirstOrDefaultAsync(b => b.Id == id);
        if (booking is null) return NotFound();
        if (booking.Vehicle.OwnerId != CurrentUserId && !User.IsInRole("Admin")) return Forbid();
        if (booking.Status != "Pending") return BadRequest(new { message = "Chỉ có thể duyệt đơn đang chờ duyệt." });

        booking.Status = "Approved";
        booking.HoldExpiresAt = DateTime.UtcNow.AddMinutes(15);
        await _db.SaveChangesAsync();

        return Ok(new { booking.Id, booking.Status, booking.HoldExpiresAt });
    }

    [Authorize(Roles = "Owner,Admin")]
    [HttpPatch("api/owner/bookings/{id:int}/reject")]
    public async Task<IActionResult> RejectBooking(int id, [FromBody] RejectOrCancelRequest? req)
    {
        var booking = await _db.Bookings.Include(b => b.Vehicle).FirstOrDefaultAsync(b => b.Id == id);
        if (booking is null) return NotFound();
        if (booking.Vehicle.OwnerId != CurrentUserId && !User.IsInRole("Admin")) return Forbid();
        if (booking.Status is not ("Pending" or "Approved"))
            return BadRequest(new { message = "Không thể từ chối đơn ở trạng thái hiện tại." });

        booking.Status = "Cancelled";
        booking.CancelReason = req?.Reason ?? "Chủ xe từ chối yêu cầu đặt xe.";
        await _db.SaveChangesAsync();

        return Ok(new { booking.Id, booking.Status });
    }

    [Authorize]
    [HttpPost("api/bookings/{id:int}/pay-deposit")]
    public async Task<IActionResult> PayDeposit(int id, [FromBody] PayDepositRequest? req)
    {
        var booking = await _db.Bookings
            .Include(b => b.Vehicle)
            .Include(b => b.Contract)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (booking is null) return NotFound();
        if (booking.RenterId != CurrentUserId && !User.IsInRole("Admin")) return Forbid();
        if (booking.Status != "Approved")
            return BadRequest(new { message = "Đơn đặt xe cần ở trạng thái đã duyệt để thanh toán cọc." });

        if (booking.HoldExpiresAt.HasValue && booking.HoldExpiresAt < DateTime.UtcNow)
        {
            booking.Status = "Cancelled";
            booking.CancelReason = "Hết hạn giữ chỗ 15 phút.";
            await _db.SaveChangesAsync();
            return BadRequest(new { message = "Đơn đã hết hạn 15 phút giữ chỗ. Vui lòng đặt lại." });
        }

        booking.Status = "Confirmed";
        booking.HoldExpiresAt = null;

        _db.Payments.Add(new Payment
        {
            BookingId = booking.Id,
            Amount = booking.DepositAmount,
            PaymentType = "Deposit",
            Method = req?.Method ?? "Mock",
            Status = "Success",
            PaidAt = DateTime.UtcNow
        });

        if (booking.Contract is null)
        {
            _db.Contracts.Add(new Contract
            {
                BookingId = booking.Id,
                ContractNumber = $"HD-{booking.BookingCode}",
                TermsSnapshot = $"Hợp đồng thuê xe tự lái Vi Vu cho xe {booking.Vehicle.Brand} {booking.Vehicle.Model} ({booking.Vehicle.LicensePlate}). Giới hạn 300km/ngày, vượt km 5.000đ/km, quá giờ 100.000đ/giờ. Người thuê cam kết sử dụng xe đúng mục đích và tuân thủ pháp luật.",
                Status = "Draft"
            });
        }

        await _db.SaveChangesAsync();
        return Ok(new { message = "Thanh toán cọc thành công và đã khởi tạo hợp đồng điện tử.", booking.Id, booking.Status });
    }

    [Authorize]
    [HttpPatch("api/bookings/{id:int}/cancel")]
    public async Task<IActionResult> CancelBooking(int id, [FromBody] RejectOrCancelRequest? req)
    {
        var booking = await _db.Bookings.Include(b => b.Vehicle).FirstOrDefaultAsync(b => b.Id == id);
        if (booking is null) return NotFound();

        var isOwner = booking.Vehicle.OwnerId == CurrentUserId;
        var isRenter = booking.RenterId == CurrentUserId;
        if (!isOwner && !isRenter && !User.IsInRole("Admin")) return Forbid();

        if (booking.Status is "InProgress" or "Completed" or "Cancelled")
            return BadRequest(new { message = "Không thể hủy đơn ở trạng thái hiện tại." });

        booking.Status = "Cancelled";
        booking.CancelReason = req?.Reason ?? (isRenter ? "Người thuê chủ động hủy đơn." : "Chủ xe hủy đơn.");
        await _db.SaveChangesAsync();

        return Ok(new { booking.Id, booking.Status });
    }
}
