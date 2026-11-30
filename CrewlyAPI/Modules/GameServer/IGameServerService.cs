using System.Security.Claims;
using CrewlyAPI.Modules.GameServer.Requests;
using CrewlyAPI.Modules.GameServer.Requests.Admin;
using CrewlyAPI.Shared.Mappers.Responses.Gameserver;
using CrewlyAPI.Shared.Mappers.Responses.Post;
using CrewlyAPI.Shared.Mappers.Responses.Shop;
using CrewlyAPI.Shared.Services.GameStatistics;

namespace CrewlyAPI.Modules.GameServer;

public interface IGameServerService
{
    Task<List<GameServerResponse>> GetGameServersAsync(int page, ClaimsPrincipal? user);
    Task<GameServerResponse> GetGameServerByIdAsync(int id, ClaimsPrincipal? user);
    Task<PostServerResponse> CreateGameServerAsync(CreateGameServerRequest dto, ClaimsPrincipal user);
    Task<PostServerResponse> UpdateGameServerAsync(int id, UpdateGameServerRequest dto, ClaimsPrincipal user);
    Task<string> UploadGameServerBannerAsync(int id, IFormFile file, ClaimsPrincipal user);
    Task<string> UploadGameServerLogoAsync(int id, IFormFile file, ClaimsPrincipal user);
    Task DeleteGameServerByIdAsync(int id, ClaimsPrincipal user);
    Task RateAsync(int id, RateGameServerRequest dto, ClaimsPrincipal user);
    Task<bool> ToggleRatingLikeAsync(int ratingId, ClaimsPrincipal user);
    Task DeleteRatingAsync(int id, ClaimsPrincipal user);
    Task<object> AddButtonAsync(int id, GameServerButtonRequest dto, ClaimsPrincipal user);
    Task DeleteButtonAsync(int id, int buttonId, ClaimsPrincipal user);
    Task<GameStatisticsResult> GetAnalyticsAsync(int id);
    Task<List<object>> GetAdminsAsync(int id, ClaimsPrincipal user);
    Task<object> AddAdminAsync(int id, AddGameServerAdminRequest dto, ClaimsPrincipal user);
    Task DeleteAdminAsync(int id, int adminId, ClaimsPrincipal user);
    Task ConnectDiscordAsync(int id, ConnectDiscordRequest dto, ClaimsPrincipal user);
    Task<List<UserPurchasedItemResponse>> GetGameServerStylesAsync(int id, ClaimsPrincipal user);
    Task<bool?> ToggleGameServerStyleAsync(int id, int purchaseId, ClaimsPrincipal user);
    Task<List<GameServerGalleryImageResponse>> GetGalleryAsync(int id);
    Task<List<GameServerGalleryImageResponse>> UpdateGalleryOrderAsync(int id, UpdateGameServerGalleryOrderRequest dto, ClaimsPrincipal user);
    Task<GameServerGalleryImageResponse> UploadGalleryImageAsync(int id, IFormFile file, ClaimsPrincipal user);
    Task DeleteGalleryImageAsync(int id, int imageId, ClaimsPrincipal user);
    Task<GameServerGridResponse> GetGridAsync(int id);
    Task<GameServerGridResponse> UpdateGridAsync(int id, UpdateGameServerGridRequest dto, ClaimsPrincipal user);
    Task<object> GetGameServerBadgesAsync(int id, ClaimsPrincipal user);
    Task<List<GameServerBadgeResponse>> UpdateGameServerBadgesAsync(int id, UpdateGameServerBadgesRequest dto, ClaimsPrincipal user);
}