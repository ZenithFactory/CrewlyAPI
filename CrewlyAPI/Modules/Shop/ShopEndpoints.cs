using CrewlyAPI.Modules.Shop.Requests;

namespace CrewlyAPI.Modules.Shop;

public static class ShopEndpoints
{
    public static void MapShopEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/shop").WithTags("Shop");

        group.MapGet("/", async (
            HttpContext context, 
            ShopService service) 
            => await service.GetShopItemsAsync(context.Request.Headers.Authorization.ToString(), null, null))
            .AllowAnonymous();

        group.MapGet("/{categoryId:int}", async (
            int categoryId, 
            HttpContext context, 
            ShopService service) 
            => await service.GetShopItemsAsync(context.Request.Headers.Authorization.ToString(), categoryId, null))
            .AllowAnonymous();

        group.MapGet("/{type:regex(^(discord|gameserver)$)}", async (
            string type, 
            HttpContext context, 
            ShopService service) 
            => await service.GetShopItemsAsync(context.Request.Headers.Authorization.ToString(), null, type))
            .AllowAnonymous();

        group.MapGet("/{type:regex(^(discord|gameserver)$)}/{categoryId:int}", async (
            string type, 
            int categoryId, 
            HttpContext context, 
            ShopService service) 
            => await service.GetShopItemsAsync(context.Request.Headers.Authorization.ToString(), categoryId, type))
            .AllowAnonymous();

        group.MapGet("/purchasedItems", async (
            HttpContext context, 
            ShopService service) 
            => await service.GetPurchasedItemsListAsync(context.Request.Headers.Authorization.ToString(), null, null))
            .RequireAuthorization();

        group.MapGet("/purchasedItems/{categoryId:int}", async (
            int categoryId, 
            HttpContext context, 
            ShopService service) 
            => await service.GetPurchasedItemsListAsync(context.Request.Headers.Authorization.ToString(), categoryId, null))
            .RequireAuthorization();

        group.MapGet("/purchasedItems/{type:regex(^(discord|gameserver)$)}", async (
            string type, 
            HttpContext context, 
            ShopService service) 
            => await service.GetPurchasedItemsListAsync(context.Request.Headers.Authorization.ToString(), null, type))
            .RequireAuthorization();

        group.MapGet("/purchasedItems/{type:regex(^(discord|gameserver)$)}/{categoryId:int}", async (
            string type, 
            int categoryId, 
            HttpContext context, 
            ShopService service) 
            => await service.GetPurchasedItemsListAsync(context.Request.Headers.Authorization.ToString(), categoryId, type))
            .RequireAuthorization();

        group.MapGet("/categories", async (ShopService service) 
            => await service.GetShopCategoriesAsync(null))
            .AllowAnonymous();

        group.MapGet("/categories/{type:regex(^(discord|gameserver)$)}", async (string type, ShopService service) 
            => await service.GetShopCategoriesAsync(type))
            .AllowAnonymous();

        group.MapPost("/buyItem", async (
            BuyItemRequest request, 
            HttpContext context, 
            ShopService service) 
            => await service.BuyItemAsync(context.Request.Headers.Authorization.ToString(), request))
            .RequireAuthorization();

        group.MapPost("/applyItem", async (
            ApplyItemRequest request, 
            HttpContext context, 
            ShopService service) 
            => await service.ApplyItemAsync(context.Request.Headers.Authorization.ToString(), request.PurchaseId))
            .RequireAuthorization();

        group.MapPost("/uploadCustomImage", async (
            IFormFile image, 
            ShopService service) 
            => await service.UploadCustomImageAsync(image))
            .DisableAntiforgery()
            .RequireAuthorization();

        group.MapGet("/image/{id}", (
            string id, 
            ShopService service) 
            => ShopService.GetImage(id))
            .AllowAnonymous();

        group.MapPost("/toggleItem", async (
            ApplyItemRequest request,
            HttpContext context,
            ShopService service) => await service.ToggleItemAsync(context.Request.Headers.Authorization.ToString(), request.PurchaseId))
            .RequireAuthorization();
    }
}
