using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using MailKit;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using CrewlyAPI.Shared.Services.Notification;
using CrewlyAPI.Shared.Utils.ResponseMessages;

namespace CrewlyAPI.Modules.Notifications;

public static class NotificationEndpoints
{
    private static readonly ResponseMessagesContainer Messages = ResponseMessages.Get();
    
    public static void MapNotificationEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/notifications").WithTags("Notifications");

        group.MapGet("/", async (
            INotificationService service,
            ClaimsPrincipal user,
            [FromQuery] int page = 1) => Results.Ok(new
            {
                success = true,
                result = await service.GetNotificationsAsync(page, user)
            }))
        .RequireAuthorization();

        group.MapPost("/push/register", async (
            PushNotificationRegisterRequest dto,
            INotificationService service,
            ClaimsPrincipal user) =>
        {
            await service.RegisterDeviceTokenAsync(dto, user);

            return Results.Ok(new
            {
                success = true,
                message = Messages.Info.SUCCESSFULLY_REGISTERED_DEVICE
            });
        })
        .RequireAuthorization();

        group.MapPatch("/{id:int}/read", async (
            INotificationService service,
            [Required] int id,
            ClaimsPrincipal user
        ) =>
        {
            await service.ReadAsync(id, user);

            return Results.Ok(new
            {
                success = true
            });
        });

        group.MapPatch("/readAll", async (
            INotificationService service,
            ClaimsPrincipal user
        ) =>
        {
            await service.ReadAllAsync(user);

            return Results.Ok(new
            {
                success = true
            });
        })
        .RequireAuthorization();
    }
}