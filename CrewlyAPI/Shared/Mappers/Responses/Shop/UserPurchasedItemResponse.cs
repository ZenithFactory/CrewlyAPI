namespace CrewlyAPI.Shared.Mappers.Responses.Shop;

public class UserPurchasedItemResponse
{
    public int PurchaseId { get; set; }
    public int ShopItemId { get; set; }
    public int CategoryId { get; set; }
    public int TargetId { get; set; }
    public bool IsActive { get; set; }
    public DateTime PurchaseDate { get; set; }
    public string? CustomData { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int Price { get; set; }
    public string? ItemKey { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public int? UserId { get; set; }
}
