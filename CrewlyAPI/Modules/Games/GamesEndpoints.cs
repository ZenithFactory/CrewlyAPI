namespace CrewlyAPI.Modules.Games;

public static class GamesEndpoints
{
    public static void MapGamesEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/games")
            .AllowAnonymous()
            .WithTags("Games");
        
        group.MapGet("", async (IGamesService service) =>
        {
            var games = await service.GetGamesAsync();

            return Results.Ok(new
            {
                success = true,
                games
            });
        })
        .AllowAnonymous();
    }
}