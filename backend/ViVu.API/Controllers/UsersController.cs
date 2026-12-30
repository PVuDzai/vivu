using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ViVu.API.Data;
using ViVu.API.DTOs;
using ViVu.API.Services;

namespace ViVu.API.Controllers;

[ApiController]
[Route("api/users")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly JwtService _jwt;
    private readonly IWebHostEnvironment _env;

    public UsersController(AppDbContext db, JwtService jwt, IWebHostEnvironment env)
    {
        _db = db;
        _jwt = jwt;
        _env = env;
    }

    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet("me")]
    public async Task<ActionResult<UserProfileDto>> GetMe()
    {
        var user = await _db.Users.FindAsync(CurrentUserId);
        if (user is null) return NotFound();
        return Ok(AuthController.ToProfileDto(user));
    }

    [HttpPut("me")]
    public async Task<ActionResult<UserProfileDto>> UpdateProfile([FromBody] UpdateProfileRequest req)
    {
        var user = await _db.Users.FindAsync(CurrentUserId);
        if (user is null) return NotFound();

        user.FullName = req.FullName.Trim();
        user.Phone = req.Phone?.Trim();
        await _db.SaveChangesAsync();

        return Ok(AuthController.ToProfileDto(user));
    }

    [HttpPut("me/kyc")]
    public async Task<ActionResult<UserProfileDto>> SubmitKyc([FromBody] KycSubmitRequest req)
    {
        var user = await _db.Users.FindAsync(CurrentUserId);
        if (user is null) return NotFound();

        user.IdCardNo = req.IdCardNo.Trim();
        user.DriverLicenseNo = req.DriverLicenseNo.Trim();
        if (!string.IsNullOrWhiteSpace(req.KycFrontImageUrl))
            user.KycFrontImageUrl = req.KycFrontImageUrl.Trim();
        if (!string.IsNullOrWhiteSpace(req.KycLicenseImageUrl))
            user.KycLicenseImageUrl = req.KycLicenseImageUrl.Trim();

        user.KycStatus = "Pending";
        await _db.SaveChangesAsync();

        return Ok(AuthController.ToProfileDto(user));
    }

    [HttpPost("upload")]
    public async Task<IActionResult> UploadFile(IFormFile file, [FromQuery] string folder = "general")
    {
        if (file == null || file.Length == 0)
            return BadRequest(new { message = "Vui lòng chọn tệp hình ảnh." });

        var allowed = new[] { ".jpg", ".jpeg", ".png", ".webp" };
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!allowed.Contains(ext))
            return BadRequest(new { message = "Chỉ hỗ trợ ảnh JPG, PNG, WEBP." });

        var safeFolder = new string(folder.Where(char.IsLetterOrDigit).ToArray());
        if (string.IsNullOrEmpty(safeFolder)) safeFolder = "general";

        var root = _env.WebRootPath ?? Path.Combine(_env.ContentRootPath, "wwwroot");
        var uploadDir = Path.Combine(root, "uploads", safeFolder);
        Directory.CreateDirectory(uploadDir);

        var fileName = $"{Guid.NewGuid():N}{ext}";
        var fullPath = Path.Combine(uploadDir, fileName);

        await using var stream = System.IO.File.Create(fullPath);
        await file.CopyToAsync(stream);

        var url = $"/uploads/{safeFolder}/{fileName}";
        return Ok(new { url });
    }

    [HttpPost("become-owner")]
    public async Task<ActionResult<AuthResponse>> BecomeOwner()
    {
        var user = await _db.Users.FindAsync(CurrentUserId);
        if (user is null) return NotFound();

        if (user.Role == "Admin")
            return BadRequest(new { message = "Tài khoản quản trị viên không cần chuyển đổi." });

        user.Role = "Owner";
        await _db.SaveChangesAsync();

        var newToken = _jwt.GenerateToken(user);
        return Ok(new AuthResponse(newToken, AuthController.ToProfileDto(user)));
    }
}
