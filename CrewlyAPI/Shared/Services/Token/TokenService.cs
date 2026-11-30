using System.IdentityModel.Tokens.Jwt;
using System.Linq.Expressions;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using CrewlyAPI.Data;
using CrewlyAPI.Models;
using CrewlyAPI.Shared.Services.Token.Responses;
using JwtRegisteredClaimNames = Microsoft.IdentityModel.JsonWebTokens.JwtRegisteredClaimNames;

namespace CrewlyAPI.Shared.Services.Token;

public class TokenService
{
    private readonly string _secretKey;
    private readonly int _expirationMinutes;
    private readonly int _expirationDays;

    public TokenService()
    {
        _secretKey = Environment.GetEnvironmentVariable("JWT_SECRET")!;
        _expirationMinutes = Convert.ToInt32(Environment.GetEnvironmentVariable("JWT_EXPIRATION_MINUTES"));
        _expirationDays = Convert.ToInt32(Environment.GetEnvironmentVariable("TOKEN_EXPIRATION_DAYS"));
    }

    public string GenerateAccessToken(User user, bool rememberMe = false)
    {
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim("username", user.Username),
            new Claim("moderator", user.Moderator == 1 ? "1" : "0"),
            new Claim("disabled", user.Disabled ? "1" : "0"),
            new Claim("verified", user.Verified ? "1" : "0")
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secretKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            claims: claims,
            expires: rememberMe
                ? DateTime.UtcNow.AddMinutes(_expirationMinutes)
                : DateTime.UtcNow.AddDays(_expirationDays),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public string GenerateToken(int length)
    {
        const string randomChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
        return string.Create(length: length, randomChars, (buffer, chars) =>
        {
            RandomNumberGenerator.GetItems(chars, buffer);
        });
    }
    
    public string GeneratePartnerCode()
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";

        var randomNumber = RandomNumberGenerator.GetInt32(0, 10000);

        var randomString = string.Create(12, chars, (buffer, availableChars) =>
        {
            RandomNumberGenerator.GetItems(availableChars, buffer);
        });

        return $"JKDP-{randomNumber}-{randomString}";
    }

    public TokenUserResponse? GetClaimsFromToken(string token)
    {
        if (string.IsNullOrWhiteSpace(token)) return null;

        if (token.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            token = token[7..].Trim();

        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.UTF8.GetBytes(_secretKey);

        try
        {
            var validationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = false,
                ValidateAudience = false,
                ClockSkew = TimeSpan.Zero
            };

            var principal = tokenHandler.ValidateToken(token, validationParameters, out var validatedToken);

            if (validatedToken is not JwtSecurityToken jwtToken ||
                !jwtToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.OrdinalIgnoreCase))
                return null;

            var expirationDateUtc = jwtToken.ValidTo;
            
            return new TokenUserResponse
            {
                Id = int.Parse(principal.FindFirst(ClaimTypes.NameIdentifier)?.Value 
                               ?? principal.FindFirst("sub")?.Value ?? "0"),
            
                Email = principal.FindFirst(ClaimTypes.Email)?.Value 
                        ?? principal.FindFirst("email")?.Value ?? string.Empty,
            
                Username = principal.FindFirst("username")?.Value ?? string.Empty,
            
                Moderator = principal.FindFirst("moderator")?.Value is "1" or "True",
                Disabled = principal.FindFirst("disabled")?.Value is "1" or "True",
                Verified = principal.FindFirst("verified")?.Value is "1" or "True",
                ValidTo = expirationDateUtc
            };
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Token decoding error: {ex.Message}");
            return null;
        }
    }

    public async Task<User?> GetUserFromToken(
        string token, 
        AppDbContext db,
        params Expression<Func<User, object>>[] includes)
    {
        var tokenUser = GetClaimsFromToken(token);
        if (tokenUser == null) return null;
        
        var query = db.Users.AsQueryable();
        
        foreach (var include in includes)
        {
            query = query.Include(include);
        }
        
        return await query.FirstOrDefaultAsync(u => u.Id == tokenUser.Id);
    }
    
    private string GenerateRefreshToken() => Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));

    public async Task<RefreshToken> CreateRefreshTokenAsync(int userId, AppDbContext db)
    {
        var old = await db.RefreshTokens
            .Where(r => r.UserId == userId)
            .ToListAsync();
        db.RefreshTokens.RemoveRange(old);
        
        var refreshToken = new RefreshToken
        {
            UserId = userId,
            Token = GenerateRefreshToken(),
            ExpiresAt = DateTime.UtcNow.AddDays(_expirationDays),
            CreatedAt = DateTime.UtcNow
        };
        
        db.RefreshTokens.Add(refreshToken);
        await db.SaveChangesAsync();
        
        return refreshToken;
    }
}