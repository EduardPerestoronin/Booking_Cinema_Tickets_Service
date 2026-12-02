using CinemaBooking.Application.Services.Abstractions;

namespace CinemaBooking.WebHost.BackgroundServices;

public class BookingExpirationBackgroundService(
    IServiceScopeFactory scopeFactory,
    ILogger<BookingExpirationBackgroundService> logger) : BackgroundService
{
    private static readonly TimeSpan Period = TimeSpan.FromMinutes(1);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(Period);
        do
        {
            try
            {
                using var scope = scopeFactory.CreateScope();
                var bookings = scope.ServiceProvider.GetRequiredService<IBookingsApplicationService>();
                var expired = await bookings.ExpireOverdueBookingsAsync(stoppingToken);
                if (expired > 0)
                    logger.LogInformation("Expired {Count} overdue bookings", expired);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to expire overdue bookings");
            }
        }
        while (await timer.WaitForNextTickAsync(stoppingToken));
    }
}
