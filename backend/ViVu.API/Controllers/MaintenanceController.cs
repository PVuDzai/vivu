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
[Route("api/owner/maintenance")]
[Authorize(Roles = "Owner,Admin")]
public class MaintenanceController : ControllerBase
{
    private readonly AppDbContext _db;

    public MaintenanceController(AppDbContext db)
    {
        _db = db;
    }

    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<IActionResult> GetOwnerMaintenance([FromQuery] int? vehicleId)
    {
        var ownerId = CurrentUserId;
        var records = await _db.MaintenanceRecords
            .Include(m => m.Vehicle)
            .Where(m => m.Vehicle.OwnerId == ownerId && (!vehicleId.HasValue || m.VehicleId == vehicleId.Value))
            .OrderByDescending(m => m.StartTime)
            .Select(m => new
            {
                m.Id,
                m.VehicleId,
                VehicleName = $"{m.Vehicle.Brand} {m.Vehicle.Model}",
                m.Vehicle.LicensePlate,
                m.Type,
                m.Title,
                m.Description,
                m.StartTime,
                m.EndTime,
                m.OdoAtMaintenance,
                m.Cost,
                m.GarageName,
                m.Status,
                m.CreatedAt
            })
            .ToListAsync();

        return Ok(records);
    }

    [HttpGet("alerts")]
    public async Task<IActionResult> GetMaintenanceAlerts()
    {
        var ownerId = CurrentUserId;
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var soon = today.AddDays(30);

        var vehicles = await _db.Vehicles
            .Where(v => v.OwnerId == ownerId)
            .ToListAsync();

        var alerts = vehicles
            .Where(v =>
                (v.CurrentOdoKm - v.LastMaintenanceOdoKm) >= v.MaintenanceIntervalKm ||
                (v.NextInspectionDate.HasValue && v.NextInspectionDate.Value <= soon))
            .Select(v => new
            {
                VehicleId = v.Id,
                VehicleName = $"{v.Brand} {v.Model}",
                v.LicensePlate,
                v.CurrentOdoKm,
                v.LastMaintenanceOdoKm,
                v.MaintenanceIntervalKm,
                KmSinceLastMaintenance = v.CurrentOdoKm - v.LastMaintenanceOdoKm,
                OdoDue = (v.CurrentOdoKm - v.LastMaintenanceOdoKm) >= v.MaintenanceIntervalKm,
                v.NextInspectionDate,
                InspectionDue = v.NextInspectionDate.HasValue && v.NextInspectionDate.Value <= soon
            });

        return Ok(alerts);
    }

    [HttpPost("/api/owner/vehicles/{vehicleId:int}/maintenance")]
    public async Task<IActionResult> CreateMaintenance(int vehicleId, [FromBody] MaintenanceUpsertRequest req)
    {
        var vehicle = await _db.Vehicles.FindAsync(vehicleId);
        if (vehicle is null) return NotFound();
        if (vehicle.OwnerId != CurrentUserId && !User.IsInRole("Admin")) return Forbid();
        if (req.EndTime <= req.StartTime) return BadRequest(new { message = "Thời gian kết thúc phải sau thời gian bắt đầu." });

        // Cảnh báo nếu khung giờ bảo dưỡng trùng với Booking đang hiệu lực
        var conflictBooking = await _db.Bookings.FirstOrDefaultAsync(b =>
            b.VehicleId == vehicleId &&
            AvailabilityService.BlockingBookingStatuses.Contains(b.Status) &&
            req.StartTime < b.EndTime && req.EndTime > b.StartTime);

        if (conflictBooking is not null)
            return Conflict(new { message = $"Khung giờ bảo dưỡng bị trùng với đơn thuê {conflictBooking.BookingCode}." });

        var status = string.IsNullOrWhiteSpace(req.Status) ? "Scheduled" : req.Status;
        var record = new MaintenanceRecord
        {
            VehicleId = vehicleId,
            Type = req.Type,
            Title = req.Title.Trim(),
            Description = req.Description?.Trim(),
            StartTime = req.StartTime,
            EndTime = req.EndTime,
            OdoAtMaintenance = req.OdoAtMaintenance ?? vehicle.CurrentOdoKm,
            Cost = Math.Max(0, req.Cost),
            GarageName = req.GarageName?.Trim(),
            Status = status
        };

        if (status == "Completed")
        {
            var odo = req.OdoAtMaintenance ?? vehicle.CurrentOdoKm;
            vehicle.CurrentOdoKm = Math.Max(vehicle.CurrentOdoKm, odo);
            vehicle.LastMaintenanceOdoKm = odo;
            if (req.NewNextInspectionDate.HasValue) vehicle.NextInspectionDate = req.NewNextInspectionDate;
        }

        _db.MaintenanceRecords.Add(record);
        await _db.SaveChangesAsync();

        return Created("", record);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateMaintenance(int id, [FromBody] MaintenanceUpsertRequest req)
    {
        var record = await _db.MaintenanceRecords.Include(m => m.Vehicle).FirstOrDefaultAsync(m => m.Id == id);
        if (record is null) return NotFound();
        if (record.Vehicle.OwnerId != CurrentUserId && !User.IsInRole("Admin")) return Forbid();

        record.Type = req.Type;
        record.Title = req.Title.Trim();
        record.Description = req.Description?.Trim();
        record.StartTime = req.StartTime;
        record.EndTime = req.EndTime;
        record.OdoAtMaintenance = req.OdoAtMaintenance ?? record.Vehicle.CurrentOdoKm;
        record.Cost = Math.Max(0, req.Cost);
        record.GarageName = req.GarageName?.Trim();
        if (!string.IsNullOrWhiteSpace(req.Status)) record.Status = req.Status;

        if (record.Status == "Completed")
        {
            var odo = record.OdoAtMaintenance ?? record.Vehicle.CurrentOdoKm;
            record.Vehicle.CurrentOdoKm = Math.Max(record.Vehicle.CurrentOdoKm, odo);
            record.Vehicle.LastMaintenanceOdoKm = odo;
            if (req.NewNextInspectionDate.HasValue)
                record.Vehicle.NextInspectionDate = req.NewNextInspectionDate;
        }

        await _db.SaveChangesAsync();
        return Ok(new { message = "Đã cập nhật phiếu bảo dưỡng.", record.Id, record.Status });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteMaintenance(int id)
    {
        var record = await _db.MaintenanceRecords.Include(m => m.Vehicle).FirstOrDefaultAsync(m => m.Id == id);
        if (record is null) return NotFound();
        if (record.Vehicle.OwnerId != CurrentUserId && !User.IsInRole("Admin")) return Forbid();

        _db.MaintenanceRecords.Remove(record);
        await _db.SaveChangesAsync();
        return Ok(new { message = "Đã xóa phiếu bảo dưỡng." });
    }
}
