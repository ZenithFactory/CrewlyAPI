using CrewlyAPI.Modules.Auth;

namespace CrewlyAPI.Shared.Mappers.Responses.User;

public class UserResponse
{
    public int Id { get; init; }
    public string Username { get; init; } = string.Empty;
    public string? AvatarUrl { get; init; }
    public sbyte Moderator { get; init; }
    public string Email { get; init; } = string.Empty;
    public float Blups { get; init; }
    public UserNotificationSettingsDto NotificationSettings { get; init; } = null!;
}