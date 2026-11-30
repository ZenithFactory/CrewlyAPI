using System.ComponentModel.DataAnnotations.Schema;

namespace CrewlyAPI.Models;

[Table("post_follows")]
public class PostFollow
{
    public int PostId { get; set; }
    public Post Post { get; set; } = null!;

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public DateTime Date { get; set; } = DateTime.UtcNow;
}