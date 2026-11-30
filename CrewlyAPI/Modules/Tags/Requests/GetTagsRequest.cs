using Microsoft.AspNetCore.Mvc;

namespace CrewlyAPI.Modules.Tags.Requests;

public class GetTagsRequest
{
    [FromQuery(Name = "keyword")] 
    public string? Keyword { get; set; } = null;
}