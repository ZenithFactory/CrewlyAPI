using System.Security.Claims;
using CrewlyAPI.Shared.Mappers.Responses.Notification;

namespace CrewlyAPI.Modules.Notifications;

public interface INotificationService
{
    Task<PagedNotificationResponse> GetNotificationsAsync(int page, ClaimsPrincipal user);
    Task RegisterDeviceTokenAsync(PushNotificationRegisterRequest dto, ClaimsPrincipal user);
    Task ReadAsync(int id, ClaimsPrincipal user);
    Task ReadAllAsync (ClaimsPrincipal user);
}