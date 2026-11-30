using System.Text.Json.Serialization;

namespace CrewlyAPI.Shared.Mappers.Responses.DcServer;

public class DiscordInviteResponse
{
    public DiscordGuild? Guild { get; init; }

    [JsonPropertyName("expires_at")]
    public DateTimeOffset? ExpiresAt { get; init; }
    
    [JsonPropertyName("approximate_member_count")]
    public int? ApproximateMemberCount { get; init; }
    
    [JsonPropertyName("approximate_presence_count")]
    public int? ApproximatePresenceCount { get; init; }
}