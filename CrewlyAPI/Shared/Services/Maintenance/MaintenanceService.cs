using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using CrewlyAPI.Data;

namespace CrewlyAPI.Shared.Services.Maintenance;

public class MaintenanceStatus
{
    public bool IsInMaintenance { get; set; }
    public DateTime? MaintenanceEnd { get; set; }
    public DateTime? UpcomingMaintenanceStart { get; set; }
}

public class MaintenanceService
{
    private readonly AppDbContext _db;
    private readonly IMemoryCache _cache;
    private const string CacheKey = "MaintenanceStatusCacheKey";

    public MaintenanceService(AppDbContext db, IMemoryCache cache)
    {
        _db = db;
        _cache = cache;
    }

    public async Task<MaintenanceStatus> GetStatusAsync()
    {
        var envOverride = Environment.GetEnvironmentVariable("MAINTENANCE_MODE");
        if (bool.TryParse(envOverride, out var isForced) && isForced)
        {
            return new MaintenanceStatus
            {
                IsInMaintenance = true
            };
        }

        return await _cache.GetOrCreateAsync(CacheKey, async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(10);

            var now = DateTime.UtcNow;

            var active = await _db.MaintenanceWindows
                .AsNoTracking()
                .Where(m => m.IsActive && m.StartTime <= now && m.EndTime >= now)
                .FirstOrDefaultAsync();
            
            if (active != null)
            {
                return new MaintenanceStatus
                {
                    IsInMaintenance = true,
                    MaintenanceEnd = active.EndTime
                };
            }

            var upcoming = await _db.MaintenanceWindows
                .AsNoTracking()
                .Where(m => m.IsActive && m.StartTime > now && m.StartTime <= now.AddHours(24))
                .OrderBy(m => m.StartTime)
                .FirstOrDefaultAsync();
            
            return new MaintenanceStatus
            {
                IsInMaintenance = false,
                UpcomingMaintenanceStart = upcoming?.StartTime
            };
        }) ?? new MaintenanceStatus();
    }
}