using CrewlyAPI.Models;

namespace CrewlyAPI.Shared.Mappers.Responses.Shop;

public class ActiveStyleResponse
{
    public string ItemKey { get; set; } = string.Empty;

    public string Type { get; set; } = string.Empty;

    public string? Category { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string? CustomData { get; set; }
}
