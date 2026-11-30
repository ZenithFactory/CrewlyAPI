using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CrewlyAPI.Models;

[Table("adStatistics")]
public class AdStatistic
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int AdId { get; set; }

    [Required]
    public DateTime Date { get; set; } = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, DateTime.UtcNow.Day, 0, 0, 0, DateTimeKind.Utc);

    [Required]
    public int Views { get; set; } = 0;

    [Required]
    public int Clicks { get; set; } = 0;

    [ForeignKey("AdId")]
    public virtual Ad Ad { get; set; } = null!;
}