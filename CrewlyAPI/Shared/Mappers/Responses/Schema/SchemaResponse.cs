namespace CrewlyAPI.Shared.Mappers.Responses.Schema;

public class SchemaResponse
{
    public int Id { get; init; }
    public string FullName { get; init; } = string.Empty;
    public DateTime CreatedAt { get; init; }
}