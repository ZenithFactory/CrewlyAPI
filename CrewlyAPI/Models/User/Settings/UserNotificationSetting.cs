using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CrewlyAPI.Models;

[Table("user_notification_settings")]
public class UserNotificationSetting
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int UserId { get; set; }

    // Global settings
    public bool EnablePushNotifications { get; set; } = true;
    public bool EnableEmailNotifications { get; set; } = true;

    // Module/Event specific settings
    public bool EnableCommentNotifications { get; set; } = true;
    public bool EnableLikeNotifications { get; set; } = true;
    public bool EnableSystemNotifications { get; set; } = true;
    public bool EnableWeeklyStatNotifications { get; set; } = true;
    public bool EnableAdInteractions { get; set; } = true;

    [ForeignKey(nameof(UserId))]
    [InverseProperty("NotificationSetting")]
    public virtual User User { get; set; } = null!;
}