using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CrewlyAPI.Models;

[Table("user_tag_interactions")]
[PrimaryKey(nameof(UserId), nameof(TagId))]
public partial class UserTagInteraction
{
    public int UserId { get; set; }

    [ForeignKey(nameof(UserId))] 
    public User User { get; set; } = null!;
    
    public int TagId { get; set; }

    [ForeignKey(nameof(TagId))] 
    public Tag Tag { get; set; } = null!;

    public float Weight { get; set; } = 0f;
    
    public DateTime LastInteractedAt { get; set; }
}