using System.Data;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text.Json;
using Google.Apis.Auth;
using Microsoft.EntityFrameworkCore;
using CrewlyAPI.Data;
using CrewlyAPI.Modules.Auth.Requests;
using CrewlyAPI.Models;
using CrewlyAPI.Shared.Mappers;
using CrewlyAPI.Shared.Mappers.Responses.User;
using CrewlyAPI.Shared.Services.Token;
using CrewlyAPI.Shared.Services.Email;
using CrewlyAPI.Shared.Services.File;
using CrewlyAPI.Shared.Utils.ResponseMessages;
using CrewlyAPI.Shared.Services.Maintenance;
using MimeKit.Encodings;
using Google.Api.Gax;

namespace CrewlyAPI.Modules.Auth;

public class AuthService : IAuthService
{
    #region Fields & Constructors

    private readonly AppDbContext _db;
    private readonly TokenService _tokenService;
    private readonly IFileService _fileService;
    private readonly IMailService _mailService;
    private readonly IWebHostEnvironment _env;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly MaintenanceService _maintenanceService;
    private readonly ILogger<AuthService> _logger;
    private readonly ResponseMessagesContainer _messages = ResponseMessages.Get();

    public AuthService(AppDbContext db, TokenService tokenService, IFileService fileService, IMailService mailService, IWebHostEnvironment env, IHttpClientFactory httpClientFactory, MaintenanceService maintenanceService, ILogger<AuthService> logger)
    {
        _db = db;
        _fileService = fileService;
        _tokenService = tokenService;
        _mailService = mailService;
        _env = env;
        _httpClientFactory = httpClientFactory;
        _maintenanceService = maintenanceService;
        _logger = logger;
    }

    #endregion

    #region Standard Authentication (Register, Login, Logout, Session)

    public async Task RegisterUserAsync(RegisterUserRequest dto, HttpContext context)
    {
        if (await _db.Users.AnyAsync(u => u.Email == dto.Email))
            throw new DuplicateNameException(_messages.Error.ALREADY_EXISTS);

        if (await _db.Users.AnyAsync(u => u.Username == dto.Username))
            throw new DuplicateNameException(_messages.Error.ALREADY_EXISTS);

        var rndAvatar = GetRandomProfilePicture();

        var newUser = new User
        {
            Username = dto.Username,
            Email = dto.Email,
            Password = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            RegDate = DateTime.UtcNow,
            Referral = "",
            AvatarUrl = rndAvatar
        };

        _db.Users.Add(newUser);
        await _db.SaveChangesAsync();

        await InsertReferralAsync(newUser, dto.Referral ?? "");

        var token = await CreateVerifyTokenAsync(newUser.Id);
        var baseUrl = $"{context.Request.Scheme}://{context.Request.Host}";
        var url = baseUrl + "/auth/verifyemail?token=" + token;

        await _mailService.SendMailWithTemplateAsync(newUser.Email, "Email cím megerősítése", "verifyEmail", 
            new Dictionary<string, string> { { "URL", url } });
    }

