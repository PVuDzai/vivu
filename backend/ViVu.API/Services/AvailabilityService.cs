using Microsoft.EntityFrameworkCore;
using ViVu.API.Data;
using ViVu.API.DTOs;
using ViVu.API.Models;

namespace ViVu.API.Services;

public class AvailabilityService
{
    private readonly AppDbContext _db;

    public static readonly string[] BlockingBookingStatuses =
        ["Pending", "Approved", "Confirmed", "InProgress"];

    public static readonly string[] BlockingMaintenanceStatuses =
        ["Scheduled", "InProgress"];

    public AvailabilityService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<(bool IsAvailable, string? ConflictReason)> CheckAvailabilityAsync(
        int vehicleId,
        DateTime startTime,
        DateTime endTime,
        int? ignoreBookingId = null,
        int? ignoreMaintenanceId = null)
    {
        // Cộng 2 giờ đệm sau chuyến thuê để vệ sinh & kiểm tra xe
        var hasBookingConflict = await _db.Bookings.AnyAsync(b =>
            b.VehicleId == vehicleId &&
            (!ignoreBookingId.HasValue || b.Id != ignoreBookingId.Value) &&
            BlockingBookingStatuses.Contains(b.Status) &&
            startTime < b.EndTime.AddHours(2) &&
            endTime > b.StartTime);

        if (hasBookingConflict)
            return (false, "Xe đã có lịch đặt trong khoảng thời gian này.");

        var hasBlockConflict = await _db.VehicleBlocks.AnyAsync(bl =>
            bl.VehicleId == vehicleId &&
            startTime < bl.EndTime &&
            endTime > bl.StartTime);

        if (hasBlockConflict)
            return (false, "Chủ xe đã khóa lịch bận cá nhân trong khoảng thời gian này.");

        var hasMaintenanceConflict = await _db.MaintenanceRecords.AnyAsync(m =>
            m.VehicleId == vehicleId &&
            (!ignoreMaintenanceId.HasValue || m.Id != ignoreMaintenanceId.Value) &&
            BlockingMaintenanceStatuses.Contains(m.Status) &&
            startTime < m.EndTime &&
            endTime > m.StartTime);

        if (hasMaintenanceConflict)
            return (false, "Xe có lịch bảo dưỡng trong khoảng thời gian này.");

        return (true, null);
    }

    public PricePreviewResponse CalculatePrice(Vehicle vehicle, DateTime startTime, DateTime endTime, bool isAvailable, string? conflictReason)
    {
        var totalHours = (endTime - startTime).TotalHours;
        var totalDays = Math.Max(1, (int)Math.Ceiling(totalHours / 24.0));

        int weekdayDays = 0;
        int weekendDays = 0;

        for (int i = 0; i < totalDays; i++)
        {
            var day = startTime.Date.AddDays(i).DayOfWeek;
            if (day is DayOfWeek.Saturday or DayOfWeek.Sunday)
                weekendDays++;
            else
                weekdayDays++;
        }

        var weekendRate = vehicle.WeekendPrice ?? vehicle.PricePerDay;
        var baseAmount = (weekdayDays * vehicle.PricePerDay) + (weekendDays * weekendRate);
        var platformFee = Math.Round(baseAmount * 0.10m, 0);
        var totalAmount = baseAmount + platformFee;
        var depositAmount = Math.Round(totalAmount * 0.30m, 0);

        return new PricePreviewResponse(
            totalDays,
            weekdayDays,
            weekendDays,
            baseAmount,
            platformFee,
            depositAmount,
            totalAmount,
            isAvailable,
            conflictReason
        );
    }
}
