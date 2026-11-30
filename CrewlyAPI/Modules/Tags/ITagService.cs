using CrewlyAPI.Modules.Tags.Requests;
using CrewlyAPI.Shared.Mappers.Responses.Tag;

namespace CrewlyAPI.Modules.Tags;

public interface ITagService
{
    Task<List<TagResponse>> GetTagsAsync(GetTagsRequest req);
}