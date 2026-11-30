using System.Security.Claims;
using CrewlyAPI.Models;
using CrewlyAPI.Modules.Auth;
using CrewlyAPI.Modules.Users.Requests;
using CrewlyAPI.Shared.Mappers.Responses.User;

namespace CrewlyAPI.Modules.Users;

public interface IUserService
{
    Task<object> GetUserDetailedAsync(string username);
    
    Task<List<UserNotificationResponse?>> GetUserNotificationsAsync(ClaimsPrincipal user);
    
    Task<string> UpdateAvatarAsync(IFormFile file, ClaimsPrincipal user);
    
    Task UpdateUserAsync(UpdateUserRequest dto, ClaimsPrincipal user);
    
    Task<List<object>> UpdateUserVisualAsync(UpdateUserVisualRequest dto, ClaimsPrincipal user);
    
    Task ChangePasswordAsync(ChangePasswordRequest dto, ClaimsPrincipal user);
    
    Task<List<object>> CheckAndGiveAwardsAsync(ClaimsPrincipal user);
    
    Task<(object level, int inviteCount)> GetUserInvitesAsync(ClaimsPrincipal user);
    
    Task<List<object>> GetUserGameServerAsync(ClaimsPrincipal user);
    
    Task<object> GetUserDiscordServerAsync(ClaimsPrincipal user);

    Task UpdateNotificationSettingsAsync(UserNotificationSettingsDto dto, ClaimsPrincipal user);
}