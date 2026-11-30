using CrewlyAPI.Models;
using CrewlyAPI.Shared.Mappers.Responses.Tag;

namespace CrewlyAPI.Shared.Mappers;

public static partial class ResponseMapper
{
    public static TagResponse? MapToResponse(this Tag? t)
    {
        if (t is null) return null;
        return new TagResponse
        {
            Id = t.Id,
            Name = t.Name,
            UsageCount = t.UsageCount
        };
    }
}