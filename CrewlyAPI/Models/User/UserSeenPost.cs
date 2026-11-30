using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CrewlyAPI.Models;

[Table("user_seen_posts")]
[PrimaryKey(nameof(UserId), nameof(PostId))]
public partial class UserSeenPost
{
    public int UserId { get; set; }
    public int PostId { get; set; }
    public DateTime? SeenAt { get; set; }

    [ForeignKey(nameof(UserId))]
    public User User { get; set; } = null!;
    
    [ForeignKey(nameof(PostId))]
    public Post Post { get; set; } = null!;
}