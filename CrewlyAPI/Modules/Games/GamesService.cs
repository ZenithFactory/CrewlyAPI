using Microsoft.EntityFrameworkCore;
using CrewlyAPI.Data;
using CrewlyAPI.Shared.Mappers;
using CrewlyAPI.Shared.Mappers.Responses.Game;

namespace CrewlyAPI.Modules.Games;

public class GamesService : IGamesService
{
    private readonly AppDbContext _db;

    public GamesService(AppDbContext db)
    {
        _db = db;
    }
    
    public async Task<List<GameResponse>> GetGamesAsync()
    {
        var games = await _db.Games
            .AsNoTracking()
            .OrderBy(g => g.Name.ToLower() == "egyéb" || g.Name.ToLower() == "other")
            .ThenBy(g => g.Name)
            .ToListAsync();

        return games
            .Select(x => x.MapToResponse())
            .Where(x => x != null)
            .Cast<GameResponse>()
            .ToList();
    }
}