    public async Task<(UserCompactResponse user, string accessToken, string redirectUrl)> LoginUserAsync(LoginUserRequest dto, HttpContext context)
    {
        if (!IsValidUrl(dto.RedirectUrl))
            throw new ArgumentException(_messages.Error.INVALID_URL);
        
        RemoveRefreshTokenCookie(context);
        
        // Find user by Username or Email
        var user = await _db.Users
            .Include(u => u.UserNotifications)
            .FirstOrDefaultAsync(u => u.Username == dto.Identifier || u.Email == dto.Identifier);
        
        if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.Password))
        {
            await CreateLoginAttemptsAsync(dto, false, "Érvénytelen felhasználónév vagy jelszó!", context);
            throw new BadHttpRequestException(_messages.Error.INVALID_CREDENTIALS, StatusCodes.Status400BadRequest);
        }

        if (user.Disabled)
        {
            await CreateLoginAttemptsAsync(dto, false, "Fiók letiltva!", context);
            throw new BadHttpRequestException(_messages.Error.USER_DISABLED, StatusCodes.Status403Forbidden);
        }

        if (!user.Verified)
            throw new BadHttpRequestException(_messages.Error.USER_UNVERIFIED, StatusCodes.Status403Forbidden);

        await CreateLoginAttemptsAsync(dto, true, "Sikeres bejelentkezés!", context);

        var accessToken = _tokenService.GenerateAccessToken(user, dto.RememberMe);
        var redirectUrl = string.IsNullOrEmpty(dto.RedirectUrl) ? string.Empty : dto.RedirectUrl;

        if (dto.RememberMe)
        {
            var refreshToken = await _tokenService.CreateRefreshTokenAsync(user.Id, _db);
            SetRefreshTokenCookie(context, refreshToken);
        }

        return (user.MapToCompactResponse(_fileService), accessToken, redirectUrl)!;
    }
    
    public async Task LogoutAsync(ClaimsPrincipal userClaims, HttpContext context)
    {
        var userId = GetUserId(userClaims);
        
        var refreshToken = await _db.RefreshTokens
            .Where(r => r.UserId == userId)
            .ToListAsync();
        
        _db.RefreshTokens.RemoveRange(refreshToken);
        await _db.SaveChangesAsync();

        RemoveRefreshTokenCookie(context);
    }
    
    public async Task<string> RefreshTokenAsync(HttpContext context)
    {
        if (!context.Request.Cookies.TryGetValue("refreshToken", out var refreshTokenStr) || 
            string.IsNullOrEmpty(refreshTokenStr))
        {
            throw new UnauthorizedAccessException();
        }
        
        var token = await _db.RefreshTokens
            .Include(r => r.User)
            .FirstOrDefaultAsync(r => r.Token == refreshTokenStr);
        
        if (token == null)
            throw new UnauthorizedAccessException();

        if (token.ExpiresAt < DateTime.UtcNow)
        {
            _db.RefreshTokens.Remove(token);
            await _db.SaveChangesAsync();
            throw new UnauthorizedAccessException();
        }
        
        var newAccessToken = _tokenService.GenerateAccessToken(token.User);
        var newRefreshToken = await _tokenService.CreateRefreshTokenAsync(token.User.Id, _db);

        SetRefreshTokenCookie(context, newRefreshToken);

        return newAccessToken;
    }
    
    public async Task<(UserResponse? user, MaintenanceStatus maintenance, DateTime? validTo)> AuthenticateAsync(ClaimsPrincipal userClaims)
    {
        var userId = GetUserId(userClaims);
        var maintenanceStatus = await _maintenanceService.GetStatusAsync();

        if (!userId.HasValue)
            return (null, maintenanceStatus, null);

        var user = await _db.Users.FindAsync(userId.Value);
        if (user == null)
            throw new KeyNotFoundException(_messages.Error.NOT_FOUND);

        var validToClaim = userClaims.FindFirst("exp")?.Value;
        DateTime? validTo = null;
        if (long.TryParse(validToClaim, out var exp))
        {
            validTo = DateTimeOffset.FromUnixTimeSeconds(exp).UtcDateTime;
        }

        var settings = await _db.UserNotificationSettings.FirstOrDefaultAsync(s => s.UserId == user.Id);
        if (settings == null)
        {
            settings = new UserNotificationSetting
            {
                UserId = user.Id
            };

            _db.UserNotificationSettings.Add(settings);
            await _db.SaveChangesAsync();
        }

        var notificationSettingsDto = new UserNotificationSettingsDto(
            settings.EnablePushNotifications,
            settings.EnableEmailNotifications,
            settings.EnableCommentNotifications,
            settings.EnableLikeNotifications,
            settings.EnableSystemNotifications,
            settings.EnableWeeklyStatNotifications,
            settings.EnableAdInteractions
        );

        return (user.MapToResponse(_fileService, notificationSettingsDto), maintenanceStatus, validTo)!;
    }

    #endregion

    #region Email Verification & Password Reset

    public async Task<bool> VerifyEmailAsync(string token)
    {
        var getVerifyEmail = await _db.Verifyemails
            .Include(v => v.User)
            .FirstOrDefaultAsync(v => v.Token == token);
        
        if (getVerifyEmail == null) return false;
        if (getVerifyEmail.Date.AddMinutes(5) < DateTime.UtcNow) return false;

        var user = getVerifyEmail.User;
        if (user == null) return false;

        user.Verified = true;
        _db.Verifyemails.Remove(getVerifyEmail);
        await _db.SaveChangesAsync();

        return true;
    }

    public async Task ForgotPasswordAsync(ForgotPasswordRequest dto)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);
        if (user == null) return;
        
        var hasForgotPassword = await CheckIfUserHasForgotPasswordToken(user.Id);
        if (hasForgotPassword)
            throw new DuplicateNameException(_messages.Error.FORGOT_PASSWORD_TOKEN_ALREADY_SENT);

        var token = await CreateForgotPassword(user.Id);
        
        await _mailService.SendMailWithTemplateAsync(user.Email, "Elfelejtett jelszó", "forgotPassword", 
            new Dictionary<string, string> { { "TOKEN", token } });
    }

    public async Task VerifyTokenAsync(VerifyTokenRequest dto)
    {
        var isValid = await _db.Forgotpasswords.AnyAsync(f => f.Token == dto.Token);
        if (!isValid)
            throw new ArgumentException(_messages.Error.INVALID_TOKEN);
    }

    public async Task ResetPasswordAsync(ResetPasswordRequest dto)
    {
        var forgotPassword = await _db.Forgotpasswords
            .Include(f => f.User)
            .FirstOrDefaultAsync(f => f.Token == dto.Token);

        if (forgotPassword == null)
            throw new ArgumentException(_messages.Error.INVALID_TOKEN);
        
        var user = forgotPassword.User;
        
        if (forgotPassword.Date.AddMinutes(5) < DateTime.UtcNow)
        {
            _db.Forgotpasswords.Remove(forgotPassword);
            await _db.SaveChangesAsync();
            throw new BadHttpRequestException(_messages.Error.INVALID_TOKEN, StatusCodes.Status403Forbidden);
        }

        _db.Forgotpasswords.Remove(forgotPassword);
        user.Password = BCrypt.Net.BCrypt.HashPassword(dto.Password);
        
        await _db.SaveChangesAsync();
    }

    public async Task<bool> VerifyPasswordAsync(VerifyPasswordRequest dto, ClaimsPrincipal user)
    {
        var userId = GetRequiredUserId(user);
        var userDb = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId)
                     ?? throw new KeyNotFoundException(_messages.Error.USER_NOT_FOUND);

        return BCrypt.Net.BCrypt.Verify(dto.Password, userDb.Password);
    }

    public async Task ChangePasswordAsync(ChangePasswordRequest dto, ClaimsPrincipal user)
    {
        var userId = GetRequiredUserId(user);
        var userDb = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId)
            ?? throw new KeyNotFoundException(_messages.Error.USER_NOT_FOUND);

        if (!BCrypt.Net.BCrypt.Verify(dto.CurrentPassword, userDb.Password))
            throw new BadHttpRequestException(_messages.Error.INVALID_CREDENTIALS);

        userDb.Password = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);

        await _db.SaveChangesAsync();
    }

    #endregion

    #region OAuth Integration (Google & Discord)

    public async Task<(UserCompactResponse user, string accessToken)> GoogleLoginAsync(
        GoogleLoginRequest dto,
        HttpContext context)
    {
        RemoveRefreshTokenCookie(context);

        // 1. Validate Google token
        GoogleJsonWebSignature.Payload payload;

        try
        {
            payload = await GoogleJsonWebSignature.ValidateAsync(
                dto.Token,
                new GoogleJsonWebSignature.ValidationSettings
                {
                    Audience = [ Environment.GetEnvironmentVariable("GOOGLE_CLIENT_ID") ]
                });
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Google login token validation failed.");
            throw new ArgumentException(_messages.Error.INVALID_GOOGLE_TOKEN);
        }
        
        // 2. Find user by email
        var user = await _db.Users
            .Include(u => u.UserNotifications)
            .FirstOrDefaultAsync(u => u.Email == payload.Email);

        if (user != null)
        {
            if (user.GoogleId == null)
                throw new DuplicateNameException(_messages.Error.ALREADY_EXISTS);

            if (user.GoogleId != payload.Subject)
                throw new DuplicateNameException(_messages.Error.EMAIL_ALREADY_REGISTERED);

            if (user.Disabled)
                throw new BadHttpRequestException(_messages.Error.USER_DISABLED, StatusCodes.Status403Forbidden);
        }
        else
        {
            // 3b. User doesn't exist - register
            var username = await ResolveUniqueUsernameAsync(payload.Name, payload.Email) ?? null;
            if (username == null)
                throw new InvalidOperationException(_messages.Error.UNABLE_TO_GENERATE_UNIQUE_USERNAME);

            user = new User
            {
                Username = username,
                Email = payload.Email,
                GoogleId = payload.Subject,
                Password = BCrypt.Net.BCrypt.HashPassword(payload.Subject),
                Verified = true,
                Authentication = "google",
                RegDate = DateTime.UtcNow,
                Referral = "",
                AvatarUrl = GetRandomProfilePicture()
            };

            _db.Users.Add(user);
            await _db.SaveChangesAsync();
        }
        
        // 4. Generate JWT and optionally create a refresh token
        var accessToken = _tokenService.GenerateAccessToken(user, dto.RememberMe);
        if (dto.RememberMe)
        {
            var refreshToken = await _tokenService.CreateRefreshTokenAsync(user.Id, _db);
            SetRefreshTokenCookie(context, refreshToken);
        }

        return (user.MapToCompactResponse(_fileService), accessToken)!;
    }

    public IResult DiscordRedirect(string mode, bool rememberMe, string? bearerToken, HttpContext context)
    {
        var clientId = Environment.GetEnvironmentVariable("DISCORD_CLIENT_ID");
        var baseUrl = GetRequestOrigin(context);
        var redirectUri = baseUrl + "/auth/discord/callback";
        var frontendOrigin = GetFrontendOrigin(context);

        var state = JsonSerializer.Serialize(new
        {
            mode,
            rememberMe,
            jwtToken = bearerToken,
            returnUrl = frontendOrigin
        });

        var encodedState = Uri.EscapeDataString(state);
        
        var url = $"https://discord.com/api/oauth2/authorize" +
                  $"?client_id={clientId}" +
                  $"&redirect_uri={Uri.EscapeDataString(redirectUri)}" +
                  $"&response_type=code" +
                  $"&scope=identify%20email" +
                  $"&state={encodedState}";

        return Results.Redirect(url);
    }

    public async Task<IResult> DiscordCallbackAsync(string code, string stateJson, HttpContext context)
    {
        var frontendUrl = Environment.GetEnvironmentVariable("APP_URL") ?? "https://crewly.com";
        var clientId = Environment.GetEnvironmentVariable("DISCORD_CLIENT_ID")!;
        var clientSecret = Environment.GetEnvironmentVariable("DISCORD_CLIENT_SECRET")!;
        var baseUrl = GetRequestOrigin(context);
        var redirectUri = baseUrl + "/auth/discord/callback";

        string mode;
        bool rememberMe;
        string? jwtToken;
        string? returnUrl;
        try
        {
            var state = JsonSerializer.Deserialize<JsonElement>(stateJson);
            mode = state.GetProperty("mode").GetString() ?? "auth";
            rememberMe = state.TryGetProperty("rememberMe", out var rememberMeProp) &&
                         rememberMeProp.ValueKind == JsonValueKind.True;
            jwtToken = state.TryGetProperty("jwtToken", out var jwtProp) ? jwtProp.GetString() : null;
            returnUrl = state.TryGetProperty("returnUrl", out var returnUrlProp) ? returnUrlProp.GetString() : null;

            var validatedReturnUrl = ValidateFrontendReturnUrl(returnUrl);
            if (!string.IsNullOrWhiteSpace(validatedReturnUrl))
                frontendUrl = validatedReturnUrl;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Discord OAuth state parsing failed.");
            return Results.Redirect($"{frontendUrl}/auth/login?message=Unexpected+error");
        }

        string discordAccessToken;
        dynamic discordUser;
        try
        {
            var http = _httpClientFactory.CreateClient();

            var tokenRes = await http.PostAsync("https://discord.com/api/oauth2/token",
                new FormUrlEncodedContent(new Dictionary<string, string>
                {
                    ["client_id"] = clientId,
                    ["client_secret"] = clientSecret,
                    ["grant_type"] = "authorization_code",
                    ["code"] = code,
                    ["redirect_uri"] = redirectUri
                }));

            if (!tokenRes.IsSuccessStatusCode)
            {
                var tokenError = await tokenRes.Content.ReadAsStringAsync();
                _logger.LogWarning("Discord token exchange failed with {StatusCode}: {Response}", tokenRes.StatusCode, tokenError);
                return Results.Redirect($"{frontendUrl}/auth/login?message=Unexpected+error");
            }

            var tokenData = await tokenRes.Content.ReadFromJsonAsync<JsonElement>();
            discordAccessToken = tokenData.GetProperty("access_token").GetString()!;
            var tokenType = tokenData.GetProperty("token_type").GetString()!;

            http.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue(tokenType, discordAccessToken);

            var userRes = await http.GetAsync("https://discord.com/api/users/@me");
            if (!userRes.IsSuccessStatusCode)
            {
                var userError = await userRes.Content.ReadAsStringAsync();
                _logger.LogWarning("Discord user lookup failed with {StatusCode}: {Response}", userRes.StatusCode, userError);
                return Results.Redirect($"{frontendUrl}/auth/login?message=Unexpected+error");
            }

            discordUser = await userRes.Content.ReadFromJsonAsync<JsonElement>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Discord OAuth callback failed. Redirect URI: {RedirectUri}", redirectUri);
            return Results.Redirect($"{frontendUrl}/auth/login?message=Unexpected+error");
        }
        
        string discordId = discordUser.GetProperty("id").GetString()!;
        string discordUsername = discordUser.GetProperty("username").GetString()!;
        var discordEmail = discordUser.TryGetProperty("email", out JsonElement emailProperty)
            ? emailProperty.GetString()
            : null;

        if (string.IsNullOrWhiteSpace(discordEmail))
        {
            _logger.LogWarning("Discord account {DiscordId} did not provide an email address.", discordId);
            return Results.Redirect($"{frontendUrl}/auth/login?message=Discord+email+is+required");
        }
        
        if (mode == "auth")
        {
            var existingUser = await _db.Users.FirstOrDefaultAsync(u => u.DiscordId == discordId);

            int userId;
            if (existingUser == null)
            {
                // Register
                var newUser = new User
                {
                    Username = discordUsername,
                    Email = discordEmail,
                    DiscordId = discordId,
                    Discord = discordUsername,
                    Password = BCrypt.Net.BCrypt.HashPassword(discordId),
                    Verified = true,
                    Authentication = "discord",
                    RegDate = DateTime.UtcNow,
                    Referral = "",
                    AvatarUrl = GetRandomProfilePicture()
                };
                _db.Users.Add(newUser);
                await _db.SaveChangesAsync();
                existingUser = newUser;
            }

            if (existingUser.Authentication != "discord")
                return Results.Redirect($"{frontendUrl}/auth/login?message=Unexpected+error");

            var accessToken = _tokenService.GenerateAccessToken(existingUser, rememberMe);
            if (rememberMe)
            {
                var refreshToken = await _tokenService.CreateRefreshTokenAsync(existingUser.Id, _db);
                SetRefreshTokenCookie(context, refreshToken);
            }
            else
            {
                RemoveRefreshTokenCookie(context);
            }

            return Results.Redirect($"{frontendUrl}?accessToken={Uri.EscapeDataString(accessToken)}");
        }
        
        if (string.IsNullOrWhiteSpace(jwtToken))
            return Results.Redirect($"{frontendUrl}/?message=Unexpected+error");

        var tokenUser = _tokenService.GetClaimsFromToken(jwtToken);
        if (tokenUser == null)
            return Results.Redirect($"{frontendUrl}/?message=Unexpected+error");

        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == tokenUser.Id);
        if (user == null)
            return Results.Redirect($"{frontendUrl}/?message=Unexpected+error");

        if (user.Authentication == "discord")
            return Results.Redirect($"{frontendUrl}/?message=Ez+a+fiók+már+Discord-hoz+van+kötve");

        var discordAlreadyLinked = await _db.Users.AnyAsync(u => u.DiscordId == discordId);
        if (discordAlreadyLinked)
            return Results.Redirect($"{frontendUrl}/?message=Ez+a+Discord+fiók+már+más+fiókhoz+van+kötve");

        user.Discord = discordUsername;
        user.DiscordId = discordId;
        await _db.SaveChangesAsync();

        return Results.Redirect($"{frontendUrl}?message=Discord+fiók+sikeresen+összekapcsolva");
    }

    private string? ValidateFrontendReturnUrl(string? returnUrl)
    {
        if (string.IsNullOrWhiteSpace(returnUrl) ||
            !Uri.TryCreate(returnUrl, UriKind.Absolute, out var uri))
            return null;

        var host = uri.Host;
        var isHttps = uri.Scheme.Equals(Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase);
        var isLocalhost = host.Equals("localhost", StringComparison.OrdinalIgnoreCase);

        if (!isHttps && !isLocalhost)
            return null;

        if (host.EndsWith("crewly.com", StringComparison.OrdinalIgnoreCase) ||
            host.EndsWith("jatekoskereso.hu", StringComparison.OrdinalIgnoreCase) ||
            isLocalhost)
        {
            var port = uri.IsDefaultPort ? string.Empty : $":{uri.Port}";
            return $"{uri.Scheme}://{uri.Host}{port}";
        }

        return null;
    }

    private static string GetRequestOrigin(HttpContext context)
    {
        var scheme = context.Request.Headers["X-Forwarded-Proto"].FirstOrDefault() ?? context.Request.Scheme;
        var host = context.Request.Headers["X-Forwarded-Host"].FirstOrDefault() ?? context.Request.Host.Value;
        return $"{scheme}://{host}";
    }

    private string GetFrontendOrigin(HttpContext context)
    {
        var origin = context.Request.Headers.Origin.FirstOrDefault();
        var validatedOrigin = ValidateFrontendReturnUrl(origin);
        if (!string.IsNullOrWhiteSpace(validatedOrigin))
            return validatedOrigin;

        var referer = context.Request.Headers.Referer.FirstOrDefault();
        if (!string.IsNullOrWhiteSpace(referer) &&
            Uri.TryCreate(referer, UriKind.Absolute, out var refererUri))
        {
            var refererOrigin = $"{refererUri.Scheme}://{refererUri.Authority}";
            var validatedRefererOrigin = ValidateFrontendReturnUrl(refererOrigin);
            if (!string.IsNullOrWhiteSpace(validatedRefererOrigin))
                return validatedRefererOrigin;
        }

        return GetRequestOrigin(context);
    }

    #endregion

    #region Private Helper Methods
    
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

    private static void SetRefreshTokenCookie(HttpContext context, RefreshToken refreshToken)
    {
        var isLocalhost = context.Request.Host.Host.Equals("localhost", StringComparison.OrdinalIgnoreCase) || 
                          context.Request.Host.Host.Equals("127.0.0.1");

        var cookieOptions = new CookieOptions
        {
            HttpOnly = true,
            Secure = !isLocalhost,
            SameSite = isLocalhost ? SameSiteMode.Unspecified : SameSiteMode.None,
            Expires = refreshToken.ExpiresAt
        };
        context.Response.Cookies.Append("refreshToken", refreshToken.Token, cookieOptions);
    }

    private static void RemoveRefreshTokenCookie(HttpContext context)
    {
        var isLocalhost = context.Request.Host.Host.Equals("localhost", StringComparison.OrdinalIgnoreCase) || 
                          context.Request.Host.Host.Equals("127.0.0.1");
        
        var deleteCookieOptions = new CookieOptions
        {
            HttpOnly = true,
            Secure = !isLocalhost,
            SameSite = isLocalhost ? SameSiteMode.Unspecified : SameSiteMode.None
        };

        context.Response.Cookies.Delete("refreshToken", deleteCookieOptions);
    }
    
    // Tries payload.Name first, then the email prefix, then gives up
    private async Task<string?> ResolveUniqueUsernameAsync(string name, string email)
    {
        if (!await _db.Users.AnyAsync(u => u.Username == name))
            return name;

        var emailPrefix = email.Split('@')[0];
        if (!await _db.Users.AnyAsync(u => u.Username == emailPrefix))
            return emailPrefix;

        return null;
    }

    private async Task<bool> CheckIfUserHasForgotPasswordToken(int userId)
    {
        var forgotPassword = await _db.Forgotpasswords.FirstOrDefaultAsync(f => f.UserId == userId);
        if (forgotPassword == null) return false;

        if (forgotPassword.Date.AddMinutes(5) >= DateTime.UtcNow) return true;
        _db.Forgotpasswords.Remove(forgotPassword);
        await _db.SaveChangesAsync();
        return false;
    }

    private async Task<string> CreateForgotPassword(int userId)
    {
        var forgotPassword = new Forgotpassword
        {
            UserId = userId,
            Token = _tokenService.GenerateToken(6),
            Date = DateTime.UtcNow
        };

        _db.Forgotpasswords.Add(forgotPassword);
        await _db.SaveChangesAsync();

        return forgotPassword.Token;
    }

    private async Task InsertReferralAsync(User user, string referral)
    {
        if (string.IsNullOrWhiteSpace(referral)) return;
        
        var invitedBy = await _db.Users.FirstOrDefaultAsync(u => u.Username == referral);
        if (invitedBy == null) return;

        if (invitedBy.Id == user.Id) return;
        
        var invite = new UserInvited
        {
            UserId = user.Id,
            InvitedByUserId = invitedBy.Id,
            Date = DateTime.UtcNow
        };

        user.Referral = invitedBy.Username;

        _db.UserInviteds.Add(invite);
        await _db.SaveChangesAsync();
    }

    private static string GetRandomProfilePicture()
    {
        try
        {
            var avatarPath = Path.Combine(AppContext.BaseDirectory, "../../../Public/user/avatars/");

            if (!Directory.Exists(avatarPath))
            {
                Console.WriteLine($"Avatar error: The folder is not found here: {avatarPath}");
                return "DefaultProfilePicture.png";
            }

            var avatars = Directory.GetFiles(avatarPath, "*.png")
                .Select(Path.GetFileName)
                .ToList();

            if (avatars.Count == 0) return "DefaultProfilePicture.png";

            var rndIndex = Random.Shared.Next(avatars.Count);

            return avatars[rndIndex]!;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error while selecting avatar: {ex.Message}");
            return "DefaultProfilePicture.png";
        }
    }

    private async Task CreateLoginAttemptsAsync(LoginUserRequest req, bool success, string message, HttpContext context)
    {
        var userAgent = context.Request.Headers.UserAgent.ToString();
        
        var ip = context.Request.Headers["X-Forwarded-For"].FirstOrDefault()
                 ?? context.Connection.RemoteIpAddress?.ToString();

        var attempt = new LoginAttempt
        {
            Identifier = req.Identifier,
            Success = success,
            UserAgent = userAgent,
            Message = message,
            Ip = ip ?? "",
            Date = DateTime.UtcNow
        };

        _db.LoginAttempts.Add(attempt);
        await _db.SaveChangesAsync();
    }

    private async Task<string> CreateVerifyTokenAsync(int userId)
    {
        var token = _tokenService.GenerateToken(32);

        var verifyEmail = new Verifyemail
        {
            UserId = userId,
            Token = token,
            Date = DateTime.UtcNow
        };

        _db.Verifyemails.Add(verifyEmail);
        await _db.SaveChangesAsync();

        return token;
    }
    private bool IsValidUrl(string? url)
    {
        if (string.IsNullOrWhiteSpace(url))
            return true;

        if (url.StartsWith('/') && !url.StartsWith("//") && Uri.TryCreate(url, UriKind.Relative, out _))
            return true;

        if (Uri.TryCreate(url, UriKind.Absolute, out var absoluteUri) &&
            (absoluteUri.Scheme == Uri.UriSchemeHttp || absoluteUri.Scheme == Uri.UriSchemeHttps))
        {
            var host = absoluteUri.Host;
            
            bool isDevelopment = _env.IsDevelopment();
            
            if (host.EndsWith("crewly.com", StringComparison.OrdinalIgnoreCase) || 
                host.EndsWith("jatekoskereso.hu", StringComparison.OrdinalIgnoreCase) ||
            (isDevelopment && host.Equals("localhost", StringComparison.OrdinalIgnoreCase)))
            {
                return true;
            }
        }

        return false;
    }
    #endregion
}