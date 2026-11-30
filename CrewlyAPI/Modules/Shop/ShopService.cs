using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using CrewlyAPI.Data;
using CrewlyAPI.Models;
using CrewlyAPI.Modules.Shop.Requests;
using CrewlyAPI.Shared.Services.Token;
using CrewlyAPI.Shared.Utils.ResponseMessages;
using static CrewlyAPI.Shared.Mappers.ResponseMapper;

namespace CrewlyAPI.Modules.Shop;

public class ShopService
{
    #region Fields & Constructor

    private readonly AppDbContext _context;
    private readonly TokenService _tokenService;
    private readonly ResponseMessagesContainer _messages = ResponseMessages.Get();

    public ShopService(AppDbContext context, TokenService tokenService)
    {
        _context = context;
        _tokenService = tokenService;
    }

    #endregion

    #region Server CRUD Operations

    public async Task<IResult> GetShopItemsAsync(string? token, int? categoryId, string? type)
    {
        var tokenUser = token != null ? _tokenService.GetClaimsFromToken(token) : null;
        var userId = tokenUser?.Id;

        var query = _context.ShopItems.Include(s => s.Category).AsQueryable();

        if (categoryId.HasValue)
        {
            query = query.Where(s => s.CategoryId == categoryId.Value);
        }

        if (!string.IsNullOrEmpty(type))
        {
            query = type switch
            {
                "discord" => query.Where(s => EF.Functions.Like(s.Category.Category, "dc_%")),
                "gameserver" => query.Where(s => EF.Functions.Like(s.Category.Category, "gs_%")),
                "user" => query.Where(s => EF.Functions.Like(s.Category.Category, "us_%")),
                _ => query
            };
        }

        var itemsQuery = await query.OrderByDescending(s => s.CreatedAt).ToListAsync();
        var items = itemsQuery.Select(s => s.MapToResponse()).ToList();

        if (!userId.HasValue) return Results.Ok(new { success = true, items, purchasedItems = (object?)null });
        var purchasedQuery = _context.UserPurchasedItems
            .Include(p => p.ShopItem)
            .Include(p => p.Category)
            .Where(p => p.UserId == userId.Value);
            
        if (categoryId.HasValue)
        {
            purchasedQuery = purchasedQuery.Where(p => p.CategoryId == categoryId.Value);
        }

        if (!string.IsNullOrEmpty(type))
        {
            purchasedQuery = type switch
            {
                "discord" => purchasedQuery.Where(p => EF.Functions.Like(p.Category.Category, "dc_%")),
                "gameserver" => purchasedQuery.Where(p => EF.Functions.Like(p.Category.Category, "gs_%")),
                "user" => purchasedQuery.Where(p => EF.Functions.Like(p.Category.Category, "us_%")),
                _ => purchasedQuery
            };
        }

        var purchasedItemsQuery = await purchasedQuery.ToListAsync();
        var purchasedItems = purchasedItemsQuery.Select(p => p.MapToResponse()).ToList();

        return Results.Ok(new { success = true, items, purchasedItems });
    }

    public async Task<IResult> BuyItemAsync(string? token, BuyItemRequest request)
    {
        var tokenUser = token != null ? _tokenService.GetClaimsFromToken(token) : null;
        if (tokenUser == null) return Results.Unauthorized();
        var userId = tokenUser.Id;

        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var item = await _context.ShopItems.Include(s => s.Category).FirstOrDefaultAsync(s => s.Id == request.ItemId);
            if (item == null) return Results.Ok(new { success = false, message = _messages.Error.SHOP_ITEM_NOT_FOUND });

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null) return Results.Unauthorized();

            if (user.Blups < item.Price) return Results.Conflict(new { success = false, message = _messages.Error.NOT_ENOUGH_BLUP });

            var catName = item.Category?.Category ?? "";

