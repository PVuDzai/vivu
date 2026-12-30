using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ViVu.API.Data;
using ViVu.API.DTOs;
using ViVu.API.Models;
using ViVu.API.Services;

namespace ViVu.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly JwtService _jwt;

    public AuthController(AppDbContext db, JwtService jwt)
    {
        _db = db;
        _jwt = jwt;
    }

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register([FromBody] RegisterRequest req)
    {
        var username = req.Username.Trim().ToLowerInvariant();
        var email = req.Email.Trim().ToLowerInvariant();

        if (await _db.Users.AnyAsync(u => u.Username == username))
            return Conflict(new { message = "Tên đăng nhập đã tồn tại." });

        if (await _db.Users.AnyAsync(u => u.Email == email))
            return Conflict(new { message = "Email đã được đăng ký." });

        var user = new User
        {
            Username = username,
            Email = email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.Password),
            FullName = req.FullName.Trim(),
            Phone = req.Phone?.Trim(),
            Role = "Renter",
            KycStatus = "Unverified"
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        var token = _jwt.GenerateToken(user);
        return Created("", new AuthResponse(token, ToProfileDto(user)));
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login([FromBody] LoginRequest req)
    {
        var key = req.Username.Trim().ToLowerInvariant();
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Username == key || u.Email == key);

        if (user is null || !BCrypt.Net.BCrypt.Verify(req.Password, user.PasswordHash))
            return Unauthorized(new { message = "Sai tên đăng nhập hoặc mật khẩu." });

        if (!user.IsActive)
            return StatusCode(403, new { message = "Tài khoản đang bị tạm khóa." });

        var token = _jwt.GenerateToken(user);
        return Ok(new AuthResponse(token, ToProfileDto(user)));
    }

    public static UserProfileDto ToProfileDto(User u) => new(
        u.Id, u.Username, u.Email, u.FullName, u.Phone, u.Role,
        u.DriverLicenseNo, u.IdCardNo, u.KycFrontImageUrl, u.KycLicenseImageUrl,
        u.KycStatus, u.IsActive, u.CreatedAt
    );
}
