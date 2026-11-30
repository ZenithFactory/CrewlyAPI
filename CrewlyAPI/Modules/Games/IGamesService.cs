using CrewlyAPI.Shared.Mappers.Responses.Game;

namespace CrewlyAPI.Modules.Games;

public interface IGamesService
{
    Task<List<GameResponse>> GetGamesAsync();
}