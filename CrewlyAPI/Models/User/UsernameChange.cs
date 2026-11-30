using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CrewlyAPI.Models;

[Table("username_changes")]
public partial class UsernameChange
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("user_id")]
    public int UserId { get; set; }

    [Column("from_name")]
    [StringLength(255)]
    public string FromName { get; set; } = null!;

    [Column("to_name")]
    [StringLength(255)]
    public string ToName { get; set; } = null!;

    [Column("changed_at")]
    public DateTime ChangedAt { get; set; }

    [ForeignKey("UserId")]
    [InverseProperty("UsernameChanges")]
    public virtual User? User { get; set; }
}
