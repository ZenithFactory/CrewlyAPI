namespace CrewlyAPI.Shared.Mappers.Responses.User;

public class UserNotificationResponse
{
    public int Id { get; init; }
    public int UserId { get; init; }
    public int Type { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Reason { get; init; } = string.Empty;
    public string Message { get; init; } = string.Empty;
    public int? AdminId { get; init; }
    public string Distributed { get; init; } = string.Empty;
    public string Status { get; init; } = string.Empty;
    public bool Viewed;
    public DateTime Date { get; init; }
}