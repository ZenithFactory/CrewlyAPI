namespace CrewlyAPI.Shared.Mappers.Responses.DcServer;

public class DcServerBadgeResponse
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string? ImgPath { get; init; } = string.Empty;
    public bool IsActive { get; init; }
    public int Position { get; init; }
}