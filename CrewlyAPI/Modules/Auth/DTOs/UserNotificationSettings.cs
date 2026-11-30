namespace CrewlyAPI.Modules.Auth;

public record UserNotificationSettingsDto(
    bool EnablePushNotifications,
    bool EnableEmailNotifications,
    bool EnableCommentNotifications,
    bool EnableLikeNotifications,
    bool EnableSystemNotifications,
    bool EnableWeeklyStatNotifications,
    bool EnableAdInteractions
);