            if (catName.StartsWith("dc_"))
            {
                var dcTarget = await _context.DcServers.FirstOrDefaultAsync(d => d.Id == request.TargetId);
                if (dcTarget == null)
                {
                    var isGs = await _context.Gameservers.AnyAsync(g => g.Id == request.TargetId);
                    if (isGs)
                    {
                        return Results.Conflict(new { success = false, message = _messages.Error.INVALID_TARGET });
                    }
                    return Results.NotFound(new { success = false, message = _messages.Error.NOT_FOUND });
                }

                if (dcTarget.UserId != userId)
                {
                    return Results.Json(new { success = false, message = "NOT_YOURS" }, statusCode: StatusCodes.Status403Forbidden);
                }
                
                if (item.Type == "badge_slot")
                {
                    if (dcTarget.PurchasedBadgeSlots >= 2) return Results.Conflict(new { success = false, message = _messages.Error.MAX_SLOTS_REACHED });
                    dcTarget.PurchasedBadgeSlots++;
                }
                else if (item.Type == "link_slot")
                {
                    if (dcTarget.PurchasedLinkSlots >= 2) return Results.Conflict(new { success = false, message = _messages.Error.MAX_SLOTS_REACHED });
                    dcTarget.PurchasedLinkSlots++;
                }
            }
            else if (catName.StartsWith("gs_"))
            {
                var gsTarget = await _context.Gameservers.FirstOrDefaultAsync(g => g.Id == request.TargetId);
                if (gsTarget == null)
                {
                    var isDc = await _context.DcServers.AnyAsync(d => d.Id == request.TargetId);
                    if (isDc)
                    {
                        return Results.Conflict(new { success = false, message = _messages.Error.INVALID_TARGET });
                    }
                    return Results.NotFound(new { success = false, message = _messages.Error.NOT_FOUND });
                }

                if (gsTarget.UserId != userId)
                {
                    return Results.Json(new { success = false, message = "NOT_YOURS" }, statusCode: StatusCodes.Status403Forbidden);
                }

                if (item.Type == "badge_slot")
                {
                    if (gsTarget.PurchasedBadgeSlots >= 2) return Results.Conflict(new { success = false, message = _messages.Error.MAX_SLOTS_REACHED });
                    gsTarget.PurchasedBadgeSlots++;
                }
                else if (item.Type == "link_slot")
                {
                    if (gsTarget.PurchasedLinkSlots >= 2) return Results.Conflict(new { success = false, message = _messages.Error.MAX_SLOTS_REACHED });
                    gsTarget.PurchasedLinkSlots++;
                }
                else if (item.Type == "gallery_slot")
                {
                    if (gsTarget.PurchasedGallerySlots >= 4) return Results.Conflict(new { success = false, message = _messages.Error.MAX_SLOTS_REACHED });
                    gsTarget.PurchasedGallerySlots++;
                }
            }

            if (item.Type != "badge_slot" && item.Type != "link_slot")
            {
                var existing = await _context.UserPurchasedItems.FirstOrDefaultAsync(p => p.UserId == userId && p.ShopItemId == request.ItemId && p.TargetId == request.TargetId);
                if (existing != null) return Results.Conflict(new { success = false, message = _messages.Error.ALREADY_OWNED });
            }

            string? finalCustomData = null;

            if (item.IsCustom)
            {
                if (request.CustomData == null) return Results.BadRequest(new { success = false, message = _messages.Error.CUSTOM_DATA_REQUIRED });

                Dictionary<string, string>? customDataDict = null;
                try
                {
                    var customDataJson = JsonSerializer.Serialize(request.CustomData);
                    
                    if (request.CustomData is JsonElement element && element.ValueKind == JsonValueKind.String)
                    {
                        var stringValue = element.GetString();
                        if (!string.IsNullOrEmpty(stringValue))
                        {
                            customDataDict = JsonSerializer.Deserialize<Dictionary<string, string>>(stringValue);
                        }
                    }
                    else
                    {
                        customDataDict = JsonSerializer.Deserialize<Dictionary<string, string>>(customDataJson);
                    }
                }
                catch
                {
                    return Results.BadRequest(new { success = false, message = _messages.Error.INVALID_CUSTOM_DATA });
                }

                if (customDataDict == null) return Results.BadRequest(new { success = false, message = _messages.Error.CUSTOM_DATA_REQUIRED });

                var hexRegex = new Regex(@"^#([0-9A-F]{3}){1,2}$", RegexOptions.IgnoreCase);
                var imageRegex = new Regex(@"^[a-zA-Z0-9_-]+\.(png|jpg|jpeg|webp)$", RegexOptions.IgnoreCase);
                var itemKey = item.ItemKey?.ToUpper() ?? "";

                if (itemKey.Contains("SIMPLE"))
                {
                    if (!customDataDict.TryGetValue("hex", out var hex) || !hexRegex.IsMatch(hex)) return Results.BadRequest(new { success = false, message = _messages.Error.INVALID_CUSTOM_DATA });
                    finalCustomData = JsonSerializer.Serialize(new { hex = hex });
                }
                else if (itemKey.Contains("GRADIENT"))
                {
                    if (!customDataDict.TryGetValue("hex1", out var hex1) || !customDataDict.TryGetValue("hex2", out var hex2) || 
                        !hexRegex.IsMatch(hex1) || !hexRegex.IsMatch(hex2)) return Results.BadRequest(new { success = false, message = _messages.Error.INVALID_CUSTOM_DATA });
                    finalCustomData = JsonSerializer.Serialize(new { hex1 = hex1, hex2 = hex2 });
                }
                else if (itemKey.Contains("IMAGE") || itemKey.Contains("BACKGROUND"))
                {
                    if (!customDataDict.TryGetValue("image", out var image) || !imageRegex.IsMatch(image)) return Results.BadRequest(new { success = false, message = _messages.Error.INVALID_CUSTOM_DATA });
                    finalCustomData = JsonSerializer.Serialize(new { image = image });
                }
                else
                {
                    if (customDataDict.TryGetValue("hex", out var h) && hexRegex.IsMatch(h))
                    {
                        finalCustomData = JsonSerializer.Serialize(new { hex = h });
                    }
                    else if (customDataDict.TryGetValue("hex1", out var h1) && customDataDict.TryGetValue("hex2", out var h2) && hexRegex.IsMatch(h1) && hexRegex.IsMatch(h2))
                    {
                        finalCustomData = JsonSerializer.Serialize(new { hex1 = h1, hex2 = h2 });
                    }
                    else if (customDataDict.TryGetValue("image", out var img) && imageRegex.IsMatch(img))
                    {
                        finalCustomData = JsonSerializer.Serialize(new { image = img });
                    }
                    else
                    {
                        return Results.BadRequest(new { success = false, message = _messages.Error.CUSTOM_DATA_REQUIRED });
                    }
                }
            }
            else
            {
                if (request.CustomData != null) return Results.BadRequest(new { success = false, message = _messages.Error.FIELD_NOT_REQUIRED });
            }

