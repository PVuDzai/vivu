using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ViVu.API.Data;
using ViVu.API.DTOs;
using ViVu.API.Models;

namespace ViVu.API.Controllers;

[ApiController]
[Route("api/reviews")]
public class ReviewsController : ControllerBase
{
    private readonly AppDbContext _db;

    public ReviewsController(AppDbContext db)
    {
        _db = db;
    }

    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> CreateReview([FromBody] CreateReviewRequest req)
    {
        var booking = await _db.Bookings.Include(b => b.Review).FirstOrDefaultAsync(b => b.Id == req.BookingId);
        if (booking is null) return NotFound(new { message = "Không tìm thấy đơn đặt xe." });
        if (booking.RenterId != CurrentUserId) return Forbid();
        if (booking.Status != "Completed")
            return BadRequest(new { message = "Chỉ có thể đánh giá sau khi chuyến đi đã hoàn tất." });
        if (booking.Review is not null)
            return Conflict(new { message = "Chuyến đi này đã được đánh giá." });

        var review = new Review
        {
            BookingId = booking.Id,
            VehicleId = booking.VehicleId,
            RenterId = CurrentUserId,
            Rating = req.Rating,
            Comment = req.Comment?.Trim()
        };

        _db.Reviews.Add(review);
        await _db.SaveChangesAsync();
        return Created("", review);
    }
}
