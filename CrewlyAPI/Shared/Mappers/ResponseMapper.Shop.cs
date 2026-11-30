using CrewlyAPI.Models;
using CrewlyAPI.Shared.Mappers.Responses.Shop;

namespace CrewlyAPI.Shared.Mappers;

public static partial class ResponseMapper
{
    public static ShopItemResponse? MapToResponse(this ShopItem? s)
    {
        if (s is null) return null;
        return new ShopItemResponse
        {
            Id = s.Id, Name = s.Name, Description = s.Description, CategoryId = s.CategoryId,
            Type = s.Type, Price = s.Price, ItemKey = s.ItemKey,
            CreatedAt = s.CreatedAt ?? DateTime.UtcNow, IsCustom = s.IsCustom ? 1 : 0
        };
    }

    public static UserPurchasedItemResponse? MapToResponse(this UserPurchasedItem? p)
    {
        if (p is null) return null;
        return new UserPurchasedItemResponse
        {
            PurchaseId = p.Id, ShopItemId = p.ShopItemId, CategoryId = p.CategoryId,
            TargetId = p.TargetId, IsActive = p.IsActive ?? false,
            PurchaseDate = p.PurchasedAt ?? DateTime.UtcNow, CustomData = p.CustomData,
            Name = p.ShopItem?.Name ?? "", Description = p.ShopItem?.Description,
            Price = p.ShopItem?.Price ?? 0, ItemKey = p.ShopItem?.ItemKey,
            Type = p.ShopItem?.Type ?? "", Category = p.Category?.Category ?? "", UserId = p.UserId
        };
    }

    public static ShopCategoryResponse? MapToResponse(this ShopItemCategory? c)
    {
        if (c is null) return null;
        return new ShopCategoryResponse { Id = c.Id, Category = c.Category };
    }
}