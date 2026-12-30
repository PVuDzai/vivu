using Microsoft.EntityFrameworkCore;
using ViVu.API.Data;

namespace ViVu.API.Services;

public class HoldExpirationWorker : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<HoldExpirationWorker> _logger;

    public HoldExpirationWorker(IServiceScopeFactory scopeFactory, ILogger<HoldExpirationWorker> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromMinutes(1));
        try
        {
            while (!stoppingToken.IsCancellationRequested && await timer.WaitForNextTickAsync(stoppingToken))
            {
                try
                {
                    using var scope = _scopeFactory.CreateScope();
                    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                    var now = DateTime.UtcNow;
                    var expiredBookings = await db.Bookings
                        .Where(b => b.Status == "Approved" && b.HoldExpiresAt != null && b.HoldExpiresAt < now)
                        .ToListAsync(stoppingToken);

                    if (expiredBookings.Count > 0)
                    {
                        foreach (var booking in expiredBookings)
                        {
                            booking.Status = "Cancelled";
                            booking.CancelReason = "Hết hạn thanh toán cọc (quá 15 phút giữ chỗ).";
                        }
                        await db.SaveChangesAsync(stoppingToken);
                        _logger.LogInformation("Auto-cancelled {Count} expired hold bookings.", expiredBookings.Count);
                    }
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error while expiring hold bookings.");
                }
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            // Graceful shutdown
        }
    }
}
