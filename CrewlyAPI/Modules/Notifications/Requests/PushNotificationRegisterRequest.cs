using System.ComponentModel.DataAnnotations;

namespace CrewlyAPI.Modules.Notifications;

public class PushNotificationRegisterRequest
{
    [Required]
    [StringLength(512, MinimumLength = 32)]
    public string DeviceToken { get; set; } = null!;
}