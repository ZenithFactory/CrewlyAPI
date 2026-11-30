namespace CrewlyAPI.Shared.Mappers.Responses;

public class AdResponse
{
    public int Id { get; init; }
    public AdvertiserResponse Advertiser { get; init; } = null!;
    public string? ImgPath { get; init; }
    public string RedirectUrl { get; init; } = string.Empty;
}