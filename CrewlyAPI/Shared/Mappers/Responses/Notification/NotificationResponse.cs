using CrewlyAPI.Shared.Services.Notification;

namespace CrewlyAPI.Shared.Mappers.Responses.Notification;

public class NotificationResponse
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public object? Data { get; set; }
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class PagedNotificationResponse
{
    public List<NotificationResponse> Notifications { get; set; } = [];
    public int UnreadCount { get; set; }
    public bool HasMore { get; set; }
}