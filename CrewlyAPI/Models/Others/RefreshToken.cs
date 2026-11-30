using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CrewlyAPI.Models;

[Table("refresh_tokens")]
public class RefreshToken
{
    [Key]
    [Column("id")]
    public int Id { get; set; }
    
    [Column("user_id")]
    public int UserId { get; set; }
    
    [Column("token")]
    public string Token { get; set; } = string.Empty;
    
    [Column("expires_at")]
    public DateTime ExpiresAt { get; set; }
    
    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [ForeignKey("UserId")] public virtual User User { get; set; } = null!;
}