            user.Blups -= item.Price;
            
            var purchase = new UserPurchasedItem
            {
                UserId = userId,
                ShopItemId = item.Id,
                CategoryId = item.CategoryId,
                TargetId = request.TargetId,
                IsActive = false,
                CustomData = finalCustomData,
                PurchasedAt = DateTime.UtcNow
            };

            _context.UserPurchasedItems.Add(purchase);
            await _context.SaveChangesAsync();

            if (item.Type == "gift")
            {
                var gift = new ShopGiftTransfer
                {
                    PurchasedItemId = purchase.Id,
                    Status = "pending",
                    CreatedAt = DateTime.UtcNow
                };
                _context.ShopGiftTransfers.Add(gift);
                await _context.SaveChangesAsync();
            }

            await transaction.CommitAsync();
            return Results.Ok(new { success = true, purchaseId = purchase.Id });
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            return Results.Json(new { success = false, message = _messages.Error.UNEXPECTED_ERROR_HAPPEND, exception = ex.InnerException != null ? ex.InnerException.Message : ex.Message }, statusCode: StatusCodes.Status500InternalServerError);
        }
    }

    public async Task<IResult> ApplyItemAsync(string? token, int purchaseId)
    {
        var tokenUser = token != null ? _tokenService.GetClaimsFromToken(token) : null;
        if (tokenUser == null) return Results.Unauthorized();
        var userId = tokenUser.Id;

        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var purchase = await _context.UserPurchasedItems.Include(p => p.ShopItem).Include(p => p.Category).FirstOrDefaultAsync(p => p.Id == purchaseId && p.UserId == userId);
            if (purchase == null) return Results.Ok(new { success = false, message = _messages.Error.NOT_FOUND }); 

            if (purchase.IsActive == true) return Results.Conflict(new { success = false, message = _messages.Error.ALREADY_ACTIVE });

            var itemType = purchase.ShopItem.Type;

            var activeItemsToDeactivate = await _context.UserPurchasedItems
                .Include(p => p.ShopItem)
                .Where(p => p.TargetId == purchase.TargetId && p.CategoryId == purchase.CategoryId && p.ShopItem.Type == itemType && p.IsActive == true)
                .ToListAsync();

            foreach (var p in activeItemsToDeactivate)
            {
                p.IsActive = false;
            }

            purchase.IsActive = true;

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return Results.Ok(new { success = true });
        }
        catch
        {
            await transaction.RollbackAsync();
            return Results.Json(new { success = false, message = _messages.Error.UNEXPECTED_ERROR_HAPPEND }, statusCode: StatusCodes.Status500InternalServerError);
        }
    }
    
    public async Task<IResult> ToggleItemAsync(string? token, int purchaseId)
    {
        var tokenUser = token != null ? _tokenService.GetClaimsFromToken(token) : null;
        if (tokenUser == null) return Results.Unauthorized();
        var userId = tokenUser.Id;

        await using (var transaction = await _context.Database.BeginTransactionAsync())
        {
            try
            {
                var purchase = await _context.UserPurchasedItems
                    .Include(p => p.ShopItem)
                    .Include(p => p.Category)
                    .FirstOrDefaultAsync(p => p.Id == purchaseId && p.UserId == userId);

                if (purchase == null)
                    return Results.NotFound(new
                        { success = false, message = _messages.Error.PURCHASED_ITEM_NOT_FOUND });

                if (purchase.IsActive == true)
                {
                    purchase.IsActive = false;
                }
                else
                {
                    var itemType = purchase.ShopItem.Type;
                    var activeItemsToDeactivate = await _context.UserPurchasedItems
                        .Include(p => p.ShopItem)
                        .Where(p => p.TargetId == purchase.TargetId && p.CategoryId == purchase.CategoryId &&
                                    p.ShopItem.Type == itemType && p.IsActive == true)
                        .ToListAsync();

                    foreach (var p in activeItemsToDeactivate)
                    {
                        p.IsActive = false;
                    }

                    purchase.IsActive = true;
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Results.Ok(new { success = true, isActive = purchase.IsActive });
            }
            catch
            {
                await transaction.RollbackAsync();
                return Results.Json(new { success = false, message = _messages.Error.UNEXPECTED_ERROR_HAPPEND },
                    statusCode: StatusCodes.Status500InternalServerError);
            }
        }
    }

    public async Task<IResult> GetShopCategoriesAsync(string? type)
    {
        var query = _context.ShopItemCategories.AsQueryable();

        if (!string.IsNullOrEmpty(type))
        {
            if (type == "discord")
                query = query.Where(c => EF.Functions.Like(c.Category, "dc_%"));
            else if (type == "gameserver")
                query = query.Where(c => EF.Functions.Like(c.Category, "gs_%"));
            else if (type == "user")
                query = query.Where(c => EF.Functions.Like(c.Category, "us_%"));
        }

        var categoriesQuery = await query.ToListAsync();
        var categories = categoriesQuery.Select(c => c.MapToResponse()).ToList();
        return Results.Ok(new { success = true, categories });
    }

    public async Task<IResult> GetPurchasedItemsListAsync(string? token, int? categoryId, string? type, int? targetId = null)
    {
        var tokenUser = token != null ? _tokenService.GetClaimsFromToken(token) : null;
        if (tokenUser == null) return Results.Unauthorized();
        var userId = tokenUser.Id;

        var query = _context.UserPurchasedItems
            .Include(p => p.ShopItem)
            .Include(p => p.Category)
            .Where(p => p.UserId == userId)
            .AsQueryable();

        if (categoryId.HasValue)
        {
            query = query.Where(p => p.CategoryId == categoryId.Value);
        }

        if (targetId.HasValue)
        {
            query = query.Where(p => p.TargetId == targetId.Value);
        }

        if (!string.IsNullOrEmpty(type))
        {
            query = type switch
            {
                "discord" => query.Where(p => EF.Functions.Like(p.Category.Category, "dc_%")),
                "gameserver" => query.Where(p => EF.Functions.Like(p.Category.Category, "gs_%")),
                "user" => query.Where(p => EF.Functions.Like(p.Category.Category, "us_%")),
                _ => query
            };
        }

        var resultQuery = await query.OrderByDescending(p => p.PurchasedAt).ToListAsync();
        var result = resultQuery.Select(p => p.MapToResponse()).ToList();

        return Results.Ok(new { success = true, purchasedItems = result });
    }

    #endregion

    #region Image Methods

    public async Task<IResult> UploadCustomImageAsync(IFormFile? image)
    {
        if (image == null || image.Length == 0) return Results.BadRequest(new { success = false, message = _messages.Error.NO_IMAGE_PROVIDED });
        if (image.Length > 5 * 1024 * 1024) return Results.BadRequest(new { success = false, message = _messages.Error.FILE_TOO_LARGE }); // 5MB limit

        var ext = Path.GetExtension(image.FileName).ToLowerInvariant();
        var allowedExts = new[] { ".png", ".jpg", ".jpeg", ".webp" };
        if (!allowedExts.Contains(ext)) return Results.BadRequest(new { success = false, message = _messages.Error.INVALID_FILE_TYPE });

        var uploadDir = Path.Combine(Directory.GetCurrentDirectory(), "Public", "uploads", "shop");
        if (!Directory.Exists(uploadDir)) Directory.CreateDirectory(uploadDir);

        var timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        var randomStr = new Random().Next(10000, 99999).ToString();
        var fileName = $"{timestamp}-{randomStr}{ext}";
        var filePath = Path.Combine(uploadDir, fileName);

        await using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await image.CopyToAsync(stream);
        }

        return Results.Ok(new { success = true, imageUrl = fileName });
    }

    public static IResult GetImage(string id)
    {
        if (id.Contains("..") || id.Contains("/") || id.Contains("\\")) return Results.NotFound();
        
        var filePath = Path.Combine(Directory.GetCurrentDirectory(), "Public", "uploads", "shop", id);
        if (!File.Exists(filePath)) return Results.NotFound();

        var ext = Path.GetExtension(filePath).ToLowerInvariant();
        var mime = ext == ".png" ? "image/png" : ext == ".webp" ? "image/webp" : "image/jpeg";
        
        return Results.File(filePath, mime);
    }

    #endregion
}