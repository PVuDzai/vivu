using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ViVu.API.Data;
using ViVu.API.DTOs;

namespace ViVu.API.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    private readonly AppDbContext _db;

    public AdminController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet("analytics/overview")]
    public async Task<IActionResult> GetOverview()
    {
        var totalUsers = await _db.Users.CountAsync();
        var pendingKyc = await _db.Users.CountAsync(u => u.KycStatus == "Pending");
        var totalVehicles = await _db.Vehicles.CountAsync(v => v.ApprovalStatus == "Approved");
        var pendingVehicles = await _db.Vehicles.CountAsync(v => v.ApprovalStatus == "Pending");
        var totalBookings = await _db.Bookings.CountAsync();
        var completedBookings = await _db.Bookings.CountAsync(b => b.Status == "Completed");
        var cancelledBookings = await _db.Bookings.CountAsync(b => b.Status == "Cancelled");
        var revenueList = await _db.Bookings
            .Where(b => b.Status == "Confirmed" || b.Status == "InProgress" || b.Status == "Completed")
            .Select(b => b.PlatformFee)
            .ToListAsync();
        var platformRevenue = revenueList.Sum();

        return Ok(new
        {
            totalUsers,
            pendingKyc,
            totalVehicles,
            pendingVehicles,
            totalBookings,
            completedBookings,
            cancelledBookings,
            platformRevenue
        });
    }

    [HttpGet("kyc/pending")]
    public async Task<IActionResult> GetPendingKyc()
    {
        var users = await _db.Users
            .Where(u => u.KycStatus == "Pending")
            .OrderByDescending(u => u.CreatedAt)
            .Select(u => AuthController.ToProfileDto(u))
            .ToListAsync();

        return Ok(users);
    }

    [HttpPatch("kyc/{userId:int}")]
    public async Task<IActionResult> DecideKyc(int userId, [FromBody] ApprovalDecisionRequest req)
    {
        var user = await _db.Users.FindAsync(userId);
        if (user is null) return NotFound();

        user.KycStatus = req.Decision.Equals("Approve", StringComparison.OrdinalIgnoreCase)
            ? "Verified"
            : "Rejected";

        await _db.SaveChangesAsync();
        return Ok(new { user.Id, user.KycStatus });
    }

    [HttpGet("vehicles/pending")]
    public async Task<IActionResult> GetPendingVehicles()
    {
        var vehicles = await _db.Vehicles
            .Include(v => v.Owner)
            .Include(v => v.Images)
            .Where(v => v.ApprovalStatus == "Pending")
            .OrderByDescending(v => v.CreatedAt)
            .Select(v => new
            {
                v.Id,
                v.LicensePlate,
                v.Brand,
                v.Model,
                v.Year,
                v.BodyType,
                v.Seats,
                v.PricePerDay,
                v.LocationCity,
                OwnerName = v.Owner.FullName,
                PrimaryImage = v.Images.OrderByDescending(i => i.IsPrimary).Select(i => i.ImageUrl).FirstOrDefault(),
                v.CreatedAt
            })
            .ToListAsync();

        return Ok(vehicles);
    }

    [HttpPatch("vehicles/{id:int}/approval")]
    public async Task<IActionResult> DecideVehicle(int id, [FromBody] ApprovalDecisionRequest req)
    {
        var vehicle = await _db.Vehicles.FindAsync(id);
        if (vehicle is null) return NotFound();

        vehicle.ApprovalStatus = req.Decision.Equals("Approve", StringComparison.OrdinalIgnoreCase)
            ? "Approved"
            : "Rejected";

        await _db.SaveChangesAsync();
        return Ok(new { vehicle.Id, vehicle.ApprovalStatus });
    }

    [HttpGet("users")]
    public async Task<IActionResult> GetAllUsers()
    {
        var users = await _db.Users
            .OrderByDescending(u => u.CreatedAt)
            .Select(u => AuthController.ToProfileDto(u))
            .ToListAsync();

        return Ok(users);
    }

    [HttpPatch("users/{id:int}/toggle-active")]
    public async Task<IActionResult> ToggleUserActive(int id)
    {
        var user = await _db.Users.FindAsync(id);
        if (user is null) return NotFound();
        if (user.Role == "Admin") return BadRequest(new { message = "Không thể khóa tài khoản Admin." });

        user.IsActive = !user.IsActive;
        await _db.SaveChangesAsync();
        return Ok(new { user.Id, user.IsActive });
    }
}
