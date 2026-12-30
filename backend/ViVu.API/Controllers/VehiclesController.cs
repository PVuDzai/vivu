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
public class VehiclesController : ControllerBase
{
    private readonly AppDbContext _db;

    public VehiclesController(AppDbContext db)
    {
        _db = db;
    }

    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet("api/vehicles")]
    public async Task<IActionResult> SearchVehicles(
        [FromQuery] string? search,
        [FromQuery] string? bodyType,
        [FromQuery] int? seats,
        [FromQuery] string? transmission,
        [FromQuery] string? city,
        [FromQuery] decimal? minPrice,
        [FromQuery] decimal? maxPrice,
        [FromQuery] DateTime? startTime,
        [FromQuery] DateTime? endTime,
        [FromQuery] string? sort = "newest",
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 12)
    {
        var query = _db.Vehicles
            .Include(v => v.Images)
            .Include(v => v.Owner)
            .Include(v => v.Reviews)
            .Where(v => v.ApprovalStatus == "Approved" && v.Status == "Active")
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var kw = search.Trim().ToLower();
            query = query.Where(v =>
                v.Brand.ToLower().Contains(kw) ||
                v.Model.ToLower().Contains(kw) ||
                v.LocationCity.ToLower().Contains(kw));
        }

        if (!string.IsNullOrWhiteSpace(bodyType))
            query = query.Where(v => v.BodyType == bodyType);

        if (seats.HasValue)
            query = query.Where(v => v.Seats == seats.Value);

        if (!string.IsNullOrWhiteSpace(transmission))
            query = query.Where(v => v.Transmission == transmission);

        if (!string.IsNullOrWhiteSpace(city))
            query = query.Where(v => v.LocationCity == city);

        if (minPrice.HasValue)
            query = query.Where(v => v.PricePerDay >= minPrice.Value);

        if (maxPrice.HasValue)
            query = query.Where(v => v.PricePerDay <= maxPrice.Value);

        // Lọc xe thực sự trống lịch từ 3 nguồn (Bookings, VehicleBlocks, MaintenanceRecords)
        if (startTime.HasValue && endTime.HasValue && endTime > startTime)
        {
            var reqStart = startTime.Value;
            var reqEnd = endTime.Value;

            query = query.Where(v =>
                !v.Bookings.Any(b =>
                    AvailabilityService.BlockingBookingStatuses.Contains(b.Status) &&
                    reqStart < b.EndTime.AddHours(2) &&
                    reqEnd > b.StartTime) &&
                !v.Blocks.Any(bl =>
                    reqStart < bl.EndTime &&
                    reqEnd > bl.StartTime) &&
                !v.MaintenanceRecords.Any(m =>
                    AvailabilityService.BlockingMaintenanceStatuses.Contains(m.Status) &&
                    reqStart < m.EndTime &&
                    reqEnd > m.StartTime));
        }

        query = sort switch
        {
            "price_asc" => query.OrderBy(v => (double)v.PricePerDay),
            "price_desc" => query.OrderByDescending(v => (double)v.PricePerDay),
            "rating" => query.OrderByDescending(v => v.Reviews.Any() ? v.Reviews.Average(r => r.Rating) : 0),
            _ => query.OrderByDescending(v => v.CreatedAt)
        };

        var total = await query.CountAsync();
        var items = await query
            .Skip((Math.Max(1, page) - 1) * pageSize)
            .Take(pageSize)
            .Select(v => new
            {
                v.Id,
                v.LicensePlate,
                v.Brand,
                v.Model,
                v.Year,
                v.BodyType,
                v.Seats,
                v.Transmission,
                v.PricePerDay,
                v.WeekendPrice,
                v.LocationCity,
                v.PickupAddress,
                v.Description,
                v.CurrentOdoKm,
                OwnerName = v.Owner.FullName,
                PrimaryImage = v.Images.OrderByDescending(i => i.IsPrimary).Select(i => i.ImageUrl).FirstOrDefault(),
                ReviewCount = v.Reviews.Count,
                AverageRating = v.Reviews.Any() ? Math.Round(v.Reviews.Average(r => r.Rating), 1) : (double?)null
            })
            .ToListAsync();

        return Ok(new { total, page, pageSize, items });
    }

    [HttpGet("api/vehicles/{id:int}")]
    public async Task<IActionResult> GetVehicleDetail(int id)
    {
        var v = await _db.Vehicles
            .Include(x => x.Images)
            .Include(x => x.Owner)
            .Include(x => x.Reviews).ThenInclude(r => r.Renter)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (v is null) return NotFound(new { message = "Không tìm thấy xe." });

        return Ok(new
        {
            v.Id,
            v.OwnerId,
            OwnerName = v.Owner.FullName,
            OwnerPhone = v.Owner.Phone,
            v.LicensePlate,
            v.Brand,
            v.Model,
            v.Year,
            v.BodyType,
            v.Seats,
            v.Transmission,
            v.PricePerDay,
            v.WeekendPrice,
            v.LocationCity,
            v.PickupAddress,
            v.Description,
            v.CurrentOdoKm,
            v.LastMaintenanceOdoKm,
            v.MaintenanceIntervalKm,
            v.NextInspectionDate,
            v.ApprovalStatus,
            v.Status,
            Images = v.Images.OrderByDescending(i => i.IsPrimary).Select(i => new { i.Id, i.ImageUrl, i.IsPrimary }),
            ReviewCount = v.Reviews.Count,
            AverageRating = v.Reviews.Any() ? Math.Round(v.Reviews.Average(r => r.Rating), 1) : (double?)null,
            Reviews = v.Reviews.OrderByDescending(r => r.CreatedAt).Select(r => new
            {
                r.Id,
                r.Rating,
                r.Comment,
                r.CreatedAt,
                RenterName = r.Renter.FullName
            })
        });
    }

    [HttpGet("api/vehicles/{id:int}/availability")]
    public async Task<IActionResult> GetVehicleAvailability(int id, [FromQuery] DateTime? from, [FromQuery] DateTime? to)
    {
        var startRange = from ?? DateTime.UtcNow.Date.AddDays(-7);
        var endRange = to ?? DateTime.UtcNow.Date.AddMonths(3);

        var bookings = await _db.Bookings
            .Where(b => b.VehicleId == id &&
                        AvailabilityService.BlockingBookingStatuses.Contains(b.Status) &&
                        b.EndTime >= startRange && b.StartTime <= endRange)
            .Select(b => new { Type = "Booking", Title = "Đã có lịch thuê", b.StartTime, b.EndTime })
            .ToListAsync();

        var blocks = await _db.VehicleBlocks
            .Where(bl => bl.VehicleId == id && bl.EndTime >= startRange && bl.StartTime <= endRange)
            .Select(bl => new { Type = "Block", Title = "Chủ xe khóa lịch", bl.StartTime, bl.EndTime })
            .ToListAsync();

        var maintenances = await _db.MaintenanceRecords
            .Where(m => m.VehicleId == id &&
                        AvailabilityService.BlockingMaintenanceStatuses.Contains(m.Status) &&
                        m.EndTime >= startRange && m.StartTime <= endRange)
            .Select(m => new { Type = "Maintenance", Title = "Bảo dưỡng xe", m.StartTime, m.EndTime })
            .ToListAsync();

        var busyRanges = bookings.Concat(blocks).Concat(maintenances).OrderBy(x => x.StartTime);
        return Ok(busyRanges);
    }

    // --- OWNER ENDPOINTS ---

    [Authorize(Roles = "Owner,Admin")]
    [HttpGet("api/owner/vehicles")]
    public async Task<IActionResult> GetOwnerVehicles()
    {
        var ownerId = CurrentUserId;
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        var vehicles = await _db.Vehicles
            .Include(v => v.Images)
            .Include(v => v.Blocks)
            .Where(v => v.OwnerId == ownerId)
            .OrderByDescending(v => v.CreatedAt)
            .ToListAsync();

        var result = vehicles.Select(v => new
        {
            v.Id,
            v.LicensePlate,
            v.Brand,
            v.Model,
            v.Year,
            v.BodyType,
            v.Seats,
            v.Transmission,
            v.PricePerDay,
            v.WeekendPrice,
            v.LocationCity,
            v.PickupAddress,
            v.Description,
            v.CurrentOdoKm,
            v.LastMaintenanceOdoKm,
            v.MaintenanceIntervalKm,
            v.NextInspectionDate,
            v.ApprovalStatus,
            v.Status,
            PrimaryImage = v.Images.OrderByDescending(i => i.IsPrimary).Select(i => i.ImageUrl).FirstOrDefault(),
            NeedsOdoMaintenance = (v.CurrentOdoKm - v.LastMaintenanceOdoKm) >= v.MaintenanceIntervalKm,
            NeedsInspectionSoon = v.NextInspectionDate.HasValue && v.NextInspectionDate.Value <= today.AddDays(30),
            Blocks = v.Blocks.OrderByDescending(b => b.StartTime).Select(b => new { b.Id, b.StartTime, b.EndTime, b.Reason })
        });

        return Ok(result);
    }

    [Authorize(Roles = "Owner,Admin")]
    [HttpPost("api/owner/vehicles")]
    public async Task<IActionResult> CreateVehicle([FromBody] VehicleUpsertRequest req)
    {
        var plate = req.LicensePlate.Trim().ToUpperInvariant();
        if (await _db.Vehicles.AnyAsync(v => v.LicensePlate == plate))
            return Conflict(new { message = "Biển số xe này đã tồn tại trên hệ thống." });

        var vehicle = new Vehicle
        {
            OwnerId = CurrentUserId,
            LicensePlate = plate,
            Brand = req.Brand.Trim(),
            Model = req.Model.Trim(),
            Year = req.Year,
            BodyType = req.BodyType,
            Seats = req.Seats,
            Transmission = req.Transmission,
            PricePerDay = req.PricePerDay,
            WeekendPrice = req.WeekendPrice,
            LocationCity = req.LocationCity.Trim(),
            PickupAddress = req.PickupAddress?.Trim(),
            Description = req.Description?.Trim(),
            CurrentOdoKm = req.CurrentOdoKm,
            LastMaintenanceOdoKm = req.LastMaintenanceOdoKm,
            MaintenanceIntervalKm = req.MaintenanceIntervalKm > 0 ? req.MaintenanceIntervalKm : 5000,
            NextInspectionDate = req.NextInspectionDate,
            ApprovalStatus = User.IsInRole("Admin") ? "Approved" : "Pending",
            Status = "Active"
        };

        if (!string.IsNullOrWhiteSpace(req.PrimaryImageUrl))
        {
            vehicle.Images.Add(new VehicleImage { ImageUrl = req.PrimaryImageUrl.Trim(), IsPrimary = true });
        }

        _db.Vehicles.Add(vehicle);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetVehicleDetail), new { id = vehicle.Id }, new { vehicle.Id, vehicle.ApprovalStatus });
    }

    [Authorize(Roles = "Owner,Admin")]
    [HttpPut("api/owner/vehicles/{id:int}")]
    public async Task<IActionResult> UpdateVehicle(int id, [FromBody] VehicleUpsertRequest req)
    {
        var vehicle = await _db.Vehicles.Include(v => v.Images).FirstOrDefaultAsync(v => v.Id == id);
        if (vehicle is null) return NotFound();
        if (vehicle.OwnerId != CurrentUserId && !User.IsInRole("Admin")) return Forbid();

        vehicle.Brand = req.Brand.Trim();
        vehicle.Model = req.Model.Trim();
        vehicle.Year = req.Year;
        vehicle.BodyType = req.BodyType;
        vehicle.Seats = req.Seats;
        vehicle.Transmission = req.Transmission;
        vehicle.PricePerDay = req.PricePerDay;
        vehicle.WeekendPrice = req.WeekendPrice;
        vehicle.LocationCity = req.LocationCity.Trim();
        vehicle.PickupAddress = req.PickupAddress?.Trim();
        vehicle.Description = req.Description?.Trim();
        vehicle.CurrentOdoKm = req.CurrentOdoKm;
        vehicle.LastMaintenanceOdoKm = req.LastMaintenanceOdoKm;
        vehicle.MaintenanceIntervalKm = req.MaintenanceIntervalKm > 0 ? req.MaintenanceIntervalKm : 5000;
        vehicle.NextInspectionDate = req.NextInspectionDate;
        if (!string.IsNullOrWhiteSpace(req.Status)) vehicle.Status = req.Status;

        if (!string.IsNullOrWhiteSpace(req.PrimaryImageUrl))
        {
            var primary = vehicle.Images.FirstOrDefault(i => i.IsPrimary);
            if (primary is not null) primary.ImageUrl = req.PrimaryImageUrl.Trim();
            else vehicle.Images.Add(new VehicleImage { ImageUrl = req.PrimaryImageUrl.Trim(), IsPrimary = true });
        }

        await _db.SaveChangesAsync();
        return Ok(new { message = "Cập nhật thông tin xe thành công." });
    }

    [Authorize(Roles = "Owner,Admin")]
    [HttpDelete("api/owner/vehicles/{id:int}")]
    public async Task<IActionResult> HideVehicle(int id)
    {
        var vehicle = await _db.Vehicles.FindAsync(id);
        if (vehicle is null) return NotFound();
        if (vehicle.OwnerId != CurrentUserId && !User.IsInRole("Admin")) return Forbid();

        vehicle.Status = "Hidden";
        await _db.SaveChangesAsync();
        return Ok(new { message = "Đã ẩn xe khỏi danh sách tìm kiếm." });
    }

    [Authorize(Roles = "Owner,Admin")]
    [HttpPost("api/owner/vehicles/{id:int}/blocks")]
    public async Task<IActionResult> AddBlock(int id, [FromBody] VehicleBlockRequest req)
    {
        var vehicle = await _db.Vehicles.FindAsync(id);
        if (vehicle is null) return NotFound();
        if (vehicle.OwnerId != CurrentUserId && !User.IsInRole("Admin")) return Forbid();
        if (req.EndTime <= req.StartTime) return BadRequest(new { message = "Thời gian kết thúc phải sau thời gian bắt đầu." });

        var conflict = await _db.Bookings.AnyAsync(b =>
            b.VehicleId == id &&
            AvailabilityService.BlockingBookingStatuses.Contains(b.Status) &&
            req.StartTime < b.EndTime && req.EndTime > b.StartTime);

        if (conflict)
            return Conflict(new { message = "Không thể khóa lịch vì đang trùng đơn đặt xe của khách." });

        var block = new VehicleBlock
        {
            VehicleId = id,
            StartTime = req.StartTime,
            EndTime = req.EndTime,
            Reason = req.Reason?.Trim() ?? "Lịch bận cá nhân"
        };

        _db.VehicleBlocks.Add(block);
        await _db.SaveChangesAsync();
        return Created("", block);
    }

    [Authorize(Roles = "Owner,Admin")]
    [HttpDelete("api/owner/blocks/{blockId:int}")]
    public async Task<IActionResult> DeleteBlock(int blockId)
    {
        var block = await _db.VehicleBlocks.Include(b => b.Vehicle).FirstOrDefaultAsync(b => b.Id == blockId);
        if (block is null) return NotFound();
        if (block.Vehicle.OwnerId != CurrentUserId && !User.IsInRole("Admin")) return Forbid();

        _db.VehicleBlocks.Remove(block);
        await _db.SaveChangesAsync();
        return Ok(new { message = "Đã xóa lịch khóa bận." });
    }
}
