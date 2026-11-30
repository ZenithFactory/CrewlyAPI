using CrewlyAPI.Shared.Services.Feed;

namespace CrewlyAPI.Shared.Workers;

public class PostScoreWorker : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<PostScoreWorker> _logger;

    public PostScoreWorker(IServiceScopeFactory scopeFactory, ILogger<PostScoreWorker> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }
    
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await RecalculateScoresAsync();
        
        using var timer = new PeriodicTimer(TimeSpan.FromMinutes(1));

        while (!stoppingToken.IsCancellationRequested && await timer.WaitForNextTickAsync(stoppingToken))
        {
            await RecalculateScoresAsync();
        }
    }

    private async Task RecalculateScoresAsync()
    {
        try
        {
            using var scope = _scopeFactory.CreateScope();
            var feedService = scope.ServiceProvider.GetRequiredService<IFeedService>();

            _logger.LogInformation("Recalculating posts base score is started...");
            await feedService.RecalculatePostBaseScoresAsync();
            _logger.LogInformation("Posts base score was successfully recalculated.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Something went wrong when recalculating posts base score.");
        }
    }
}