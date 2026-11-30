using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using CrewlyAPI.Modules.Auth.Requests;
using CrewlyAPI.Shared.Utils.ResponseMessages;

namespace CrewlyAPI.Modules.Auth;

public static class AuthEndpoints
{
    private static readonly ResponseMessagesContainer Messages = ResponseMessages.Get();
    
    public static void MapAuthEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/auth").WithTags("Auth");

        group.MapPost("/login", async (LoginUserRequest request, IAuthService authService, HttpContext context) =>
        {
            var (user, accessToken, redirectUrl) = await authService.LoginUserAsync(request, context);
            return Results.Ok(new
            {
                success = true,
                message = Messages.Info.SUCCESSFUL_LOGIN,
                user,
                accessToken,
                redirectUrl
            });
        })
        .AllowAnonymous()
        .RequireRateLimiting("strict");

        group.MapPost("/register", async (RegisterUserRequest request, IAuthService authService, HttpContext httpContext) =>
        {
            await authService.RegisterUserAsync(request, httpContext);
            return Results.Ok(new
            {
                success = true,
                message = Messages.Info.SUCCESSFUL_REGISTRATION
            });
        })
        .AllowAnonymous()
        .RequireRateLimiting("strict");

        group.MapPost("/logout", async (ClaimsPrincipal user, IAuthService authService, HttpContext context) =>
        {
            await authService.LogoutAsync(user, context);
            return Results.Ok(new
            {
                success = true,
                message = Messages.Info.SUCCESSFUL_LOGOUT
            });
        })
        .RequireAuthorization();

        group.MapPost("/refresh", async (HttpContext context, IAuthService service) =>
        {
            var accessToken = await service.RefreshTokenAsync(context);
            return Results.Ok(new
            {
                success = true,
                accessToken
            });
        })
        .AllowAnonymous();

        group.MapGet("/verifyEmail", async (string token, IAuthService authService) =>
        {
            var res = await authService.VerifyEmailAsync(token);
            var url = Environment.GetEnvironmentVariable("APP_URL") ?? "crewly.com";

            return res
                ? Results.Redirect($"{url}/auth/verificationcompleted")
                : Results.Redirect($"{url}/auth/invalidtoken");
        })
        .AllowAnonymous();

        group.MapPost("/forgotPassword", async (ForgotPasswordRequest request, IAuthService authService) =>
        {
            await authService.ForgotPasswordAsync(request);
            return Results.Ok(new
            {
                success = true,
                message = Messages.Info.SUCCESSFUL_EMAIL_ALREADY_SENT
            });
        })
        .AllowAnonymous();

        group.MapPost("/verifyToken", async (VerifyTokenRequest request, IAuthService authService) =>
        {
            await authService.VerifyTokenAsync(request);
            return Results.Ok(new
            {
                success = true,
                message = Messages.Info.VALID_TOKEN
            });
        })
        .AllowAnonymous();

        group.MapPost("/resetPassword", async (ResetPasswordRequest request, IAuthService authService) =>
        {
            await authService.ResetPasswordAsync(request);
            return Results.Ok(new
            {
                success = true,
                message = Messages.Info.SUCCESSFULLY_PASSWORD_RESET
            });
        })
        .AllowAnonymous();

        group.MapPost("/verifyPassword",
            async ([FromBody] VerifyPasswordRequest request, IAuthService authService, ClaimsPrincipal user) =>
            {
                var valid = await authService.VerifyPasswordAsync(request, user);

                return Results.Ok(new
                {
                    success = true,
                    valid
                });
            }).RequireAuthorization();

        group.MapPatch("/changePassword", async (ChangePasswordRequest request, IAuthService authService, ClaimsPrincipal user) =>
        {
            await authService.ChangePasswordAsync(request, user);
            
            return Results.Ok(new
            {
                success = true,
                message = Messages.Info.SUCCESSFULLY_CHANGED_PASSWORD
            });
        }).RequireAuthorization();

        group.MapPost("/google", async (GoogleLoginRequest request, IAuthService authService, HttpContext context) =>
        {
            var (user, accessToken) = await authService.GoogleLoginAsync(request, context);
            return Results.Ok(new
            {
                success = true,
                message = Messages.Info.SUCCESSFUL_LOGIN,
                user,
                accessToken
            });
        })
        .AllowAnonymous();

        group.MapGet("/authenticate", async (ClaimsPrincipal user, IAuthService authService) =>
        {
            var (userData, maintenance, validTo) = await authService.AuthenticateAsync(user);
            return Results.Ok(new
            {
                success = true,
                user = userData,
                maintenance,
                validTo
            });
        })
        .AllowAnonymous();

        group.MapGet("/discord", (HttpContext context, IAuthService authService) =>
        {
            var mode = context.Request.Query["mode"].ToString();
            var rememberMe = bool.TryParse(context.Request.Query["rememberMe"], out var parsedRememberMe) &&
                             parsedRememberMe;
            var bearer = context.Request.Headers.Authorization.ToString();
            return authService.DiscordRedirect(mode, rememberMe, bearer, context);
        })
        .AllowAnonymous();

        group.MapGet("/discord/callback", async (string code, string state, IAuthService authService, HttpContext context) =>
            await authService.DiscordCallbackAsync(code, state, context))
        .AllowAnonymous();
    }
}