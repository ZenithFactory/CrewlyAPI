using System.Security.Claims;
using CrewlyAPI.Shared.Mappers.Responses;

namespace CrewlyAPI.Modules.Ad;

public interface IAdService
{
    Task<AdResponse?> StartRewardAsync(ClaimsPrincipal user);
    Task<float> VerifyRewardAsync(ClaimsPrincipal user);
    Task<Models.Ad?> GetAdAsync();
}