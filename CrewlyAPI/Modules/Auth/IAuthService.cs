using System.Security.Claims;
using CrewlyAPI.Modules.Auth.Requests;
using CrewlyAPI.Shared.Mappers.Responses.User;
using CrewlyAPI.Shared.Services.Maintenance;

namespace CrewlyAPI.Modules.Auth;

public interface IAuthService
{
    Task RegisterUserAsync(RegisterUserRequest dto, HttpContext context);
    
    Task<(UserCompactResponse user, string accessToken, string redirectUrl)> LoginUserAsync(LoginUserRequest dto, HttpContext context);
    
    Task LogoutAsync(ClaimsPrincipal userClaims, HttpContext context);
    
    Task<string> RefreshTokenAsync(HttpContext context);
    
    Task<(UserResponse? user, MaintenanceStatus maintenance, DateTime? validTo)> AuthenticateAsync(ClaimsPrincipal userClaims);
    
    Task<bool> VerifyEmailAsync(string token);
    
    Task ForgotPasswordAsync(ForgotPasswordRequest dto);
    
    Task VerifyTokenAsync(VerifyTokenRequest dto);
    
    Task ResetPasswordAsync(ResetPasswordRequest dto);

    Task<bool> VerifyPasswordAsync(VerifyPasswordRequest dto, ClaimsPrincipal user);

    Task ChangePasswordAsync(ChangePasswordRequest dto, ClaimsPrincipal user);
    
    Task<(UserCompactResponse user, string accessToken)> GoogleLoginAsync(GoogleLoginRequest dto, HttpContext context);
    
    IResult DiscordRedirect(string mode, bool rememberMe, string? bearerToken, HttpContext context);
    
    Task<IResult> DiscordCallbackAsync(string code, string stateJson, HttpContext context);
}