using Microsoft.EntityFrameworkCore;
using CrewlyAPI.Data;

namespace CrewlyAPI.Shared.Services.Notification;

public class NotificaionCleanupBackgroundService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<NotificaionCleanupBackgroundService> _logger;
    private readonly TimeSpan _checkInterval = TimeSpan.FromHours(24);

    public NotificaionCleanupBackgroundService(
        IServiceProvider serviceProvider,
        ILogger<NotificaionCleanupBackgroundService> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Notification Cleanup Background Service started.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await DeleteOldNotificationsAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Something went wrong while deleting old notifications.");
            }

            await Task.Delay(_checkInterval, stoppingToken);
        }
    }

    private async Task DeleteOldNotificationsAsync(CancellationToken cancellationToken)
    {
        using var scope = _serviceProvider.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var cutoffDate = DateTime.UtcNow.AddDays(-60);

        var deletedCount = await db.Notifications
            .Where(n => n.CreatedAt < cutoffDate)
            .ExecuteDeleteAsync(cancellationToken);

        if (deletedCount > 0)
            _logger.LogInformation($"{deletedCount} notifications older than 60 days deleted.");
    }
}