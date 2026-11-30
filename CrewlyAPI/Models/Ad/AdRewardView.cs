using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CrewlyAPI.Models;

[Table("adRewardViews")]
public class AdRewardView
{
    [Key]
    public int Id { get; set; }

    public int UserId { get; set; }

    [Required]
    public int AdId { get; set; }

    [Required]
    public DateTime Date { get; set; } = DateTime.UtcNow;

    [ForeignKey("UserId")]
    public virtual User User { get; set; } = null!;

    [ForeignKey("AdId")]
    public virtual Ad Ad { get; set; } = null!;
}