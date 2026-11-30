namespace CrewlyAPI.Modules.Auth.Requests;

public class DiscordCallbackRequest
{
    public string Code { get; init; } = string.Empty;
    public string State { get; init; } = string.Empty;
}