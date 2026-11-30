using System.Security.Claims;

namespace CrewlyAPI.Modules.Logs;

public interface ILogService
{
    Task<string> GetLogAsync(string date, ClaimsPrincipal user);
    List<string> GetLogsAsync(ClaimsPrincipal user);
}