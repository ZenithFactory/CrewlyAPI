using System.Security.Claims;
using FirebaseAdmin.Messaging;
using Microsoft.EntityFrameworkCore;
using CrewlyAPI.Data;
using CrewlyAPI.Models;
using CrewlyAPI.Shared.Exceptions;
using CrewlyAPI.Shared.Mappers;
using CrewlyAPI.Shared.Mappers.Responses.Notification;
using CrewlyAPI.Shared.Services.Notification;
using CrewlyAPI.Shared.Services.Token;
using CrewlyAPI.Shared.Utils.ResponseMessages;

namespace CrewlyAPI.Modules.Notifications;

public class NotificationService : INotificationService
{
    private readonly AppDbContext _db;
    private readonly IFirebaseNotificationService _notificationService;
    private readonly ResponseMessagesContainer _messages = ResponseMessages.Get();

    public NotificationService(AppDbContext db, IFirebaseNotificationService notificationService)
    {
        _db = db;
        _notificationService = notificationService;
    }

    public async Task<PagedNotificationResponse> GetNotificationsAsync(int page, ClaimsPrincipal user)
    {
        var userId = GetRequiredUserId(user);
        var pageNumber = Math.Max(page, 1);
        const int pageSize = 10;

        var unreadCount = await _db.Notifications
            .CountAsync(n => n.UserId == userId && !n.IsRead);
        
        var notifications = await _db.Notifications
            .AsNoTracking()
            .Where(n => n.UserId == userId)
            .OrderByDescending(n => n.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize + 1)
            .ToListAsync();
        
        var hasMore = notifications.Count > pageSize;
        if (hasMore)
            notifications = notifications.Take(pageSize).ToList();
        
        var mappedList = notifications
            .Select(n => n.MapToResponse())
            .Where(n => n != null)
            .Cast<NotificationResponse>()
            .ToList();
        
        return new PagedNotificationResponse
        {
            Notifications = mappedList,
            UnreadCount = unreadCount,
            HasMore = hasMore
        };
    }

    public async Task RegisterDeviceTokenAsync(PushNotificationRegisterRequest dto, ClaimsPrincipal user)
    {
        var userId = GetRequiredUserId(user);

        var existingSubscriptions = await _db.PushSubscriptions
            .FirstOrDefaultAsync(s => s.DeviceToken == dto.DeviceToken);
        
        if (existingSubscriptions != null)
        {
            if (existingSubscriptions.UserId != userId)
            {
                existingSubscriptions.UserId = userId;
                await _db.SaveChangesAsync();
            }

            return;
        }

        var newSubscription = new PushSubscription
        {
            UserId = userId,
            DeviceToken = dto.DeviceToken
        };

        _db.PushSubscriptions.Add(newSubscription);
        await _db.SaveChangesAsync();
    }

    public async Task ReadAsync(int id, ClaimsPrincipal user)
    {
        var userId = GetRequiredUserId(user);

        var notification = await _db.Notifications.FirstOrDefaultAsync(n => n.Id == id);
        if (notification is null)
            throw new KeyNotFoundException(_messages.Error.NOT_FOUND);
        
        if (notification.UserId != userId)
            throw new ForbiddenException(_messages.Error.NOT_YOURS);
        
        notification.IsRead = true;
        await _db.SaveChangesAsync();
    }

    public async Task ReadAllAsync(ClaimsPrincipal user)
    {
        var userId = GetRequiredUserId(user);

        var updateRows = await _db.Notifications
            .Where(n => n.UserId == userId && !n.IsRead)
            .ExecuteUpdateAsync(s => s.SetProperty(n => n.IsRead, true));
        
        if (updateRows == 0)
            throw new KeyNotFoundException(_messages.Error.NOT_FOUND);
    }

    #region Other Methods
    
    private static int? GetUserId(ClaimsPrincipal user)
    {
        var idClaim = user.FindFirst(ClaimTypes.NameIdentifier)?.Value 
                      ?? user.FindFirst("sub")?.Value;

        return int.TryParse(idClaim, out var id) ? id : null;
    }
    
    private static int GetRequiredUserId(ClaimsPrincipal user)
    {
        var id = GetUserId(user);
        if (!id.HasValue) throw new UnauthorizedAccessException();
        return id.Value;
    }

    #endregion
}