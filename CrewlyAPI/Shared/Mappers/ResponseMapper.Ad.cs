using CrewlyAPI.Models;
using CrewlyAPI.Shared.Mappers.Responses;
using CrewlyAPI.Shared.Services.File;

namespace CrewlyAPI.Shared.Mappers;

public static partial class ResponseMapper
{
    public static AdvertiserResponse? MapToResponse(this Advertiser? advertiser, IFileService fileService)
    {
        if (advertiser is null) return null;
        return new AdvertiserResponse { Name = advertiser.Name, ProfilePath = fileService.GetValidFilePath($"/ads/advertiser/avatars/{advertiser.ProfilePath}") };
    }

    public static AdResponse? MapToResponse(this Ad? ad, IFileService fileService)
    {
        if (ad is null) return null;
        return new AdResponse { Id = ad.Id, Advertiser = ad.Advertiser.MapToResponse(fileService)!, ImgPath = fileService.GetValidFilePath($"/ads/{ad.ImgPath}"), RedirectUrl = ad.RedirectUrl };
    }
}