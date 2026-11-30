using Microsoft.EntityFrameworkCore;
using CrewlyAPI.Data;
using CrewlyAPI.Models;
using CrewlyAPI.Shared.Services.Blup.Requests;
using CrewlyAPI.Shared.Services.Token;
using CrewlyAPI.Shared.Utils.ResponseMessages;

namespace CrewlyAPI.Shared.Services.Blup;

public class BlupService : IBlupService
{
    private readonly AppDbContext _db;
    private readonly TokenService _tokenService;
    private readonly ResponseMessagesContainer _messages = ResponseMessages.Get();

    public BlupService(AppDbContext db, TokenService tokenService)
    {
        _db = db;
        _tokenService = tokenService;
    }

    public async Task<IResult> GiveBlupToDiscordServerAsync(int serverId, GiveBlupRequest request, string token)
        => await GiveBlupInternalAsync(serverId, BlupTargetType.DiscordServer, request, token);

    public async Task<IResult> GiveBlupToGameServerAsync(int serverId, GiveBlupRequest request, string token)
        => await GiveBlupInternalAsync(serverId, BlupTargetType.GameServer, request, token);

    private async Task<IResult> GiveBlupInternalAsync(
        int targetId, 
        BlupTargetType targetType, 
        GiveBlupRequest request,
        string token)
    {
        // 1. GET USER FROM TOKEN
        var tokenUser = _tokenService.GetClaimsFromToken(token);
        if (tokenUser == null)
            return Results.Unauthorized();

        var user = await _db.Users.FirstOrDefaultAsync(x => x.Id == tokenUser.Id);
        if (user is null)
            return Results.Ok(new { success = false, message = _messages.Error.USER_NOT_FOUND });

        // 2. COMMON VARIABLES FOR THE LOGIC
        User ownerUser;
        var hasGivenLastMonth = false;
        string successMessage;
        var oneMonthAgo = DateTime.UtcNow.AddMonths(-1);

        // 3. GETTING SERVER SPECIFIC DATA
        if (targetType == BlupTargetType.DiscordServer)
        {
            var dcServer = await _db.DcServers
                .Include(d => d.User)
                .FirstOrDefaultAsync(d => d.Id == targetId);

            if (dcServer == null)
                return Results.Ok(new { success = false, message = _messages.Error.DC_SERVER_NOT_FOUND });

            ownerUser = dcServer.User;
            successMessage = _messages.Info.SUCCESSFULLY_GAVED_BLUP_TO_DISCORD_SERVER;

            if (request.IsGift)
            {
                hasGivenLastMonth = await _db.DcServerBlupGivens
                    .AnyAsync(x => x.UserId == user.Id && x.Date >= oneMonthAgo);
            }
        }
        else // GameServer
        {
            var gameServer = await _db.Gameservers
                .Include(g => g.User)
                .FirstOrDefaultAsync(g => g.Id == targetId);

            if (gameServer == null)
                return Results.Ok(new { success = false, message = _messages.Error.GAME_SERVER_NOT_FOUND });

            ownerUser = gameServer.User;
            successMessage = _messages.Info.SUCCESSFULLY_GAVED_BLUP_TO_GAME_SERVER;

            if (request.IsGift)
            {
                hasGivenLastMonth = await _db.GameserverBlupGivens
                    .AnyAsync(b => b.UserId == user.Id && b.Date >= oneMonthAgo);
            }
        }

        int amountToAdd;

        // 4. COMMON BUSINESS LOGIC, BLUP DEDUCTION OR MONTHLY FREE CHECK
        if (request.IsGift)
        {
            if (hasGivenLastMonth)
            {
                return Results.Json(new
                {
                    success = false,
                    message = _messages.Error.YOU_ALREADY_GAVE_BLUP_IN_THIS_MONTH
                }, statusCode: StatusCodes.Status403Forbidden);
            }

            amountToAdd = 1;
        }
        else
        {
            if (user.Id == ownerUser.Id)
            {
                return Results.Ok(new
                {
                    success = false,
                    message = _messages.Error.CANNOT_GIVE_BLUP_TO_OWN_SERVER
                });
            }
            if (user.Blups < request.Amount)
            {
                return Results.Ok(new
                {
                    success = false,
                    message = _messages.Error.NOT_ENOUGH_BLUP
                });
            }

            user.Blups -= request.Amount;
            amountToAdd = request.Amount;
        }

        // 5. SEND BLUP TO OWNER AND LOG
        ownerUser.Blups += amountToAdd;
        var nowUtc = DateTime.UtcNow;

        if (targetType == BlupTargetType.DiscordServer)
        {
            _db.DcServerBlupGivens.Add(new DcServerBlupGiven
            {
                DcserverId = targetId,
                UserId = user.Id,
                Date = nowUtc
            });
        }
        else
        {
            _db.GameserverBlupGivens.Add(new GameserverBlupGiven
            {
                GameServerId = targetId,
                UserId = user.Id,
                Date = nowUtc
            });
        }

        await _db.SaveChangesAsync();

        return Results.Ok(new
        {
            success = true,
            message = successMessage
        });
    }
}