using System.Security.Claims;
using CrewlyAPI.Modules.DiscordServer.Requests;
using CrewlyAPI.Shared.Mappers.Responses.DcServer;
using CrewlyAPI.Shared.Mappers.Responses.Shop;

namespace CrewlyAPI.Modules.DiscordServer;

public interface IDiscordServerService
{
    Task<List<DcServerDetailedResponse>> GetDiscordServersAsync(int page, ClaimsPrincipal? user);
    Task<DcServerDetailedResponse> GetDiscordServerByIdAsync(int id, ClaimsPrincipal? user);
    Task CreateDiscordServerAsync(CreateDiscordServerRequest dto, ClaimsPrincipal user);
    Task UpdateDiscordServerAsync(UpdateDiscordServerRequest dto, ClaimsPrincipal user, int id);
    Task<string> UploadDiscordServerBannerAsync(int id, IFormFile file, ClaimsPrincipal user);
    Task DeleteDiscordServerAsync(int id, ClaimsPrincipal user);
    Task RateDiscordServerAsync(RateDiscordServerRequest dto, int id, ClaimsPrincipal user);
    Task DeleteRatingAsync(int id, ClaimsPrincipal user);
    Task<bool> ToggleRatingLikeAsync(int rateId, ClaimsPrincipal user);
    Task<DcServerGridResponse> GetDiscordServerGridAsync(int id);
    Task<DcServerGridResponse> UpdateDiscordServerGridAsync(int id, UpdateDiscordServerGridRequest req, ClaimsPrincipal user);
    Task<List<UserPurchasedItemResponse?>> GetDiscordServerStylesAsync(int id, ClaimsPrincipal user);
    Task<bool?> ToggleDiscordServerStyleAsync(int id, int purchaseId, ClaimsPrincipal user);
    Task<DcServerDataResponse> GetDiscordServerDataAsync(string invite, bool isDcServerCreation = false);
    Task<List<DcServerCategoryResponse?>> GetDiscordServerCategoriesAsync();
}