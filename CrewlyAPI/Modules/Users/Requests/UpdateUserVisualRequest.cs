using CrewlyAPI.Models;

namespace CrewlyAPI.Modules.Users.Requests;

public class UpdateUserVisualRequest
{
    public string? Description { get; init; }

    public List<int>? Games { get; init; }
}