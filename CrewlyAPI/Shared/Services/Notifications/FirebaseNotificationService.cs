using FirebaseAdmin.Messaging;

namespace CrewlyAPI.Shared.Services.Notification;

public class FirebaseNotificationService : IFirebaseNotificationService
{
    private readonly ILogger<FirebaseNotificationService> _logger;

    public FirebaseNotificationService(ILogger<FirebaseNotificationService> logger)
    {
        _logger = logger;
    }

    public async Task<bool> SendPushNotificationAsync(string deviceToken, string title, string body, Dictionary<string, string>? data = null)
    {
        if (string.IsNullOrWhiteSpace(deviceToken))
        {
            _logger.LogWarning("[NOTIFICATION] -> Cannot send notification: Device token is empty.");
            return false;
        }

        var message = new Message
        {
            Token = deviceToken,
            Notification = new FirebaseAdmin.Messaging.Notification
            {
                Title = title,
                Body = body
            },
            Data = data
        };

        try
        {
            var response = await FirebaseMessaging.DefaultInstance.SendAsync(message);
            _logger.LogInformation($"[NOTIFICATION] -> Push notification sent successfully. MessageID: {response}");
            return true;
        }
        catch (FirebaseMessagingException ex)
        {
            _logger.LogError(ex, $"[NOTIFICATION] -> Error sending push notification to token {deviceToken}: {ex.MessagingErrorCode}");
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "[NOTIFICATION] -> Unexpected error sending push notification.");
            return false;
        }
    }
}