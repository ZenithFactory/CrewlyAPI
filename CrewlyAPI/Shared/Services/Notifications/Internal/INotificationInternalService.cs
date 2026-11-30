namespace CrewlyAPI.Shared.Services.Notification;

public interface INotificationInternalService
{
    Task SendNotificationAsync(
        int targetUserId,
        NotificationType type,
        string title,
        string body,
        NotificationData data
    );
}