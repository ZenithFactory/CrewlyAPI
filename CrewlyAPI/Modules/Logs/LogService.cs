using System.Security.Claims;
using CrewlyAPI.Shared.Exceptions;
using CrewlyAPI.Shared.Services.Token;
using CrewlyAPI.Shared.Utils.ResponseMessages;

namespace CrewlyAPI.Modules.Logs;

public class LogService : ILogService
{
    #region Fields & Constructor

    private readonly TokenService _tokenService;
    private readonly ResponseMessagesContainer _messages = ResponseMessages.Get();

    public LogService(TokenService tokenService)
    {
        _tokenService = tokenService;
    }

    #endregion
    
    #region Server CRUD Operations

    public async Task<string> GetLogAsync(string date, ClaimsPrincipal user)
    {
        ValidateModerator(user);
        
        var fileName = Path.GetFileName($"log-{date}.txt");
        var path = Path.Combine(Directory.GetCurrentDirectory(), "Logs", fileName);
            
        if (!File.Exists(path))
            throw new KeyNotFoundException(_messages.Error.NOT_FOUND);
            
        return await File.ReadAllTextAsync(path);
    }

    public List<string> GetLogsAsync(ClaimsPrincipal user)
    {
        ValidateModerator(user);
        
        var logsPath = Path.Combine(Directory.GetCurrentDirectory(), "Logs");
        if (!Directory.Exists(logsPath))
            return [];
            
        return Directory.GetFiles(logsPath, "log-*.txt")
            .Select(f => Path.GetFileNameWithoutExtension(f).Replace("log-", ""))
            .OrderByDescending(d => d)
            .ToList();
    }

    private void ValidateModerator(ClaimsPrincipal user)
    {
        var isModerator = user.HasClaim("moderator", "1");

        if (!isModerator)
            throw new ForbiddenException(_messages.Error.ACCESS_DENIED);
    }

    #endregion
}