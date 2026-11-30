namespace CrewlyAPI.Modules.Users.Requests;

public class UpdateAvatarRequest
{
    public IFormFile File { get; set; } = null!;
}