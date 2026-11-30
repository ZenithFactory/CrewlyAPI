using Microsoft.EntityFrameworkCore;
using CrewlyAPI.Data;
using CrewlyAPI.Modules.Tags.Requests;
using CrewlyAPI.Shared.Mappers;
using CrewlyAPI.Shared.Mappers.Responses.Tag;

namespace CrewlyAPI.Modules.Tags;

public class TagService : ITagService
{
    private readonly AppDbContext _db;

    public TagService(AppDbContext db)
    {
        _db = db;
    }
    
    public async Task<List<TagResponse>> GetTagsAsync(GetTagsRequest req)
    {
        var query = _db.Tags.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(req.Keyword))
            query = query.Where(x => x.Name.Contains(req.Keyword));

        var tags = await query
            .OrderByDescending(x => x.UsageCount)
            .ToListAsync();

        return tags
            .Select(x => x.MapToResponse())
            .Where(x => x != null)
            .Cast<TagResponse>()
            .ToList();
    }
}