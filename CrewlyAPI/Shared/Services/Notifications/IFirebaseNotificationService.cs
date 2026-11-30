namespace CrewlyAPI.Shared.Services.Notification;

public interface IFirebaseNotificationService
{
    Task<bool> SendPushNotificationAsync(string deviceToken, string title, string body, Dictionary<string, string>? data = null);
}