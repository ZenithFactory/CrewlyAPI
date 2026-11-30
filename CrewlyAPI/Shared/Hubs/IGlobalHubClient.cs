using CrewlyAPI.Shared.Mappers.Responses.Notification;

namespace CrewlyAPI.Shared.Hubs;

public interface IGlobalHubClient
{
    Task ReceiveNotification(NotificationResponse notification, int unreadCount);
}