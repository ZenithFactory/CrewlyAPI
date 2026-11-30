using CrewlyAPI.Shared.Services.Blup.Requests;

namespace CrewlyAPI.Shared.Services.Blup;

public enum BlupTargetType
{
    DiscordServer,
    GameServer
}

public interface IBlupService
{
    Task<IResult> GiveBlupToDiscordServerAsync(int serverId, GiveBlupRequest request, string token);
    Task<IResult> GiveBlupToGameServerAsync(int serverId, GiveBlupRequest request, string token);
}