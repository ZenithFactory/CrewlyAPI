using System.Configuration;
using System.Text.Json;
using FirebaseAdmin.Auth;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using CrewlyAPI.Data;
using CrewlyAPI.Models;
using CrewlyAPI.Shared.Hubs;
using CrewlyAPI.Shared.Mappers;

namespace CrewlyAPI.Shared.Services.Notification;

public class NotificationInternalService : INotificationInternalService
{
    private readonly AppDbContext _db;
    private readonly IHubContext<GlobalHub, IGlobalHubClient> _hubContext;
    private readonly IFirebaseNotificationService _firebaseService;
    private readonly ILogger<NotificationInternalService> _logger;

    public NotificationInternalService(
        AppDbContext db,
        IHubContext<GlobalHub, IGlobalHubClient> hubContext,
        IFirebaseNotificationService firebaseService,
        ILogger<NotificationInternalService> logger)
    {
        _db = db;
        _hubContext = hubContext;
        _firebaseService = firebaseService;
        _logger = logger;
    }

    public async Task SendNotificationAsync(
        int targetUserId,
        NotificationType type,
        string title,
        string body,
        NotificationData data)
    {
        var settings = await _db.UserNotificationSettings
            .FirstOrDefaultAsync(s => s.UserId == targetUserId);
        
        if (!IsNotificationTypeEnabled(settings, type))
        {
            _logger.LogInformation($"[NOTIFICATION] Notification type {type} is disabled for user {targetUserId}. Skipping creation.");
            return;
        }

        var jsonData = JsonSerializer.Serialize(data, data.GetType());

        var notification = new Models.Notification
        {
            UserId = targetUserId,
            Title = title,
            Body = body,
            Type = type.ToString(),
            Data = jsonData,
            IsRead = false,
            CreatedAt = DateTime.UtcNow
        };

        _db.Notifications.Add(notification);
        await _db.SaveChangesAsync();

        var unreadCount = await _db.Notifications
            .CountAsync(n => n.UserId == targetUserId && !n.IsRead);
        
        var response = notification.MapToResponse();

        if (response != null)
        {
            await _hubContext.Clients.User(targetUserId.ToString())
                .ReceiveNotification(response, unreadCount);
        }

        if (settings != null && !settings.EnablePushNotifications)
        {
            _logger.LogInformation($"[NOTIFICATION] Global push notifications disabled for user {targetUserId}. Saved to DB only.");
            return;
        }

        var tokens = await _db.PushSubscriptions
            .Where(s => s.UserId == targetUserId)
            .Select(s => s.DeviceToken)
            .ToListAsync();
        
        if (!tokens.Any()) return;

        var pushData = JsonSerializer.Deserialize<Dictionary<string, string>>(jsonData)
            ?? new Dictionary<string, string>();

        foreach (var token in tokens)
            await _firebaseService.SendPushNotificationAsync(token, title, body, pushData);
    }

    private static bool IsNotificationTypeEnabled(UserNotificationSetting? settings, NotificationType type)
    {
        if (settings == null) return true;

        return type switch
        {
            NotificationType.CommentOnPost => settings.EnableCommentNotifications,
            NotificationType.LikeOnPost => settings.EnableLikeNotifications,
            NotificationType.System => settings.EnableSystemNotifications,
            NotificationType.WeeklyStat => settings.EnableWeeklyStatNotifications,
            NotificationType.AdInteraction => settings.EnableAdInteractions,
            _ => true
        };
    }
}